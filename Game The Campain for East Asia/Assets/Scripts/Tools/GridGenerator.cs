using Mono.Cecil.Cil;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] Transform parent;

    [SerializeField] Texture2D heightmap;

    [SerializeField] Material watermat;

    [SerializeField] float minHeight = 0.1f;
    [SerializeField] float maxHeight = 0.7f;


    [SerializeField] int columns = 3;
    [SerializeField] int rows = 3;

    [ContextMenu("Generate Grid")]
    private void GenerateGrid()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = (col + (row % 2) * 0.5f) * 1.732f;
                float z = row * 1.5f;

                float pixelWidth = columns > 1 ? (float)col / (columns - 1) : 0.5f;
                float pixelHeight = rows > 1 ? (float)row / (rows - 1) : 0.5f;

                float value = heightmap.GetPixelBilinear(pixelWidth, pixelHeight).grayscale;

                float height = Mathf.Lerp(minHeight, maxHeight, value);

                GameObject clone = Instantiate(prefab, parent);
                clone.transform.localPosition = new Vector3(x, 0, z);

                clone.transform.localScale = new Vector3(1, height, 1);

                if (height <= minHeight)
                {
                    clone.GetComponentInChildren<MeshRenderer>().material = watermat;
                }
            }
        }
    }





}
