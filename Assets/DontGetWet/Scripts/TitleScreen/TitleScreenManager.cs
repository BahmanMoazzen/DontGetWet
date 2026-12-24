using UnityEngine;
using TMPro;

public class TitleScreenManager : MonoBehaviour
{
    const string CHARACTER_INDEX_KEY = "Stat";
    const int MAX_CHARACTER_INDEX = 2;
    int currentCharacterIndex = 0;
    [SerializeField] Animator characterAnimator;
    [SerializeField] GameDataInfo gameData;
    [SerializeField] TextMeshProUGUI playerNameText;
    [SerializeField] TextMeshProUGUI playerBioText;
    public void NextCharacter()
    {
        currentCharacterIndex++;
        if (currentCharacterIndex > MAX_CHARACTER_INDEX)
        {
            currentCharacterIndex = 0;
        }
        setAnimator();
    }
    public void PreviousCharacter()
    {
        currentCharacterIndex--;
        if (currentCharacterIndex < 0)
        {
            currentCharacterIndex = MAX_CHARACTER_INDEX ;
        }
        setAnimator();
    }
    private void Start()
    {
        Instantiate(gameData.GetTitleScreenBGs, Vector3.zero, Quaternion.identity);
        setAnimator();
    }
    void setAnimator()
    {
        characterAnimator.SetInteger(CHARACTER_INDEX_KEY, currentCharacterIndex);
        playerNameText.text = gameData.PlayerName(currentCharacterIndex);
        playerBioText.text = gameData.PlayerBio(currentCharacterIndex);
    }

    public void StartGame()
    {
        gameData.CurrentCharacter = currentCharacterIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }

}
