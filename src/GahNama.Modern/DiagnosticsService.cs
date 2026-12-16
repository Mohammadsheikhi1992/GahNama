using System.IO;
using System.Text;

namespace GahNama.Modern;

internal static class DiagnosticsService
{
    private static readonly object Sync = new();
    private static readonly string LogFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GahNama", "Logs");
    private static readonly string LogFile = Path.Combine(LogFolder, "gahnama.log");

    public static void Write(string context, Exception exception)
    {
        try
        {
            lock (Sync)
            {
                Directory.CreateDirectory(LogFolder);
                if (File.Exists(LogFile) && new FileInfo(LogFile).Length > 512 * 1024)
                    File.Move(LogFile, Path.Combine(LogFolder, "gahnama.previous.log"), true);

                string entry = $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] {context}{Environment.NewLine}{exception}{Environment.NewLine}{Environment.NewLine}";
                File.AppendAllText(LogFile, entry, new UTF8Encoding(false));
            }
        }
        catch
        {
            // Diagnostics must never become a new failure source.
        }
    }
}
