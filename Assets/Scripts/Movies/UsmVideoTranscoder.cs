using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UmaMusumeAudio;

/// <summary>
/// Converts a local CRI Sofdec2 (.usm) movie into a seekable H.264/AAC MP4 cached on disk so
/// Unity's VideoPlayer can play and scrub it in-engine. Decrypts @SFV video chunks using the
/// game's CRI key (with unencrypted fallback) and decodes @SFA audio (HCA via HcaWaveStream,
/// ADX via ffmpeg).
/// </summary>
public static class UsmVideoTranscoder
{
    public static string FindFfmpeg()
    {
        string exe = Path.DirectorySeparatorChar == '\\' ? "ffmpeg.exe" : "ffmpeg";
        string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (string dir in pathEnv.Split(Path.PathSeparator))
        {
            if (string.IsNullOrWhiteSpace(dir)) continue;
            try
            {
                string candidate = Path.Combine(dir.Trim().Trim('"'), exe);
                if (File.Exists(candidate)) return candidate;
            }
            catch (ArgumentException) { }
        }

        string[] fallbacks =
        {
            @"D:\coding-essentials\apps\ffmpeg\bin\ffmpeg.exe",
            @"C:\ffmpeg\bin\ffmpeg.exe",
            @"C:\Program Files\ffmpeg\bin\ffmpeg.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\WinGet\Links\ffmpeg.exe")
        };
        for (int i = 0; i < fallbacks.Length; i++)
            if (!string.IsNullOrEmpty(fallbacks[i]) && File.Exists(fallbacks[i])) return fallbacks[i];
        return null;
    }

    public static string CachePath(UsmMovie movie, string cacheFolder)
    {
        if (movie == null) throw new ArgumentNullException(nameof(movie));
        if (string.IsNullOrEmpty(cacheFolder)) throw new ArgumentException("Cache folder required.", nameof(cacheFolder));
        string stem = Path.GetFileNameWithoutExtension(movie.Name);
        if (string.IsNullOrEmpty(stem)) stem = Path.GetFileNameWithoutExtension(movie.Path);
        if (string.IsNullOrEmpty(stem)) stem = "movie";
        foreach (char invalid in Path.GetInvalidFileNameChars()) stem = stem.Replace(invalid, '_');
        long length = !string.IsNullOrEmpty(movie.Path) && File.Exists(movie.Path) ? new FileInfo(movie.Path).Length : 0;
        return Path.Combine(cacheFolder, stem + "_" + length.ToString(CultureInfo.InvariantCulture) + ".mp4");
    }

    public static Task<string> PreparePlayableMp4Async(UsmMovie movie, string cacheFolder, CancellationToken token = default)
        => Task.Run(() => PreparePlayableMp4(movie, cacheFolder, token), token);

    public static string PreparePlayableMp4(UsmMovie movie, string cacheFolder, CancellationToken token = default)
    {
        if (movie == null) throw new ArgumentNullException(nameof(movie));
        var video = movie.MainVideo ?? throw new InvalidDataException("This USM has no video track.");
        if (string.IsNullOrEmpty(movie.Path) || !File.Exists(movie.Path))
            throw new FileNotFoundException("The movie payload is not on disk.", movie.Path);

        Directory.CreateDirectory(cacheFolder);
        string cached = CachePath(movie, cacheFolder);
        if (File.Exists(cached) && new FileInfo(cached).Length > 1024)
            return cached;

        string ffmpeg = FindFfmpeg();
        if (string.IsNullOrEmpty(ffmpeg))
            throw new FileNotFoundException("ffmpeg was not found on PATH or in standard locations; install ffmpeg to play USM movies in-game.");

        string workDir = Path.Combine(cacheFolder, "tmp_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);
        try
        {
            token.ThrowIfCancellationRequested();
            string audioPath = null;
            string audioFormat = null;
            if (movie.Audio.Count > 0)
                TryPrepareAudio(movie, workDir, out audioPath, out audioFormat);

            token.ThrowIfCancellationRequested();
            string tempOut = Path.Combine(workDir, "out.mp4");
            string lastError;
            if (!TryTranscodeVideo(movie, video, UsmReader.DefaultCriKey, ffmpeg, workDir, audioPath, audioFormat, tempOut, token, out lastError))
            {
                token.ThrowIfCancellationRequested();
                // Retry once without CRI XOR mask for unencrypted USM files.
                if (!TryTranscodeVideo(movie, video, 0UL, ffmpeg, workDir, audioPath, audioFormat, tempOut, token, out string plainError))
                    throw new InvalidDataException("ffmpeg failed to decode " + video.CodecName + ": " + (string.IsNullOrEmpty(lastError) ? plainError : lastError));
            }

            if (File.Exists(cached)) File.Delete(cached);
            File.Move(tempOut, cached);
            return cached;
        }
        finally
        {
            try { if (Directory.Exists(workDir)) Directory.Delete(workDir, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    static bool TryPrepareAudio(UsmMovie movie, string workDir, out string audioPath, out string audioFormat)
    {
        audioPath = null;
        audioFormat = null;
        var track = movie.Audio[0];
        try
        {
            if (track.Codec == 4) // HCA -> decode in-process via HcaWaveStream to PCM WAV
            {
                using (var raw = new MemoryStream())
                {
                    if (UsmReader.ExtractAudio(movie, raw) <= 0) return false;
                    raw.Position = 0;
                    string wavPath = Path.Combine(workDir, "audio.wav");
                    if (DecodeHcaToWav(raw, UsmReader.DefaultCriKey, wavPath) ||
                        DecodeHcaToWav(raw, 0UL, wavPath))
                    {
                        audioPath = wavPath;
                        audioFormat = null;
                        return true;
                    }
                }
                return false;
            }
            if (track.Codec == 2) // ADX -> ffmpeg decodes directly
            {
                string adxPath = Path.Combine(workDir, "audio.adx");
                using (var fs = new FileStream(adxPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    if (UsmReader.ExtractAudio(movie, fs) <= 0) return false;
                audioPath = adxPath;
                audioFormat = "adx";
                return true;
            }
        }
        catch (Exception)
        {
            // Keep video playable even if an exotic audio track fails.
        }
        return false;
    }

    static bool DecodeHcaToWav(MemoryStream rawHca, ulong key, string wavPath)
    {
        try
        {
            rawHca.Position = 0;
            using (var hca = new HcaWaveStream(rawHca, key))
            {
                hca.Loop = false;
                int sampleRate = hca.WaveFormat.SampleRate;
                int channels = hca.WaveFormat.Channels;
                int bitsPerSample = hca.WaveFormat.BitsPerSample;
                if (sampleRate <= 0 || channels <= 0) return false;

                using (var fs = new FileStream(wavPath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new BinaryWriter(fs, Encoding.ASCII, true))
                {
                    // Reserve 44-byte RIFF/WAVE header; patch sizes after streaming PCM.
                    writer.Write(new byte[44]);
                    var buffer = new byte[64 * 1024];
                    long totalPcm = 0;
                    long expected = Math.Max(0, hca.Length);
                    while (expected == 0 || totalPcm < expected)
                    {
                        int toRead = expected > 0 ? (int)Math.Min(buffer.Length, expected - totalPcm) : buffer.Length;
                        int read;
                        try { read = hca.Read(buffer, 0, toRead); }
                        catch (EndOfStreamException) { break; }
                        catch (ArgumentOutOfRangeException) { break; }
                        if (read <= 0) break;
                        fs.Write(buffer, 0, read);
                        totalPcm += read;
                    }
                    if (totalPcm <= 0) return false;

                    int dataBytes = (int)Math.Min(int.MaxValue - 36, totalPcm);
                    int byteRate = sampleRate * channels * (bitsPerSample / 8);
                    short blockAlign = (short)(channels * (bitsPerSample / 8));
                    fs.Position = 0;
                    writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                    writer.Write(36 + dataBytes);
                    writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(16);
                    writer.Write((short)1); // PCM
                    writer.Write((short)channels);
                    writer.Write(sampleRate);
                    writer.Write(byteRate);
                    writer.Write(blockAlign);
                    writer.Write((short)bitsPerSample);
                    writer.Write(Encoding.ASCII.GetBytes("data"));
                    writer.Write(dataBytes);
                    return true;
                }
            }
        }
        catch (Exception)
        {
            try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch (IOException) { }
            return false;
        }
    }

    static bool TryTranscodeVideo(UsmMovie movie, MovieVideoTrack video, ulong key, string ffmpeg,
        string workDir, string audioPath, string audioFormat, string outputMp4, CancellationToken token, out string error)
    {
        error = null;
        string rawVideo = Path.Combine(workDir, "video_" + (key == 0 ? "plain" : "dec") + video.Extension);
        using (var fs = new FileStream(rawVideo, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            long written = UsmReader.ExtractVideo(movie, 0, fs, key, true);
            if (written <= 0) { error = "Empty video stream."; return false; }
        }

        token.ThrowIfCancellationRequested();
        var args = new StringBuilder();
        args.Append("-y -v error ");
        if (video.Codec == MovieVideoCodec.Mpeg2)
        {
            if (video.FrameRate > 0)
                args.Append("-r ").Append(video.FrameRate.ToString("0.###", CultureInfo.InvariantCulture)).Append(' ');
            args.Append("-f mpegvideo ");
        }
        else if (video.Codec == MovieVideoCodec.CriH264)
        {
            if (video.FrameRate > 0)
                args.Append("-r ").Append(video.FrameRate.ToString("0.###", CultureInfo.InvariantCulture)).Append(' ');
            args.Append("-f h264 ");
        }
        else if (video.Codec == MovieVideoCodec.Vp9)
        {
            args.Append("-f ivf ");
        }
        args.Append("-i \"").Append(rawVideo).Append("\" ");

        bool hasAudio = !string.IsNullOrEmpty(audioPath) && File.Exists(audioPath);
        if (hasAudio)
        {
            if (!string.IsNullOrEmpty(audioFormat)) args.Append("-f ").Append(audioFormat).Append(' ');
            args.Append("-i \"").Append(audioPath).Append("\" ");
        }

        // Dense keyframes (-g 15) give responsive backward/forward seek & single-frame stepping in Unity VideoPlayer.
        // Do not use -shortest: short audio cues/stings must never truncate the video stream.
        args.Append("-c:v libx264 -preset ultrafast -crf 20 -pix_fmt yuv420p -g 15 -keyint_min 15 ");
        if (hasAudio) args.Append("-c:a aac -b:a 192k ");
        else args.Append("-an ");
        args.Append("-movflags +faststart \"").Append(outputMp4).Append("\"");

        var psi = new ProcessStartInfo
        {
            FileName = ffmpeg,
            Arguments = args.ToString(),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true
        };

        using (var proc = Process.Start(psi))
        {
            if (proc == null) { error = "Could not launch ffmpeg."; return false; }
            using (token.Register(() => { try { if (!proc.HasExited) proc.Kill(); } catch (Exception) { } }))
            {
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                token.ThrowIfCancellationRequested();
                bool ok = proc.ExitCode == 0 && File.Exists(outputMp4) && new FileInfo(outputMp4).Length > 1024;
                if (!ok) error = string.IsNullOrWhiteSpace(stderr) ? "Exit code " + proc.ExitCode : stderr.Trim();
                return ok;
            }
        }
    }
}
