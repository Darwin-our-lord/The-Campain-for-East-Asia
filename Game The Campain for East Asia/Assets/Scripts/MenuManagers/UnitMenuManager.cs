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
    [SerializeField] Dictionary<unitUiMenuType,GameObject> unitUIMenus;
    
    public void ChangeActiveUnitUiMenu(unitUiMenuType type)
    {
        foreach (var menu in unitUIMenus) 
        {
            if (menu.Value.activeSelf) menu.Value.SetActive(false);
        }

        unitUIMenus[type].SetActive(true);
    }




}
