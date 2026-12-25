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

        foreach (GameObject chunkParent in chunkParents)
        {
            int id = chunkParent.transform.GetChild(0).childCount / 2;
            if (Vector3.Distance(chunkParent.transform.GetChild(0).GetChild(id).transform.position, playerCamera.transform.position) > 80f)
            {
                chunkParent.transform.GetChild(1).gameObject.SetActive(true);

                chunkParent.transform.GetChild(0).gameObject.SetActive(false); //detailed
            }
            else
            {
                chunkParent.transform.GetChild(1).gameObject.SetActive(false);

                chunkParent.transform.GetChild(0).gameObject.SetActive(true); //detailed
            }
        }
    }
    
}
