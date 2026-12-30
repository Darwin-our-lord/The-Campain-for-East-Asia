using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] GameObject UnitMenuUI;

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

                originalMaterialSelected = selectedOBJ.GetComponent<MeshRenderer>().material;

                selectedOBJ.GetComponent<MeshRenderer>().material = selectedMaterial;

                //start unit menu
                UnitMenuUI.SetActive(true);
            }
        }
        else if (SelectAction.WasPressedThisFrame())
        {
            ResetLastHovered();

            //unselect the selected thing
            if (selectedOBJ != null) ResetLastSelected();

            UnitMenuUI.SetActive(false);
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

}
