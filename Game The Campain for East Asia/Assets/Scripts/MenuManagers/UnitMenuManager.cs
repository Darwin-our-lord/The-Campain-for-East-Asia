using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum unitUiMenuType
{
    movement,
    air,
    logi,
    eng,
    special,
    combat,
    recon,
    info
}
public class UnitMenuManager : MonoBehaviour
{
    [SerializeField] GameObject UnitMenuUI;
    [SerializeField] TMP_Text UnitUINameText;
    [SerializeField] GameObject UnitUIInfoPicture;
    [SerializeField] Dictionary<unitUiMenuType,GameObject> unitUIMenus;

    BattlegroupScript selectedBattlegroup;

    public void ActivateUnitMenu(BattlegroupScript battlegroup)
    {
        UnitMenuUI.SetActive(true);
        selectedBattlegroup = battlegroup;

        SetUnitUiMenuInfo();
    }
    public void DeactivateUnitMenu()
    {
        UnitMenuUI.SetActive(false);
        selectedBattlegroup = null;
    }

    void SetUnitUiMenuInfo()
    {
        Battlegroup battlegroupInfo = selectedBattlegroup.battlegroupInfo;
        if (battlegroupInfo.battlegroupSprite != null) UnitUIInfoPicture.GetComponent<Image>().sprite = battlegroupInfo.battlegroupSprite;
        if(battlegroupInfo.battlegroupName != null) UnitUINameText.text = battlegroupInfo.battlegroupName;
    }

    public void ChangeActiveUnitUiMenu(unitUiMenuType type)
    {
        foreach (var menu in unitUIMenus) 
        {
            if (menu.Value.activeSelf) menu.Value.SetActive(false);
        }

        unitUIMenus[type].SetActive(true);
    }




}
