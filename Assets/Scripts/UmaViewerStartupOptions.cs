using System;

// Editor scan startup may omit browser thumbnails and menu rows, never live assets or renderers.
// The process-only request is valid only inside the external local-only Play guard.
public static class UmaViewerStartupOptions
{
    public const string DataOnlyEnvironment = "UMA_FIDELITY_DATA_ONLY_STARTUP";

    public static bool ValidateDataOnlyRequest(string value, bool editor, bool guarded, bool localOnly)
    {
        if (!editor || value != "1") return false;
        if (!guarded || !localOnly)
            throw new InvalidOperationException("Data-only startup requires the guarded local-only editor scan.");
        return true;
    }

    public static bool ResolveDataOnly()
    {
#if UNITY_EDITOR
        string value = Environment.GetEnvironmentVariable(DataOnlyEnvironment, EnvironmentVariableTarget.Process);
        if (value != "1") return false;
        var guard = AppDomain.CurrentDomain.GetData("UmaViewer.ExternalJPGuard") as Func<string, object>;
        bool guarded = false;
        if (guard != null)
        {
            var status = Newtonsoft.Json.Linq.JObject.FromObject(guard("status"));
            guarded = (bool?)status["armed"] == true && (bool?)status["safe"] == true;
        }
        var config = Config.Instance;
        bool localOnly = config != null && config.Language == Language.Jp && config.Region == Region.Jp
            && config.WorkMode == WorkMode.Default && !config.DownloadMissingResources && config.RegionDetectionPassed;
        return ValidateDataOnlyRequest(value, true, guarded, localOnly);
#else
        return false;
#endif
    }
}
