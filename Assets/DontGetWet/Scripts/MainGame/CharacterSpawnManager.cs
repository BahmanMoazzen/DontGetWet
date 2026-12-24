using System.Collections;
using UnityEngine;

public class CharacterSpawnManager : MonoBehaviour
{
    int[] spawnPositionIndice;
    [SerializeField] Transform[] characterSpawnPositions;
    public void SetSpawnPositions(int[] iPositionIndice)
    {
        spawnPositionIndice = iPositionIndice;

    }
    public void SetCharacterDatas(CharacterInfo[] iCharacterDatas)
    {
        for (int i = 0; i < iCharacterDatas.Length; i++)
        {
            GameObject characterGO = Instantiate(iCharacterDatas[i].CharacterPrefab, characterSpawnPositions[spawnPositionIndice[i]].position, Quaternion.identity);
            characterGO.AddComponent<CharacterController>().SetCharacter(iCharacterDatas[i]);
        }
    }


    IEnumerator Start()
    {
        yield return 0;
        
    }
}
