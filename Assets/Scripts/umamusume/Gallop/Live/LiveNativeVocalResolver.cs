using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live
{
    public sealed class LiveNativeVocalBinding
    {
        public int PartIndex { get; }
        public int ActorIndex { get; }
        public int SourceIndex => Actor.Selection.SourceIndex;
        public LiveActorContext Actor { get; }
        public int VocalCharacterId { get; }
        public LiveNativeRosterSoundBank Sound { get; }
        public string SoundKey => Sound?.SoundKey;
        public UmaDatabaseEntry Acb => Sound?.Acb;
        public UmaDatabaseEntry Awb => Sound?.Awb;
        internal LiveNativeVocalBinding(int part, int actorIndex, LiveActorContext actor, int vocal, LiveNativeRosterSoundBank sound)
        { PartIndex = part; ActorIndex = actorIndex; Actor = actor; VocalCharacterId = vocal; Sound = sound; }
    }

    public sealed class LiveNativeVocalPlan
    {
        public int MusicResourceId { get; }
        public LiveNativeRosterSoundBank Music { get; }
        public IReadOnlyList<LiveNativeVocalBinding> Vocals { get; }
        public IReadOnlyList<LiveNativeRosterSoundBank> AdditionalVoices { get; }
        public IReadOnlyList<string> PreloadIssues { get; }
        public IReadOnlyList<string> Issues { get; }
        public LiveNativeRosterCommentaryPlan Commentary { get; }
        // Loading bank bytes is not permission to play an unscheduled commentary CueId0.
        public bool CanPreload => PreloadIssues.Count == 0 && Music != null;
        public bool IsReady => CanPreload && Issues.Count == 0;
        public IReadOnlyList<UmaDatabaseEntry> PreloadEntries { get; }
        internal LiveNativeVocalPlan(int music, LiveNativeRosterSoundBank orchestra,
            List<LiveNativeVocalBinding> vocals, List<LiveNativeRosterSoundBank> voices, List<string> issues,
            LiveNativeRosterCommentaryPlan commentary = null)
        {
            MusicResourceId = music; Music = orchestra; Commentary = commentary;
            Vocals = vocals.AsReadOnly(); AdditionalVoices = voices.AsReadOnly(); PreloadIssues = issues.AsReadOnly();
            var admissionIssues = new List<string>(issues);
            if (voices.Count != 0 && commentary == null)
                admissionIssues.Add("Native commentary VoiceAcb is preloaded but requires its authored event/cue schedule before playback.");
            if (commentary != null) admissionIssues.AddRange(commentary.Issues);
            Issues = admissionIssues.AsReadOnly();
            var banks = new List<LiveNativeRosterSoundBank>(voices);
            if (orchestra != null) banks.Add(orchestra);
            banks.AddRange(vocals.Where(v => v.Sound != null).Select(v => v.Sound));
            PreloadEntries = Array.AsReadOnly(banks.SelectMany(bank => bank.PreloadEntries)
                .GroupBy(entry => entry.Name, StringComparer.Ordinal).Select(group => group.First()).ToArray());
        }
        public void RequirePreloadReady()
        {
            if (!CanPreload) throw new InvalidOperationException("Native audio preload is unresolved: " + string.Join("; ", PreloadIssues));
        }
        public LiveNativeVocalPlan BindCommentary(IReadOnlyList<LiveNativeRosterCommentaryTrack> tracks)
        {
            if (AdditionalVoices.Count > 1) throw new InvalidOperationException("Native commentary expects one selected VoiceCueSheetPath.");
            var commentary = new LiveNativeRosterCommentaryPlan(AdditionalVoices.Count == 0 ? null : AdditionalVoices[0], tracks);
            return new LiveNativeVocalPlan(MusicResourceId, Music, Vocals.ToList(), AdditionalVoices.ToList(), PreloadIssues.ToList(), commentary);
        }
        public void RequireReady()
        {
            if (!IsReady) throw new InvalidOperationException("Native live audio is unresolved; no substitute voice/bank will be loaded. "
                + string.Join("; ", Issues));
        }
    }

    public static class LiveNativeVocalResolver
    {
        // October ResourcePath.GetSongCharaCueSheetPath0x33B1700 literal41339;
        // Director.RegisterSongCueSheet0x4D32DBD supplies variation1. Sound/l/ and
        // .acb/.awb are AudioManager constants, not a basename search/roster whitelist.
        public static string VocalAcbKey(int musicResourceId, int characterId)
        {
            if (musicResourceId <= 0 || characterId <= 0) throw new ArgumentOutOfRangeException("Native audio identities must be positive.");
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "sound/l/{0:D4}/snd_bgm_live_{0:D4}_chara_{1:D4}_01.acb", musicResourceId, characterId);
        }

        public static LiveNativeVocalPlan Resolve(LiveResourcePlan resources, IReadOnlyList<LiveActorPlan> actors,
            int singerCount, LiveNativeVocalPolicy policy, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Func<UmaDatabaseEntry, bool> isLocal, Func<UmaDatabaseEntry, byte[]> readAcb = null,
            LiveNativeRosterAudioContext context = null)
        {
            if (resources == null) throw new ArgumentNullException(nameof(resources));
            if (actors == null) throw new ArgumentNullException(nameof(actors));
            if (policy == null) throw new ArgumentNullException(nameof(policy));
            if (assets == null) throw new ArgumentNullException(nameof(assets));
            if (isLocal == null) throw new ArgumentNullException(nameof(isLocal));
            if (singerCount < 0) throw new ArgumentOutOfRangeException(nameof(singerCount));
            var issues = new List<string>();
            var vocals = new List<LiveNativeVocalBinding>();
            var voices = new List<LiveNativeRosterSoundBank>();
            var banks = new Dictionary<string, LiveNativeRosterSoundBank>(StringComparer.Ordinal);
            int music = resources.MusicResourceId ?? 0;
            if (music <= 0 || policy.MusicId != music)
                issues.Add("Eligibility must describe resolved MusicResourceId, not a different logical music ID.");
            if (actors.Any(actor => actor == null)) issues.Add("Every native actor needs its immutable original context.");
            if (singerCount > 0 && actors.Count == 0) issues.Add("Song parts require an explicit actor; none was supplied.");
            LiveNativeRosterSoundBank Bank(string key)
            {
                if (banks.TryGetValue(key, out var present)) return present;
                var bank = LiveNativeRosterSoundBank.Resolve(key, assets, isLocal, readAcb, context);
                banks.Add(key, bank);
                foreach (string issue in bank.Program.Issues) issues.Add(key + ": " + issue);
                return bank;
            }
            LiveNativeRosterSoundBank ResourceBank(string role)
            {
                var selected = resources.Resources.Where(resource => resource.Role == role).ToArray();
                if (selected.Length != 1 || selected[0].Resolution.Status != LiveResourceStatus.Found)
                    throw new InvalidOperationException(role + " is not one resolved exact resource. Preserve the native Oke/voice selection context.");
                return Bank(selected[0].Resolution.Location.CatalogKey);
            }
            LiveNativeRosterSoundBank orchestra = null;
            try { orchestra = ResourceBank("OkeAcb"); }
            catch (Exception error) when (LiveNativeRosterSoundBank.IsDataError(error)) { issues.Add("Music: " + error.Message); }
            if (resources.VoiceResourceMode.GetValueOrDefault() != 0)
            {
                try
                {
                    var selectedVoice = resources.Resources.Where(resource => resource.Role == "VoiceAcb").ToArray();
                    if (selectedVoice.Length != 1 || selectedVoice[0].Resolution.Status != LiveResourceStatus.Found)
                        throw new InvalidOperationException("VoiceAcb is not one exact selected native resource.");
                    voices.Add(LiveNativeRosterSoundBank.Preload(selectedVoice[0].Resolution.Location.CatalogKey,
                        assets, isLocal, readAcb, context));
                }
                catch (Exception error) when (LiveNativeRosterSoundBank.IsDataError(error)) { issues.Add("Commentary: " + error.Message); }
            }
            if (music > 0 && policy.MusicId == music && actors.Count > 0 && actors.All(actor => actor != null))
            {
                bool repeatedLead = actors.Count < singerCount;
                var excluded = new HashSet<int>();
                if (!repeatedLead)
                {
                    foreach (var actor in actors.Take(singerCount))
                    {
                        excluded.Add(actor.Context.CharacterId);
                        if (actor.Context.VocalCharacterId > 0) excluded.Add(actor.Context.VocalCharacterId);
                    }
                }
                bool validShuffle = context?.HasShuffle == true
                    && context.ShuffledCharacterIds.Count == policy.RawCharacterIds.Count
                    && new HashSet<int>(context.ShuffledCharacterIds).SetEquals(policy.RawCharacterIds);
                if (context?.HasShuffle == true && !validShuffle)
                    issues.Add("Native shuffle context is not a permutation of the complete raw master character pool.");
                int leadSinger = 0;
                for (int part = 0; part < singerCount; part++)
                {
                    // GetSingCharaIdList0x3809A25: when fewer actors than song parts, the
                    // native lead actor supplies every part. Resolve once, not modulo/pad.
                    int actorIndex = repeatedLead ? 0 : part;
                    var actor = actors[actorIndex].Context;
                    int singer = repeatedLead && part > 0 ? leadSinger : policy.ResolveCharacter(actor);
                    if (singer <= 0 && validShuffle && (!repeatedLead || part == 0))
                    {
                        // This is the native ordered eligibility branch, not random asset fallback.
                        foreach (int candidate in context.ShuffledCharacterIds)
                            if ((repeatedLead || !excluded.Contains(candidate)) && policy.IsEligible(candidate))
                            { singer = candidate; break; }
                    }
                    if (repeatedLead && part == 0) leadSinger = singer;
                    if (!repeatedLead && singer > 0) excluded.Add(singer);
                    LiveNativeRosterSoundBank bank = null;
                    if (singer <= 0)
                        issues.Add("Part " + part + " / actor " + actor.Selection.IdentityId + " has no eligible original/vocal override"
                            + (validShuffle ? " or nonexcluded native shuffled candidate." : ". Supply explicit native shuffled-singer context; no voice or asset is guessed."));
                    else
                    {
                        try { bank = Bank(VocalAcbKey(music, singer)); }
                        catch (Exception error) when (LiveNativeRosterSoundBank.IsDataError(error))
                        { issues.Add("Part " + part + " / singer " + singer + ": " + error.Message); }
                    }
                    vocals.Add(new LiveNativeVocalBinding(part, actorIndex, actor, singer, bank));
                }
            }
            return new LiveNativeVocalPlan(music, orchestra, vocals, voices, issues);
        }
    }
}
