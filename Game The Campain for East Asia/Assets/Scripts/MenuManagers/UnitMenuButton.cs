using UnityEngine;

public class UnitMenuButton : MonoBehaviour
{
    [SerializeField] private UnitMenuManager manager;
    [SerializeField] private unitUiMenuType menuType;

    public void OnClick()
    {
        manager.ChangeActiveUnitUiMenu(menuType);
    }
}
