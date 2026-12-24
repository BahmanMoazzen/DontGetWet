using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] Transform[] spawnPlaces;
    [SerializeField] FallingObjectsInfo[] spawnItems;
    List<GameObject> allObjects;
    int[] spawnPositionIndice;
    private void Start()
    {
        allObjects = new List<GameObject>();
        StartCoroutine(SpawnItems());
    }
    public void SetSpawnPositions(int[] iPositionIndice)
    {
        spawnPositionIndice = iPositionIndice;

    }
    public void SetSpawnObjects(FallingObjectsInfo[] iObjects)
    {
        spawnItems = iObjects;
    }
    IEnumerator SpawnItems()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 3f));
            int spawnIndex = Random.Range(0, spawnPositionIndice.Length);
            int itemIndex = Random.Range(0, spawnItems.Length);
            GameObject spawnedItem = Instantiate(spawnItems[itemIndex].objectBody, spawnPlaces[spawnPositionIndice[spawnIndex]].position, Quaternion.identity);
            spawnedItem.GetComponent<FallingObjectController>().SetObjectData(spawnItems[itemIndex]);
            allObjects.Add(spawnedItem);
        }
    }



}
