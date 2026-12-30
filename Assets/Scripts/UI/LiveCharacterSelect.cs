using UnityEngine;
using UnityEngine.UI;

public class LiveCharacterSelect : MonoBehaviour
{
    public CharaEntry CharaEntry;
    public string CostumeId;
    public string HeadCostumeId;
    public int? OriginalDressId;
    public Gallop.Live.LiveBodyTexturePlan BodyTextures;
    public Gallop.Live.LiveActorPlan ActorPlan { get; private set; }
    public Gallop.Live.UmaVrmSelection VrmOverride;

    // CharaSelect.prefab serializes a non-null, all-default CharaEntry (Id=0).
    // A chosen identity, head, dress or immutable plan is never an empty/random slot.
    public bool IsEmpty => ActorPlan == null && !OriginalDressId.HasValue && BodyTextures == null
        && string.IsNullOrEmpty(CostumeId) && string.IsNullOrEmpty(HeadCostumeId)
        && (CharaEntry == null || (CharaEntry.Id == 0 && !CharaEntry.IsMob && CharaEntry.Icon == null
            && string.IsNullOrEmpty(CharaEntry.Name) && string.IsNullOrEmpty(CharaEntry.EnName)
            && string.IsNullOrEmpty(CharaEntry.ThemeColor)));

    public void SetNative(CharaEntry character, Gallop.Live.LiveActorPlan plan)
    {
        if (character == null) throw new System.ArgumentNullException(nameof(character));
        if (plan == null) throw new System.ArgumentNullException(nameof(plan));
        if (character.Id != plan.Context.Selection.IdentityId || character.IsMob != plan.Context.IsMob)
            throw new System.ArgumentException("Selector character does not match native actor plan.");
        CharaEntry = character; ActorPlan = plan;
        CostumeId = plan.Models[0].CostumeId; HeadCostumeId = plan.Models[0].HeadCostumeId;
        OriginalDressId = plan.Models[0].DressId; BodyTextures = null;
    }

    public void SetReference(LiveReferenceRosterMember member)
    {
        if (member == null) throw new System.ArgumentNullException(nameof(member));
        CharaEntry = member.Character; CostumeId = member.CostumeId;
        HeadCostumeId = member.HeadCostumeId; OriginalDressId = member.OriginalDressId;
        BodyTextures = member.BodyTextures; ActorPlan = member.ActorPlan;
    }
    public Image CharaImage;
    public Image CostumeImage;
    public Text IndexText;

    public void SelectChara(UmaViewerUI ui) 
    {
        if (!ui) return;
        ui.CurrentSeletChara = this;
        if (!ui.SelectCharacterPannel.activeInHierarchy)
            ui.ToggleUIPanel(ui.SelectCharacterPannel);
    }

    public void SetValue(CharaEntry charaentry, string costumeId, Sprite costumeSprite, string headCostumeId)
    {
        CharaEntry = charaentry;
        CostumeId = costumeId;
        OriginalDressId = null; // String-only UI selection carries no unambiguous native dress ID.
        BodyTextures = null; ActorPlan = null;
        HeadCostumeId = headCostumeId;
        CharaImage.enabled = true;
        CharaImage.sprite = charaentry.Icon;
        CostumeImage.sprite = costumeSprite;
    }
}

