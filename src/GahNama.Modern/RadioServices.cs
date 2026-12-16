using System.IO;
using System.Media;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using NAudio.Wave;

namespace GahNama.Modern;

internal sealed class RadioStation
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; init; } = string.Empty;

    public string ChannelLabel => $"CH {Id:000}";
    public string Province => Id switch
    {
        501 => "البرز", 502 or 527 => "خوزستان", 503 or 536 => "کردستان", 504 => "یزد",
        505 => "مازندران", 506 => "چهارمحال و بختیاری", 507 => "گلستان", 508 or 531 => "آذربایجان غربی",
        509 or 537 => "آذربایجان شرقی", 510 => "اردبیل", 511 => "کرمانشاه", 512 => "ایلام",
        513 => "کرمان", 514 or 521 => "هرمزگان", 515 => "گیلان", 516 => "قم", 517 => "مرکزی",
        518 => "همدان", 519 => "زنجان", 520 => "سمنان", 522 => "کهگیلویه و بویراحمد",
        523 => "بوشهر", 524 => "فارس", 525 or 535 => "اصفهان", 526 => "لرستان",
        528 => "خراسان رضوی", 529 => "خراسان جنوبی", 530 => "خراسان شمالی",
        532 or 538 => "سیستان و بلوچستان", 533 => "قزوین", _ => string.Empty
    };
}

internal sealed partial class RadioStationService
{
    public const string National = "سراسری";
    public const string Provincial = "استانی";
    private const string OfficialHost = "player.iranseda.ir";
    private readonly List<RadioStation> stations;
    private readonly Dictionary<int, Uri> streamCache = new();

    public RadioStationService()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "IranRadioStations.json");
            stations = JsonSerializer.Deserialize<List<RadioStation>>(File.ReadAllText(path))
                ?.Where(station => station.Id > 0 &&
                                  !string.IsNullOrWhiteSpace(station.Name) &&
                                  station.Category is National or Provincial)
                .GroupBy(station => station.Id)
                .Select(group => group.First())
                .ToList()
                ?? new List<RadioStation>();
        }
        catch (Exception exception)
        {
            DiagnosticsService.Write("Loading IranRadioStations.json", exception);
            stations = new List<RadioStation>();
        }
    }

    public IReadOnlyList<RadioStation> All => stations;
    public IReadOnlyList<RadioStation> ForCategory(string? category) => stations
        .Where(station => station.Category == (category == Provincial ? Provincial : National))
        .ToList();

    public IReadOnlyList<string> ProvincialRegions => stations
        .Where(station => station.Category == Provincial && !string.IsNullOrWhiteSpace(station.Province))
        .Select(station => station.Province)
        .Distinct(StringComparer.CurrentCulture)
        .OrderBy(province => province, StringComparer.CurrentCulture)
        .ToList();

    public IReadOnlyList<RadioStation> ForProvince(string? province) => stations
        .Where(station => station.Category == Provincial &&
                          station.Province.Equals(province, StringComparison.Ordinal))
        .ToList();

    public RadioStation Find(int id) => stations.FirstOrDefault(station => station.Id == id)
        ?? stations.FirstOrDefault(station => station.Id == 11)
        ?? stations.First();

    public async Task<Uri> ResolveOfficialStreamAsync(RadioStation station, CancellationToken cancellationToken)
    {
        if (!stations.Any(item => item.Id == station.Id))
            throw new InvalidOperationException("این شبکه در فهرست رسمی گاه‌نما وجود ندارد.");
        if (streamCache.TryGetValue(station.Id, out Uri? cached)) return cached;

        var pageUri = new Uri($"https://{OfficialHost}/live-player/?CH={station.Id}");
        for (int attempt = 0; attempt < 3; attempt++)
        {
            using var requestClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            requestClient.DefaultRequestHeaders.UserAgent.ParseAdd("GahNama/3.10.0 (quqnoos.ir)");
            byte[] bytes = await requestClient.GetByteArrayAsync(pageUri, cancellationToken);
            string html = Encoding.UTF8.GetString(bytes);
            Match match = OfficialStreamRegex().Match(html);
            if (match.Success && Uri.TryCreate(System.Net.WebUtility.HtmlDecode(match.Value), UriKind.Absolute, out Uri? stream))
            {
                bool official = stream.Scheme is "http" or "https" &&
                                (stream.Host.Equals("iranseda.ir", StringComparison.OrdinalIgnoreCase) ||
                                 stream.Host.EndsWith(".iranseda.ir", StringComparison.OrdinalIgnoreCase));
                if (!official)
                    throw new InvalidOperationException("نشانی پخش خارج از دامنه رسمی ایران‌صدا رد شد.");

                streamCache[station.Id] = stream;
                return stream;
            }
            if (attempt < 2) await Task.Delay(300, cancellationToken);
        }
        throw new InvalidOperationException("نشانی پخش زنده از ایران‌صدا دریافت نشد.");
    }

    public void InvalidateStream(int stationId) => streamCache.Remove(stationId);

    [GeneratedRegex("https?://[^\\\"'\\s<>]+playlist\\.m3u8(?:\\?[^\\\"'\\s<>]*)?", RegexOptions.IgnoreCase)]
    private static partial Regex OfficialStreamRegex();
}

