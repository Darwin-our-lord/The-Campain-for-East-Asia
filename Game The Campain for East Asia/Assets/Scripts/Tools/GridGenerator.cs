using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] GameObject emptyPrefab;
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform parent;

    [SerializeField] Texture2D heightmap;

    [SerializeField] Material watermat;

    [SerializeField] float minHeight = 0.1f;
    [SerializeField] float maxHeight = 0.7f;


    [SerializeField] int columns = 3;
    [SerializeField] int rows = 3;

    [SerializeField] int rowsPrChunk = 20;
    [SerializeField] int columnsPrChunk = 20;

    [ContextMenu("Generate Grid")]
    private void GenerateGrid()
    {
        Dictionary<(int, int), Transform> fullChunkParentsDic = new Dictionary<(int, int), Transform>();
        for (int rowrow = 0; rowrow < rows / rowsPrChunk; rowrow++)
        {
            for (int colcol = 0; colcol < columns / columnsPrChunk; colcol++)
            {
                Transform FullChunkParent = Instantiate(emptyPrefab, parent).transform;
                FullChunkParent.gameObject.name = $"Chunk : {rowrow * rowsPrChunk}, {colcol * columnsPrChunk}";
                FullChunkParent.gameObject.tag = "ChunkParent";

                fullChunkParentsDic.Add((rowrow* rowsPrChunk, colcol * columnsPrChunk), FullChunkParent);

                Transform detailParent = Instantiate(emptyPrefab, FullChunkParent).transform;
                detailParent.gameObject.name = $"Detailed";

                Transform chunkParent = Instantiate(emptyPrefab, FullChunkParent).transform;
                chunkParent.gameObject.name = $"Chunked";
            }
        }

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Transform detailParent = fullChunkParentsDic[(Mathf.RoundToInt(row / rowsPrChunk) * rowsPrChunk, 
                    Mathf.RoundToInt(col / columnsPrChunk) * columnsPrChunk)].GetChild(0);

                float x = (col + (row % 2) * 0.5f) * 1.732f;
                float z = row * 1.5f;

                Vector3 pos = new Vector3(x, 0, z) - detailParent.position;

                float pixelWidth = columns > 1 ? (float)col / (columns - 1) : 0.5f;
                float pixelHeight = rows > 1 ? (float)row / (rows - 1) : 0.5f;

                float value = heightmap.GetPixelBilinear(pixelWidth, pixelHeight).grayscale;

                float height = Mathf.Lerp(minHeight, maxHeight, value);

                GameObject clone = Instantiate(prefab, detailParent);
                clone.transform.localPosition = pos;

                clone.transform.localScale = new Vector3(1, height, 1);

                if (height <= minHeight)
                {
                    clone.GetComponentInChildren<MeshRenderer>().material = watermat;
                }
            }
        }

        //make chunks!!
        foreach (var input in fullChunkParentsDic)
        {
            Transform detailParent = input.Value.GetChild(0);
            Transform chunkParent = input.Value.GetChild(1);
            
            MeshFilter[] meshFilters =  detailParent.GetComponentsInChildren<MeshFilter>();
            CombineInstance[] instances = new CombineInstance[meshFilters.Length];

            for (int j = 0; j < meshFilters.Length; j++)
            {
                var meshFilter = meshFilters[j];

                instances[j] = new CombineInstance
                {
                    mesh = meshFilter.sharedMesh,
                    transform = meshFilter.transform.localToWorldMatrix,
                };

                //meshFilter.gameObject.SetActive(false); chunkamanger can manage thsi dw
            }

            Mesh combinedMesh = new Mesh();
            combinedMesh.CombineMeshes(instances);

            GameObject chunk = Instantiate(chunkPrefab, chunkParent);
            chunk.gameObject.name = "ChunkObj";
            chunk.GetComponent<MeshFilter>().mesh = combinedMesh;
        }


        ChunkManager.instance.SetChunkParents();
        ChunkManager.instance.SettleChunksVisual();
    }





}
