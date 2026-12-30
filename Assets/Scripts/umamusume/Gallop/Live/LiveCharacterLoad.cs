using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Gallop.Live
{
    // A data-only snapshot: changing a UI selector during an asynchronous load cannot change
    // the performer, costume or source slot which was used to resolve the live's resources.
    public sealed class LiveCharacterLoad
    {
        public int SourceIndex { get; }
        public CharaEntry CharaEntry { get; }
        public string CostumeId { get; }
        public string HeadCostumeId { get; }
        public int? OriginalDressId { get; }
        public bool IsExpansion { get; }
        public bool RequireExactModel { get; }
        public LiveExpansionModel ExpansionModel { get; }
        public LiveBodyTexturePlan BodyTextures { get; }
        public LiveActorPlan ActorPlan { get; }
        public UmaVrmSelection VrmOverride { get; private set; }
        public int VocalCharacterId => ActorPlan?.Context.VocalCharacterId ?? 0;
        public IReadOnlyList<int> DressIds => ActorPlan?.Context.Selection.DressIds;
        readonly LiveModelRow characterData;
        public DataRow CharaData => characterData?.ToDataRow();

        public LiveCharacterLoad(int sourceIndex, CharaEntry character, string costumeId,
            string headCostumeId, bool requireExactModel, int? originalDressId = null, LiveBodyTexturePlan bodyTextures = null)
        {
            if (character == null) throw new ArgumentNullException(nameof(character));
            if (sourceIndex < 0) throw new ArgumentOutOfRangeException(nameof(sourceIndex));
            SourceIndex = sourceIndex;
            CharaEntry = new CharaEntry { Id = character.Id, IsMob = character.IsMob,
                Name = character.Name, EnName = character.EnName, ThemeColor = character.ThemeColor, Icon = character.Icon };
            CostumeId = costumeId; HeadCostumeId = headCostumeId;
            OriginalDressId = originalDressId; RequireExactModel = requireExactModel || bodyTextures != null;
            BodyTextures = bodyTextures;
        }

        public LiveCharacterLoad(int sourceIndex, CharaEntry character, LiveActorPlan plan, bool isExpansion = false)
            : this(sourceIndex, character, plan?.Models[0].CostumeId, plan?.Models[0].HeadCostumeId, true,
                plan?.Models[0].DressId)
        {
            ActorPlan = plan ?? throw new ArgumentNullException(nameof(plan));
            if (character.Id != plan.Context.Selection.IdentityId || character.IsMob != plan.Context.IsMob)
                throw new ArgumentException("Character identity does not match the immutable native actor plan.", nameof(character));
            IsExpansion = isExpansion;
            characterData = plan.Context.MobData ?? plan.Context.CharacterData;
        }

        internal LiveCharacterLoad WithVrm(UmaVrmSelection selection)
        {
            VrmOverride = selection;
            return this;
        }

        public static LiveCharacterLoad FromSelection(int index, LiveCharacterSelect member, bool requireExactModel)
        {
            if (member == null) throw new ArgumentNullException(nameof(member));
            if (member.ActorPlan != null) return new LiveCharacterLoad(index, member.CharaEntry, member.ActorPlan).WithVrm(member.VrmOverride);
            return new LiveCharacterLoad(index, member.CharaEntry, member.CostumeId, member.HeadCostumeId,
                requireExactModel, member.OriginalDressId, member.BodyTextures).WithVrm(member.VrmOverride);
        }

        public static LiveCharacterLoad ResolveSelection(int index, LiveCharacterSelect member, LiveModelDataSource data)
        {
            if (member == null) throw new ArgumentNullException(nameof(member));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (member.ActorPlan != null) return new LiveCharacterLoad(index, member.CharaEntry, member.ActorPlan).WithVrm(member.VrmOverride);
            var character = member.CharaEntry ?? throw new InvalidOperationException("No selected character.");
            var actor = character.IsMob ? data.Mob(character.Id) : data.Character(character.Id);
            int gender = actor.Int("sex");
            var matches = data.Dresses.Where(dress => (member.OriginalDressId.HasValue ? dress.Int("id") == member.OriginalDressId.Value
                : dress.Int("use_live") > 0 && (dress.Int("chara_id") == 0 || dress.Int("chara_id") == character.Id)
                && Costume(dress, gender) == member.CostumeId)).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException("String-only live costume has no unique raw dress_data match for " + character.Id
                    + " / " + member.CostumeId + ". Select an explicit native dress ID.");
            var dress = matches[0];
            if (Costume(dress, gender) != member.CostumeId)
                throw new InvalidOperationException("OriginalDressId and selected costume disagree.");
            int head = -1;
            if (!string.IsNullOrEmpty(member.HeadCostumeId) && !int.TryParse(member.HeadCostumeId,
                System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out head))
                throw new InvalidOperationException("Selected native head subtype is not an integer.");
            int color = member.BodyTextures?.DressColorId ?? -1; // CharacterInfo/Rebuild native unselected color sentinel ->0.
            var selection = new LiveActorSelection(index, character.IsMob ? 1 : character.Id, character.IsMob ? character.Id : 0,
                new[] { dress.Int("id"), -1 }, new[] { color, -1 }, new[] { head, -1 }, source: LiveActorSource.FreeChoice);
            return new LiveCharacterLoad(index, character, LiveNativeModelResolver.Resolve(selection, data)).WithVrm(member.VrmOverride);
        }
        static string Costume(LiveModelRow dress, int gender)
        {
            if (dress.Int("body_type") >= 100) return dress.Int("body_type_sub").ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
            int parts = LiveNativeModelResolver.BodyParts(gender, dress.Int("body_shape"), dress.Int("use_gender") != 0);
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:D4}_{1:D2}_{2:D2}",
                dress.Int("body_type"), dress.Int("body_type_sub"), parts);
        }

        LiveCharacterLoad(LiveCharacterLoad source, LiveExpansionModel model, int? dressId, DataRow charaData)
            : this(source.SourceIndex, source.CharaEntry, model == null ? source.CostumeId : model.CostumeId,
                model == null ? source.HeadCostumeId : model.HeadCostumeId, source.RequireExactModel || model != null,
                dressId ?? source.OriginalDressId, model == null ? source.BodyTextures : model.BodyTextures)
        {
            IsExpansion = true; ExpansionModel = model;
            ActorPlan = model?.ActorPlan ?? source.ActorPlan;
            characterData = charaData == null ? source.characterData : new LiveModelRow(charaData, "chara_data");
        }

        public static IReadOnlyList<LiveCharacterLoad> Expand(LiveSettingsData settings,
            IReadOnlyList<LiveCharacterLoad> selected, int actorCapacity, LiveModelDataSource data)
        {
            if (selected == null) throw new ArgumentNullException(nameof(selected));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (selected.Any(member => member?.ActorPlan == null))
                throw new InvalidOperationException("Resolve every selected actor before native expansion.");
            var expansion = LiveCharacterExpansion.Resolve(settings,
                selected.Select(member => member.ActorPlan.Context.CharacterId).ToArray(), actorCapacity,
                id => data.FindDress(id)?.ToDataRow());
            var result = new List<LiveCharacterLoad>(expansion.Count);
            foreach (var member in expansion)
            {
                var source = selected[member.SourceIndex];
                if (member.Row == null) { result.Add(source); continue; }
                var selection = source.ActorPlan.Context.Selection.WithExpansion(member.DressOverride);
                var actor = LiveNativeModelResolver.Resolve(selection, data);
                result.Add(new LiveCharacterLoad(source.SourceIndex, source.CharaEntry, actor, true));
            }
            return result.AsReadOnly();
        }

        public static IReadOnlyList<LiveCharacterLoad> Expand(LiveSettingsData settings,
            IReadOnlyList<LiveCharacterLoad> selected, int actorCapacity,
            Func<int, DataRow> readDress, Func<int, DataRow> readChara, Func<string, bool> hasAsset)
        {
            if (selected == null) throw new ArgumentNullException(nameof(selected));
            if (selected.Any(member => member?.ActorPlan != null))
                throw new InvalidOperationException("Native actor plans require the LiveModelDataSource expansion overload; the legacy loader cannot consume them.");
            var plan = LiveCharacterExpansion.Resolve(settings,
                selected.Select(member => member.CharaEntry.IsMob ? 1 : member.CharaEntry.Id).ToArray(), actorCapacity, readDress);
            var result = new List<LiveCharacterLoad>(plan.Count);
            foreach (var member in plan)
            {
                var source = selected[member.SourceIndex];
                if (member.Row == null) { result.Add(source); continue; }
                LiveExpansionModel model = null;
                DataRow chara = null;
                if (member.DressOverride != null)
                {
                    if (source.CharaEntry.IsMob)
                        throw new NotSupportedException("A mob CharacterExpansion dress override needs native mob model mapping.");
                    chara = readChara(source.CharaEntry.Id);
                    model = LiveExpansionModelResolver.Resolve(member.DressOverride, source.CharaEntry.Id, chara, hasAsset);
                }
                result.Add(new LiveCharacterLoad(source, model, member.DressOverride?.DressId, chara));
            }
            return result.AsReadOnly();
        }
    }
}