internal sealed class RadioPlayerService : IDisposable
{
    private static readonly TimeSpan InitialPlaybackBuffer = TimeSpan.FromSeconds(12);
    private readonly RadioStationService stationService;
    private readonly object playbackSync = new();
    private CancellationTokenSource? sessionCancellation;
    private Task? sessionTask;
    private WaveOutEvent? output;
    private BufferedWaveProvider? audioBuffer;
    private volatile bool isPlaying;
    private volatile bool isTuning;
    private volatile bool playbackRequested;
    private int sessionGeneration;
    private long decodedSegmentCount;
    private long outputPositionBytes;
    private bool disposed;

    public RadioPlayerService(RadioStationService stationService, double initialVolume)
    {
        this.stationService = stationService;
        Volume = initialVolume;
    }

    public event Action? Changed;
    public event Action<string>? Failed;
    public RadioStation? CurrentStation { get; private set; }
    public bool IsTuning => isTuning;
    public bool IsPlaying => isPlaying;
    public double BufferingProgress => Math.Clamp((audioBuffer?.BufferedDuration.TotalSeconds ?? 0) / 20d, 0, 1);
    public double Volume { get; private set; }
    internal long DecodedSegmentCount => Interlocked.Read(ref decodedSegmentCount);
    internal long OutputPositionBytes => Interlocked.Read(ref outputPositionBytes);

    public async Task TuneAsync(RadioStation station, bool playTuningSound = true)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var nextCancellation = new CancellationTokenSource();
        CancellationTokenSource? previousCancellation;
        Task? previousTask;
        WaveOutEvent? previousOutput;
        int generation;
        lock (playbackSync)
        {
            previousCancellation = sessionCancellation;
            previousTask = sessionTask;
            previousOutput = output;
            sessionCancellation = nextCancellation;
            sessionTask = null;
            output = null;
            audioBuffer = null;
            generation = ++sessionGeneration;
            CurrentStation = station;
            playbackRequested = true;
            isTuning = true;
            isPlaying = false;
            Interlocked.Exchange(ref outputPositionBytes, 0);
        }
        CancelPreviousSession(previousCancellation, previousTask, previousOutput);
        if (playTuningSound) RadioTuningSound.Play();
        NotifyChanged();

