using System.Collections;
using UnityEngine;

public class Tile : MonoBehaviour
{
    //[Header("Things in tile")]
    //public 

    int coordsX;
    int coordsY;

    private void Awake()
    {
        //StartCoroutine(SetCords()); fix this please!!
    }
    IEnumerator SetCords()
    {
        while (true)
        {
            //define the coordinates of the tile based on its position in the grid
            yield return new WaitForSeconds(0.1f);
        }
    }






}
