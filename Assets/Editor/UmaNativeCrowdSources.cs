using System;
using System.IO;
using Gallop.Live;
using UnityEditor;
using UnityEngine;

public static class UmaNativeCrowdSources
{
    [MenuItem("Uma/Register Native Crowd Sources")]
    static void Register()
    {
        string persistent = EditorUtility.OpenFolderPanel("Select game Persistent folder", string.Empty, string.Empty);
        if (string.IsNullOrEmpty(persistent)) return;
        string binary = EditorUtility.OpenFilePanel("Select decoded GameAssembly snapshot", string.Empty, "dll");
        if (string.IsNullOrEmpty(binary)) return;
        string metadata = EditorUtility.OpenFilePanel("Select matching global-metadata.dat", Path.GetDirectoryName(binary), "dat");
        if (string.IsNullOrEmpty(metadata)) return;
        try
        {
            var profile = LiveNativeCrowdSourceRegistration.Register(persistent, binary, metadata);
            EditorUtility.DisplayDialog("Native crowd sources registered",
                "Validated " + profile.Palette.Count + " native palette entries. Normal Play will reuse these sources after editor restarts.\n\n"
                + LiveNativeCrowdSourceRegistration.RegistrationPath(persistent), "OK");
        }
        catch (Exception failure)
        {
            Debug.LogException(failure);
            EditorUtility.DisplayDialog("Native crowd sources were not registered", failure.Message, "OK");
        }
    }

    [MenuItem("Uma/Register Native Crowd Sources", true)]
    static bool CanRegister() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
}
