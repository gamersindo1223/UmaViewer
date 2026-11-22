using System;
using System.IO;
using System.Threading;
using UnityEditor;
using UnityEditor.Compilation;

[InitializeOnLoad]
public static class BackgroundAutoRefresh
{
    const double DebounceSeconds = 0.5;

    static FileSystemWatcher watcher;
    static volatile bool dirty;
    static volatile bool scriptsChanged;
    static long lastChangeTicks;

    static BackgroundAutoRefresh()
    {
        string assetsPath = Path.GetFullPath("Assets");

        watcher = new FileSystemWatcher(assetsPath)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName
        };
        watcher.Changed += OnFileEvent;
        watcher.Created += OnFileEvent;
        watcher.Deleted += OnFileEvent;
        watcher.Renamed += (s, e) => OnFileEvent(s, e);
        watcher.EnableRaisingEvents = true;

        EditorApplication.update += OnUpdate;

        // Domain reloads recreate this class, so clean up the old watcher
        AssemblyReloadEvents.beforeAssemblyReload += () =>
        {
            EditorApplication.update -= OnUpdate;
            watcher?.Dispose();
        };
    }

    // Runs on a background thread: no Unity API calls here
    static void OnFileEvent(object sender, FileSystemEventArgs e)
    {
        // Ignore .meta files, otherwise Unity's own meta writes cause a loop
        if (e.FullPath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) return;

        if (e.FullPath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
            e.FullPath.EndsWith(".asmdef", StringComparison.OrdinalIgnoreCase))
            scriptsChanged = true;

        Interlocked.Exchange(ref lastChangeTicks, DateTime.UtcNow.Ticks);
        dirty = true;
    }

    // Runs on the main thread
    static void OnUpdate()
    {
        if (!dirty) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

        double since = (DateTime.UtcNow.Ticks - Interlocked.Read(ref lastChangeTicks)) / (double)TimeSpan.TicksPerSecond;
        if (since < DebounceSeconds) return; // wait until writes settle

        dirty = false;
        bool compile = scriptsChanged;
        scriptsChanged = false;

        AssetDatabase.Refresh();
        if (compile) CompilationPipeline.RequestScriptCompilation();
    }
}