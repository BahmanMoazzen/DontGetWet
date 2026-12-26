using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //public static GameManager Instance { get; private set; }

    public GameDataInfo GameData;

    [SerializeField] SpawnManager aboveSpawnManager, leftSpawnManager;


    [SerializeField] UIManager UIManager;
    [SerializeField] CharacterSpawnManager characterSpawnManager;

    int totalScore = 0;

    private void Awake()
    {
        //if (Instance != null && Instance != this)
        //{
        //    Destroy(this.gameObject);
        //}
        //else
        //{
        //    Instance = this;
        //}

        FallingObjectController.OnObjectClicked += updateScore;

        aboveSpawnManager.SetSpawnObjects(GameData.GetAboveFallingObjects());
        leftSpawnManager.SetSpawnObjects(GameData.GetLeftFallingObjects());

    }
    void createRandomIndex()
    {
        int[] randomIndex = new int[3];
        for (int i = 0; i < randomIndex.Length; i++)
        {
            randomIndex[i] = Random.Range(0, 5);
            for (int j = 0; j < i; j++)
            {
                if (randomIndex[i] == randomIndex[j])
                {
                    i--;
                    break;
                }
            }
        }
        aboveSpawnManager.SetSpawnPositions(randomIndex);
        leftSpawnManager.SetSpawnPositions(randomIndex);
        characterSpawnManager.SetSpawnPositions(randomIndex);
    }
    IEnumerator Start()
    {
        yield return 0;
        UIManager.UpdateScore(0);
        Instantiate(GameData.GetMainGameBGs, Vector3.zero, Quaternion.identity);
        createRandomIndex();
        
        characterSpawnManager.SetCharacterDatas(GameData.CharacterDatas);


    }

    void updateScore(int iScore)
    {
        totalScore += iScore;
        UIManager.UpdateScore(totalScore);
    }
}
