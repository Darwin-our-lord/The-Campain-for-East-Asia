using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;

    InputAction SelectAction;

    public Material highlightMaterial;
    private Material originalMaterialHighlight;
    private Transform highlightedOBJ;


    private void Awake()
    {
        SelectAction = InputSystem.actions.FindAction("Select", throwIfNotFound: true);
    }

    public void Update()
    {
        Collider[] hitColliders = Physics.OverlapBox(gameObject.transform.position, transform.forward*15, transform.rotation, layerMask);
        Collider newCurrentHover = null;
        if (hitColliders != null)
        {
            foreach (Collider col in hitColliders)
            {
                if (newCurrentHover == null)
                {
                    newCurrentHover = col;
                    Debug.Log("yes man");
                }
                else if(Vector3.Distance(col.gameObject.transform.position, transform.position) <
                        Vector3.Distance(newCurrentHover.gameObject.transform.position, transform.position))
                {
                    newCurrentHover = col;
                    Debug.Log("wow man2");
                }
            }
            if (newCurrentHover == highlightedOBJ)
            {
                return;
            }
            else
            {
                ResetLastHovered();
            }

            //highlight the object
            highlightedOBJ = newCurrentHover.transform;

            originalMaterialHighlight = highlightedOBJ.GetComponent<MeshRenderer>().material;

            highlightedOBJ.GetComponent<MeshRenderer>().material = highlightMaterial;


            if (SelectAction.WasPressedThisFrame())
            {
                //actually select the object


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

}