        try
        {
            await Task.Delay(360, nextCancellation.Token);
            Uri masterPlaylist = await stationService.ResolveOfficialStreamAsync(station, nextCancellation.Token);
            nextCancellation.Token.ThrowIfCancellationRequested();
            Task running = Task.Run(
                () => RunLiveSessionAsync(station, masterPlaylist, generation, nextCancellation.Token),
                CancellationToken.None);
            lock (playbackSync)
            {
                if (generation == sessionGeneration && sessionCancellation == nextCancellation)
                    sessionTask = running;
            }
        }
        catch (OperationCanceledException)
        {
            // A newer tuning request replaced this one.
            lock (playbackSync)
            {
                if (sessionCancellation != nextCancellation)
                    nextCancellation.Dispose();
            }
        }
        catch (Exception exception)
        {
            lock (playbackSync)
            {
                if (generation == sessionGeneration)
                {
                    playbackRequested = false;
                    isTuning = false;
                    isPlaying = false;
                    sessionCancellation = null;
                }
            }
            nextCancellation.Dispose();
            DiagnosticsService.Write($"Tuning official radio station {station.Id}", exception);
            NotifyChanged();
            Failed?.Invoke(exception.Message);
        }
    }

    private async Task RunLiveSessionAsync(
        RadioStation station,
        Uri masterPlaylist,
        int generation,
        CancellationToken token)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GahNama/3.10.0 (quqnoos.ir)");
        Uri? mediaPlaylist = null;
        BufferedWaveProvider? buffer = null;
        WaveOutEvent? sessionOutput = null;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenOrder = new Queue<string>();
        int consecutiveFailures = 0;
        long lastOutputPosition = 0;
        DateTimeOffset lastOutputProgress = DateTimeOffset.UtcNow;

        while (!token.IsCancellationRequested)
        {
            try
            {
                mediaPlaylist ??= await ResolveMediaPlaylistAsync(client, masterPlaylist, token).ConfigureAwait(false);
                IReadOnlyList<Uri> available = await LoadMediaSegmentsAsync(client, mediaPlaylist, token).ConfigureAwait(false);
                if (available.Count == 0)
                    throw new InvalidOperationException("فهرست پخش زنده ایران‌صدا در حال حاضر خالی است.");

                if (seen.Count == 0)
                {
                    foreach (Uri skipped in available.Take(Math.Max(0, available.Count - 3)))
                        MarkSeen(skipped, seen, seenOrder);
                }

                List<Uri> pending = available.Where(uri => !seen.Contains(uri.AbsoluteUri)).ToList();
                bool addedAudio = false;
                foreach (Uri segment in pending)
                {
                    token.ThrowIfCancellationRequested();
                    byte[] encodedAudio = Array.Empty<byte>();
                    byte[] decodedAudio;
                    WaveFormat decodedFormat;
                    try
                    {
                        encodedAudio = await DownloadSegmentAsync(client, segment, token).ConfigureAwait(false);
                        using var encodedStream = new MemoryStream(encodedAudio, writable: false);
                        using var reader = new StreamMediaFoundationReader(encodedStream);
                        decodedFormat = reader.WaveFormat;
                        using var decodedStream = new MemoryStream(decodedFormat.AverageBytesPerSecond * 12);
                        byte[] scratch = new byte[Math.Max(16384, decodedFormat.AverageBytesPerSecond)];
                        int read;
                        while ((read = reader.Read(scratch, 0, scratch.Length)) > 0)
                        {
                            token.ThrowIfCancellationRequested();
                            decodedStream.Write(scratch, 0, read);
                        }
                        decodedAudio = decodedStream.ToArray();
                        if (decodedAudio.Length < decodedFormat.AverageBytesPerSecond)
                            throw new InvalidDataException("قطعه صوتی Decode‌شده کوتاه یا ناقص است.");
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception decodeException)
                    {
                        MarkSeen(segment, seen, seenOrder);
                        DiagnosticsService.Write(
                            $"Skipping invalid radio segment for station {station.Id}",
                            new InvalidDataException(
                                $"IranSeda segment could not be decoded ({encodedAudio.Length} bytes): {segment.AbsoluteUri}",
                                decodeException));
                        continue;
                    }

                    buffer ??= new BufferedWaveProvider(decodedFormat)
                    {
                        BufferDuration = TimeSpan.FromSeconds(60),
                        DiscardOnBufferOverflow = true,
                        ReadFully = true
                    };
                    if (!decodedFormat.Equals(buffer.WaveFormat))
                    {
                        MarkSeen(segment, seen, seenOrder);
                        DiagnosticsService.Write(
                            $"Skipping changed audio format for radio station {station.Id}",
                            new InvalidDataException($"Expected {buffer.WaveFormat}; received {decodedFormat}."));
                        continue;
                    }

                    while (buffer.BufferedDuration > TimeSpan.FromSeconds(45))
                        await Task.Delay(200, token).ConfigureAwait(false);
                    buffer.AddSamples(decodedAudio, 0, decodedAudio.Length);

                    MarkSeen(segment, seen, seenOrder);
                    Interlocked.Increment(ref decodedSegmentCount);
                    addedAudio = true;

                    if (sessionOutput == null && buffer.BufferedDuration >= InitialPlaybackBuffer)
                    {
                        sessionOutput = new WaveOutEvent
                        {
                            DesiredLatency = 250,
                            NumberOfBuffers = 4,
                            Volume = (float)Volume
                        };
                        sessionOutput.Init(buffer);
                        lock (playbackSync)
                        {
                            if (generation != sessionGeneration || token.IsCancellationRequested)
                                throw new OperationCanceledException(token);
                            output = sessionOutput;
                            audioBuffer = buffer;
                            isTuning = false;
                            isPlaying = true;
                        }
                        sessionOutput.Play();
                        lastOutputProgress = DateTimeOffset.UtcNow;
                        NotifyChanged();
                    }
                }

                if (addedAudio)
                {
                    consecutiveFailures = 0;
                    if (sessionOutput?.PlaybackState == PlaybackState.Stopped)
                        sessionOutput.Play();
                    lock (playbackSync)
                    {
                        if (generation == sessionGeneration)
                        {
                            isTuning = false;
                            isPlaying = true;
                        }
                    }
                    NotifyChanged();
                }
                else if ((buffer?.BufferedDuration ?? TimeSpan.Zero) < TimeSpan.FromSeconds(2))
                {
                    SetReconnecting(generation);
                }

                if (sessionOutput != null && buffer != null)
                {
                    long currentPosition = sessionOutput.GetPosition();
                    Interlocked.Exchange(ref outputPositionBytes, currentPosition);
                    if (currentPosition != lastOutputPosition)
                    {
                        lastOutputPosition = currentPosition;
                        lastOutputProgress = DateTimeOffset.UtcNow;
                    }
                    else if (buffer.BufferedDuration > TimeSpan.FromSeconds(3) &&
                             DateTimeOffset.UtcNow - lastOutputProgress > TimeSpan.FromSeconds(6))
                    {
                        DiagnosticsService.Write(
                            $"Restarting stalled audio output for radio station {station.Id}",
                            new InvalidOperationException("Windows audio output stopped advancing while live audio remained buffered."));
                        sessionOutput.Stop();
                        sessionOutput.Play();
                        lastOutputPosition = sessionOutput.GetPosition();
                        lastOutputProgress = DateTimeOffset.UtcNow;
                    }
                }

                await Task.Delay(900, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception exception)
            {
                consecutiveFailures++;
                if (consecutiveFailures == 1 || consecutiveFailures % 5 == 0)
                    DiagnosticsService.Write($"Maintaining live radio station {station.Id}", exception);
                if ((buffer?.BufferedDuration ?? TimeSpan.Zero) < TimeSpan.FromSeconds(2))
                    SetReconnecting(generation);
                mediaPlaylist = null;
                if (consecutiveFailures % 3 == 0)
                {
                    stationService.InvalidateStream(station.Id);
                    try
                    {
                        masterPlaylist = await stationService.ResolveOfficialStreamAsync(station, token).ConfigureAwait(false);
                    }
                    catch (Exception resolveException) when (resolveException is not OperationCanceledException)
                    {
                        DiagnosticsService.Write($"Refreshing official radio station {station.Id}", resolveException);
                    }
                }
                await Task.Delay(Math.Min(5000, 900 + consecutiveFailures * 500), token).ConfigureAwait(false);
            }
        }
    }

    private static async Task<Uri> ResolveMediaPlaylistAsync(HttpClient client, Uri masterPlaylist, CancellationToken token)
    {
        string manifest = await DownloadManifestAsync(client, masterPlaylist, token).ConfigureAwait(false);
        string? relative = manifest.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .LastOrDefault(line => line.Length > 0 && !line.StartsWith('#'));
        if (string.IsNullOrWhiteSpace(relative))
            throw new InvalidOperationException("فهرست اصلی پخش زنده ایران‌صدا معتبر نیست.");
        var resolved = new Uri(masterPlaylist, relative);
        EnsureOfficialStream(resolved);
        return resolved;
    }

    private static async Task<IReadOnlyList<Uri>> LoadMediaSegmentsAsync(
        HttpClient client,
        Uri mediaPlaylist,
        CancellationToken token)
    {
        string manifest = await DownloadManifestAsync(client, mediaPlaylist, token).ConfigureAwait(false);
        var segments = manifest.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#'))
            .Select(line => new Uri(mediaPlaylist, line))
            .ToList();
        foreach (Uri segment in segments) EnsureOfficialStream(segment);
        return segments;
    }

    private static async Task<string> DownloadManifestAsync(HttpClient client, Uri uri, CancellationToken token)
    {
        byte[] bytes = await client.GetByteArrayAsync(uri, token).ConfigureAwait(false);
        return Encoding.UTF8.GetString(bytes);
    }

    private static async Task<byte[]> DownloadSegmentAsync(HttpClient client, Uri uri, CancellationToken token)
    {
        Exception? lastError = null;
        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                byte[] bytes = await client.GetByteArrayAsync(uri, token).ConfigureAwait(false);
                if (bytes.Length < 1024)
                    throw new InvalidDataException("قطعه صوتی دریافت‌شده از ایران‌صدا ناقص است.");
                return bytes;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                lastError = exception;
                if (attempt < 2)
                    await Task.Delay(250 * (attempt + 1), token).ConfigureAwait(false);
            }
        }
        throw new InvalidOperationException("دریافت قطعه صوتی زنده از ایران‌صدا ممکن نشد.", lastError);
    }

    private static void EnsureOfficialStream(Uri uri)
    {
        bool official = uri.Scheme is "http" or "https" &&
                        (uri.Host.Equals("iranseda.ir", StringComparison.OrdinalIgnoreCase) ||
                         uri.Host.EndsWith(".iranseda.ir", StringComparison.OrdinalIgnoreCase));
        if (!official)
            throw new InvalidOperationException("بخش پخش خارج از دامنه رسمی ایران‌صدا رد شد.");
    }

    private static void MarkSeen(Uri segment, HashSet<string> seen, Queue<string> order)
    {
        if (!seen.Add(segment.AbsoluteUri)) return;
        order.Enqueue(segment.AbsoluteUri);
        while (order.Count > 36) seen.Remove(order.Dequeue());
    }

    private void SetReconnecting(int generation)
    {
        lock (playbackSync)
        {
            if (generation != sessionGeneration || !playbackRequested) return;
            isTuning = true;
            isPlaying = false;
        }
        NotifyChanged();
    }

    public async Task ToggleAsync(RadioStation fallback)
    {
        if (CurrentStation == null)
        {
            await TuneAsync(fallback);
            return;
        }

        if (playbackRequested)
        {
            StopCurrentSession();
        }
        else
        {
            await TuneAsync(CurrentStation, playTuningSound: false);
        }
    }

    public void SetVolume(double value)
    {
        Volume = Math.Clamp(value, 0, 1);
        lock (playbackSync)
        {
            if (output != null) output.Volume = (float)Volume;
        }
        NotifyChanged();
    }

    private void StopCurrentSession()
    {
        CancellationTokenSource? cancellation;
        Task? running;
        WaveOutEvent? currentOutput;
        lock (playbackSync)
        {
            playbackRequested = false;
            isTuning = false;
            isPlaying = false;
            cancellation = sessionCancellation;
            running = sessionTask;
            currentOutput = output;
            sessionCancellation = null;
            sessionTask = null;
            output = null;
            audioBuffer = null;
            Interlocked.Exchange(ref outputPositionBytes, 0);
            sessionGeneration++;
        }
        CancelPreviousSession(cancellation, running, currentOutput);
        NotifyChanged();
    }

    private static void CancelPreviousSession(
        CancellationTokenSource? cancellation,
        Task? running,
        WaveOutEvent? currentOutput)
    {
        cancellation?.Cancel();
        if (currentOutput != null)
        {
            try { currentOutput.Stop(); } catch { }
            currentOutput.Dispose();
        }
        if (cancellation == null || running == null) return;
        if (running.IsCompleted)
            cancellation.Dispose();
        else
            _ = running.ContinueWith(
                _ => cancellation.Dispose(),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
    }

    private void NotifyChanged() => Changed?.Invoke();

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        StopCurrentSession();
    }
}

