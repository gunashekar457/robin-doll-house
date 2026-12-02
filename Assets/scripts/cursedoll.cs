using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cursedoll : MonoBehaviour
{
   
    
    public GameObject[] dolls = new GameObject[4];
    public Transform[] spawnpoints;
    private void Start()
    {
        spawndolls();
    }
    public void spawndolls()
    {
        if (dolls == null || dolls.Length == 0 || spawnpoints == null) return;

        int i = 0;
        foreach (Transform spawnPoint in spawnpoints)
        {
            if (dolls[i] != null && spawnPoint != null)
            {
                Instantiate(dolls[i], spawnPoint.position, spawnPoint.rotation);
            }
            i = (i + 1) % dolls.Length;
        }
    }
}
