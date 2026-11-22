using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Gallop.Live;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterLocalEvidenceTests
    {
        // Main opts into LOCAL read-only evidence. No Config/open database/import/network.
        // The index JSON is the bounded native reader's exported metadata, never executable input.
        [Test, Explicit("Requires UMAVIEWER_NATIVE_ROSTER_EVIDENCE from this phase's local native evidence directory.")]
        public void EveryRetainedLocalBankGetsAnExplicitSupportedSilentOrBlockedResult()
        {
            string root = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_ROSTER_EVIDENCE");
            Assert.That(root, Is.Not.Null.And.Not.Empty, "Point at roster-ui-audio evidence root, not a native directory.");
            var rows = JArray.Parse(File.ReadAllText(Path.Combine(root, "catalog-01", "sound-index.json")));
            var assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            var paths = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (JObject row in rows)
            {
                string key = row.Value<string>("n");
                Assert.That(assets.ContainsKey(key), Is.False, "Duplicate exact sound key must not choose first.");
                assets.Add(key, new UmaDatabaseEntry { Name = key, Type = UmaFileType.sound,
                    Url = row.Value<string>("h"), Size = row.Value<long>("l") });
                paths.Add(key, row.Value<string>("local_path"));
            }
            bool Local(UmaDatabaseEntry entry) => paths.TryGetValue(entry.Name, out string path)
                && File.Exists(path) && new FileInfo(path).Length == entry.Size;
            byte[] Read(UmaDatabaseEntry entry)
            {
                var file = new FileInfo(paths[entry.Name]);
                Assert.That(file.Length, Is.LessThanOrEqualTo(LiveNativeRosterSoundBank.MaximumMetadataBytes));
                return File.ReadAllBytes(file.FullName);
            }
            var preservation = JObject.Parse(File.ReadAllText(Path.Combine(root, "catalog-01", "receipt.json")));
            string nativeMeta = ((JObject)preservation["native_inputs_before"]).Properties()
                .Select(property => property.Name).Single(path => Path.GetFileName(path) == "meta" || Path.GetFileName(path) == "meta_umaviewer");
            var context = LiveNativeRosterAudioContext.ReadInstalled(Path.GetDirectoryName(nativeMeta));
            int accounted = 0, supported = 0, blocked = 0, silent = 0;
            foreach (var acb in assets.Values.Where(entry => entry.Name.EndsWith(".acb", StringComparison.Ordinal)))
            {
                accounted++;
                try
                {
                    var bank = LiveNativeRosterSoundBank.Resolve(acb.Name, assets, Local, Read, context);
                    Assert.That(bank.Acb.Name, Is.EqualTo(acb.Name));
                    Assert.That(bank.Program.Notes.All(note => bank.Waves.Any(wave => wave.WaveformIndex == note.WaveformIndex)), Is.True);
                    if (bank.CanPlay)
                    {
                        LiveNativeRosterHcaValidation.Validate(bank, entry => new FileStream(paths[entry.Name], FileMode.Open, FileAccess.Read, FileShare.Read));
                        supported++; if (bank.IsSilent) silent++;
                    }
                    else { blocked++; Assert.That(bank.Program.Issues, Is.Not.Empty); }
                }
                catch (Exception error) when (error is IOException || error is InvalidOperationException || error is NotSupportedException || error is ArgumentException)
                { blocked++; TestContext.Out.WriteLine(acb.Name + " BLOCKED " + error.Message); }
            }
            Assert.That(accounted, Is.EqualTo(assets.Values.Count(entry => entry.Name.EndsWith(".acb", StringComparison.Ordinal))));
            Assert.That(accounted, Is.EqualTo(supported + blocked));
            TestContext.Out.WriteLine("Native ACB source accounting only: " + supported + " supported, " + silent + " authored silent, "
                + blocked + " explicit blocked; not audio playback/reference parity.");
        }
    }
}
