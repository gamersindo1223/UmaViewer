using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

// .NET Framework console launcher: collect failures even before Unity initializes Mono.
static class RunWithLogs
{
    static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    static readonly Regex Sensitive = new Regex(@"(?i)authorization:|password\s*[:=]|\b(?:token|secret|dbkey|api[_-]?key)\s*[:=]|[?&](?:key|token|signature)=");

    // Exclude Unity's machine, network and filesystem headers from the small support report.
    static readonly Regex ReportLine = new Regex(@"^(?:\[(?:Startup|LiveAssets|LiveTime|Preload|Gacha|LiveReference)\] |\[Launcher\] (?:Missing |Player exited: |Another )|(?:Installed movie bundle is missing|Missing Live asset|Could not cache|Not in the game index):? |\w+Exception\b)");

    static int Run(StreamWriter log, StreamWriter report)
    {
        string exe = Path.Combine(Root, "UmaViewer.exe");
        Action<string> write = line =>
        {
            if (line == null) return;
            if (Sensitive.IsMatch(line)) line = "[sensitive line omitted]";
            if (!string.IsNullOrEmpty(Profile))
                line = line.Replace(Profile, "%USERPROFILE%").Replace(Profile.Replace('\\', '/'), "%USERPROFILE%");
            lock (log)
            {
                string entry = DateTimeOffset.Now.ToString("HH:mm:ss.fff zzz") + "  " + line;
                try
                {
                    log.WriteLine(entry);
                    if (report != null && ReportLine.IsMatch(line) &&
                        !line.Contains(":/") && !line.Contains("\\") && !line.Contains("%USERPROFILE%"))
                        report.WriteLine(entry.Length > 400 ? entry.Substring(0, 400) + "..." : entry);
                }
                catch (IOException e) { Console.Error.WriteLine("Log write failed: " + e.Message); }
                Console.WriteLine(entry);
            }
        };
        write("[Launcher] " + DateTimeOffset.Now.ToString("yyyy-MM-dd") + "; Windows x64=" + Environment.Is64BitOperatingSystem + "; CPUs=" + Environment.ProcessorCount);
        try
        {
            foreach (string file in new[] { "UmaViewer.exe", "UnityPlayer.dll", "UmaViewer_Data/Managed/umamusume.dll",
                "MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll", "UmaViewer_Data/globalgamemanagers" })
                if (!File.Exists(Path.Combine(Root, file)))
                {
                    write("[Launcher] Missing " + file + ". Extract the entire ZIP to a writable folder.");
                    return 2;
                }
            if (Process.GetProcessesByName("UmaViewer").Length != 0)
                write("[Launcher] Another UmaViewer process is running. Single-instance mode can block startup.");
            var start = new ProcessStartInfo(exe, "-logFile -") {
                WorkingDirectory = Root, UseShellExecute = false, RedirectStandardOutput = true,
                RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
            };
            using (var player = new Process { StartInfo = start })
            {
                player.OutputDataReceived += (sender, e) => write(e.Data);
                player.ErrorDataReceived += (sender, e) => write(e.Data);
                write("[Launcher] Starting UmaViewer " + FileVersionInfo.GetVersionInfo(exe).ProductVersion);
                player.Start();
                player.BeginOutputReadLine();
                player.BeginErrorReadLine();
                player.WaitForExit(); // Also drains the asynchronous stdout and stderr readers.
                write(string.Format("[Launcher] Player exited: {0} (0x{0:X8})", player.ExitCode));
                return player.ExitCode;
            }
        }
        catch (Exception e)
        {
            write("[Launcher] " + e.GetType().Name + ": " + e.Message);
            return 1;
        }
    }

    static int Main()
    {
        string name = "UmaViewer-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "-" + Process.GetCurrentProcess().Id + ".log";
        foreach (string folder in new[] { Path.Combine(Root, "Logs"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UmaViewer", "Diagnostics") })
        {
            string path = Path.Combine(folder, name);
            FileStream file;
            try
            {
                Directory.CreateDirectory(folder);
                file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
            }
            catch (Exception e) { Console.Error.WriteLine("Cannot create log: " + e.Message); continue; }
            Console.WriteLine("Live log: " + path);
            int result;
            StreamWriter report = null;
            string summary = Path.ChangeExtension(path, ".report.txt");
            try
            {
                report = new StreamWriter(new FileStream(summary, FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false));
                report.AutoFlush = true;
                Console.WriteLine("Review before sharing: " + summary);
            }
            catch (Exception e) { Console.Error.WriteLine("Cannot create report: " + e.Message); }
            using (report)
            using (var log = new StreamWriter(file, new UTF8Encoding(false)) { AutoFlush = true }) result = Run(log, report);
            Console.WriteLine("Saved: " + path);
            Console.WriteLine("Press Enter to close.");
            Console.ReadLine();
            return result;
        }
        Console.Error.WriteLine("No writable log directory. Press Enter to close.");
        Console.ReadLine();
        return 1;
    }
}
