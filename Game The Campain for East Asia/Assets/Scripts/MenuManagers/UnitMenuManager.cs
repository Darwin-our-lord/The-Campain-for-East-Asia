using System.Collections.Generic;
using UnityEngine;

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
    [SerializeField] Dictionary<unitUiMenuType,GameObject> unitUIMenus;

    BattlegroupScript selectedBattlegroup;

    public void ActivateUnitMenu(BattlegroupScript battlegroup)
    {
        UnitMenuUI.SetActive(true);
        selectedBattlegroup = battlegroup;
    }
    public void DeactivateUnitMenu()
    {
        UnitMenuUI.SetActive(false);
        selectedBattlegroup = null;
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
