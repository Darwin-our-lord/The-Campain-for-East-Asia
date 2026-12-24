using NUnit.Framework;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    public static ChunkManager instance;

    [SerializeField]GameObject playerCamera;
    GameObject[] chunkParents;

    public void Awake()
    {
        if (instance == null)
        { 
            instance = this; 
        }
        else
        {
            Debug.LogError("Multible Chunkmanagersss");
            Destroy(this);
        }

    }
    public void SetChunkParents()
    {
        chunkParents = GameObject.FindGameObjectsWithTag("ChunkParent");
    }

    public void SettleChunksVisual()
    {
        if(chunkParents == null)
        {
            SetChunkParents();
        }
        Debug.Log("seettle chunks");

        foreach (GameObject chunkParent in chunkParents)
        {
            if (Vector3.Distance(chunkParent.transform.GetChild(0).GetChild(0).transform.position, playerCamera.transform.position) > 40f)
            {
                chunkParent.transform.GetChild(1).gameObject.SetActive(true);

                chunkParent.transform.GetChild(0).gameObject.SetActive(false); //detailed
                Debug.Log("datils off");
            }
            else
            {
                chunkParent.transform.GetChild(1).gameObject.SetActive(false);

                chunkParent.transform.GetChild(0).gameObject.SetActive(true); //detailed
                Debug.Log("datils on");
            }
        }
    }
    
}
