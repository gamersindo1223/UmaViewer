using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    // Explicit shader identity mapping. Never use material names or a test fixture shader to
    // classify a surface. Sources are native shader_dec.bundle m_ParsedForm names/path IDs.
    public static class LiveMonitorShaders
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "Gallop/3D/Live/Stage/Monitor", "UmaViewer/Live/Monitor" },
            { "Gallop/3D/Live/Stage/MonitorAdditive", "UmaViewer/Live/MonitorAdditive" },
            { "Gallop/3D/Live/Stage/MonitorAdditiveProjector", "UmaViewer/Live/MonitorAdditiveProjector" },
            { "Gallop/3D/Live/Stage/StageMonitorBlendTransparent", "UmaViewer/Live/StageMonitorBlendTransparent" },
            { "Gallop/3D/Live/Stage/StageMonitorBlendProjectorTransparent", "UmaViewer/Live/StageMonitorBlendProjectorTransparent" },
            { "Gallop/3D/Live/Stage/MonitorOverlayGlayAlpha", "UmaViewer/Live/MonitorOverlayGlayAlpha" },
            { "Gallop/3D/Bg/MonitorFog", "UmaViewer/Live/MonitorFog" }
        };
        public static bool TryResolve(string nativeName, out Shader shader)
        {
            shader = null;
            if (nativeName == null || !Names.TryGetValue(nativeName, out string port)) return false;
            shader = Shader.Find(port);
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Production monitor shader unavailable: " + port);
            return true;
        }
        public static bool Translate(Material owned)
        {
            if (owned == null) throw new ArgumentNullException(nameof(owned));
            if (owned.shader == null || !TryResolve(owned.shader.name, out var port)) return false;
            int queue = owned.renderQueue;
            owned.shader = port;
            owned.renderQueue = queue;
            return true;
        }
    }
}
