using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddMap : MonoBehaviour
{
    public int[,] mapArr;
    public int mapSize;
    public GameObject mapObj;
    private void Start()
    {
        mapArr = new int[mapSize, mapSize];

        for (int i = 0; i < mapSize; i++)
        {
            for (int j = 0; j < mapSize; j++)
            {
                mapArr[i, j] = 1;
                Instantiate(mapObj, new Vector3(-mapSize / 2 + i, -1f, -mapSize / 2 + j), Quaternion.identity, transform);
            }
        }
    }
}