internal static class RadioTuningSound
{
    private static readonly Lazy<(MemoryStream Stream, SoundPlayer Player)> Sound = new(CreateSound);

    public static void Play()
    {
        try { Sound.Value.Player.Play(); }
        catch (Exception exception) { DiagnosticsService.Write("Playing radio tuning sound", exception); }
    }

    private static (MemoryStream Stream, SoundPlayer Player) CreateSound()
    {
        const int sampleRate = 22050;
        const double duration = 0.38;
        int sampleCount = (int)(sampleRate * duration);
        var stream = new MemoryStream(44 + sampleCount * 2);
        using (var writer = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: true))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + sampleCount * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(sampleCount * 2);

            var random = new Random(1405);
            for (int i = 0; i < sampleCount; i++)
            {
                double progress = i / (double)sampleCount;
                double envelope = Math.Sin(Math.PI * progress);
                double noise = random.NextDouble() * 2 - 1;
                double frequency = 520 + 1280 * progress;
                double whistle = Math.Sin(2 * Math.PI * frequency * i / sampleRate);
                double mixed = (noise * (1 - progress) * 0.72 + whistle * progress * 0.36) * envelope;
                writer.Write((short)(Math.Clamp(mixed, -1, 1) * short.MaxValue));
            }
        }
        stream.Position = 0;
        var player = new SoundPlayer(stream);
        player.Load();
        return (stream, player);
    }
}
