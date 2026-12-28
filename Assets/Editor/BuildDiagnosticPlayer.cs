using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildDiagnosticPlayer
{
    public static void Windows()
    {
        string path = Environment.GetEnvironmentVariable("UMAVIEWER_DEV_OUTPUT");
        if (!Application.isBatchMode || string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path) ||
            Directory.Exists(path) || File.Exists(path) || !PlayerSettings.usePlayerLog)
            throw new InvalidOperationException("Use a fresh absolute UMAVIEWER_DEV_OUTPUT directory and enable Player Log.");
        if (Directory.Exists("Assets/ExternalModels") || Directory.Exists("Assets/Resources/UmaViewerExternal"))
            throw new InvalidOperationException("Build from a checkout without private model assets.");

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Path.Combine(path, "UmaViewer.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded || !report.summary.options.HasFlag(BuildOptions.Development))
            throw new InvalidOperationException("Diagnostic build failed: " + report.summary.result);
        Debug.Log("[UmaViewer] Windows x64 Development Player built, options: " + report.summary.options);
    }

    public static void WindowsRelease()
    {
        string path = Environment.GetEnvironmentVariable("UMAVIEWER_RELEASE_OUTPUT");
        if (!Application.isBatchMode || string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path) ||
            Directory.Exists(path) || File.Exists(path))
            throw new InvalidOperationException("Use a fresh absolute UMAVIEWER_RELEASE_OUTPUT directory.");
        if (Directory.Exists("Assets/ExternalModels") || Directory.Exists("Assets/Resources/UmaViewerExternal"))
            throw new InvalidOperationException("Build from a checkout without private model assets.");

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Path.Combine(path, "UmaViewer.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded || report.summary.options.HasFlag(BuildOptions.Development))
            throw new InvalidOperationException("Release build failed: " + report.summary.result);
        Debug.Log("[UmaViewer] Windows x64 Release Player built, options: " + report.summary.options);
    }
}
