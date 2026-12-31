using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] UnitMenuManager unitMenuManager;
    [SerializeField] LayerMask layerMask;

    InputAction SelectAction;

    public Material highlightMaterial;
    private Material originalMaterialHighlight;
    private Transform highlightedOBJ;

    public Material selectedMaterial;
    private Material originalMaterialSelected;
    private Transform selectedOBJ;


    private void Awake()
    {
        SelectAction = InputSystem.actions.FindAction("Select", throwIfNotFound: true);
    }

    public void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        Physics.Raycast(ray, out RaycastHit hit, 50f, layerMask);

        Collider hitCollider = hit.collider;

        if (hitCollider != null)
        {
            if (hitCollider.transform == highlightedOBJ && !SelectAction.WasPressedThisFrame() || hitCollider.transform == selectedOBJ)
            {
                return;
            }
            else
            {
                ResetLastHovered();
            }

            //highlight the object
            highlightedOBJ = hitCollider.transform;

            originalMaterialHighlight = highlightedOBJ.GetComponent<MeshRenderer>().material;

            highlightedOBJ.GetComponent<MeshRenderer>().material = highlightMaterial;


            if (SelectAction.WasPressedThisFrame())
            {
                //actually select the object
                ResetLastHovered();

                if (selectedOBJ != null) ResetLastSelected();

                selectedOBJ = hitCollider.transform;

                BattlegroupScript selectedBattlegroup = selectedOBJ.GetComponent<BattlegroupScript>();

                originalMaterialSelected = selectedOBJ.GetComponent<MeshRenderer>().material;

                selectedOBJ.GetComponent<MeshRenderer>().material = selectedMaterial;

                //start unit menu
                unitMenuManager.ActivateUnitMenu(selectedBattlegroup);
            }
        }
        else
        {
            ResetLastHovered();
        }
    }
    void ResetLastHovered()
    {
        if (highlightedOBJ == null) return;
        highlightedOBJ.GetComponent<MeshRenderer>().material = originalMaterialHighlight;

        originalMaterialHighlight = null;
        highlightedOBJ = null;
    }
    void ResetLastSelected()
    {
        selectedOBJ.GetComponent<MeshRenderer>().material = originalMaterialSelected;

        originalMaterialSelected = null;
        selectedOBJ = null;
    }
    public void RemoveUnitUiMenu()
    {
        ResetLastSelected();

        unitMenuManager.DeactivateUnitMenu();
    }

}
