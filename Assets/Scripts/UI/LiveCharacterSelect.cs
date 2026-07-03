using UnityEngine;
using UnityEngine.UI;

public class LiveCharacterSelect : MonoBehaviour
{
    public CharaEntry CharaEntry;
    public string CostumeId;
    public string HeadCostumeId;
    public int GachaRarity = 3;   // gacha per-slot rarity: 3=SSR(rainbow) / 2=SR(gold) / 1=R(silver). Default 3★.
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
        HeadCostumeId = headCostumeId;
        CharaImage.enabled = true;
        CharaImage.sprite = charaentry.Icon;
        CostumeImage.sprite = costumeSprite;
    }
}

