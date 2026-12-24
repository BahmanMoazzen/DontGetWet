using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Don't Get Wet/GameData")]
public class GameDataInfo : ScriptableObject
{
    const string TAG_CURRENT_CHARACTER = "CURRENTCHARACTERTAG";

    /// <summary>
    /// name of the characters
    /// </summary>
    //[SerializeField] string[] playerNames = { "Girl", "Kid", "Bald" };

    /// All the characters in the game.
    [SerializeField] CharacterInfo[] players;

    /// <summary>
    /// the BGs loaded in the main game.
    /// </summary>
    [SerializeField] GameObject[] mainGameBGs;
    /// <summary>
    /// the BGs loaded in the title screen
    /// </summary>
    [SerializeField] GameObject[] titleScreenBGs;

    /// <summary>
    /// above falling objects
    /// </summary>
    [SerializeField] FallingObjectsInfo[] aboveFallingObjects;
    /// <summary>
    /// falling objects from left
    /// </summary>
    [SerializeField] FallingObjectsInfo[] leftFallingObjects;
    /// <summary>
    /// selected character in the title screen.
    /// it can be saved during user experience.
    /// </summary>
    public int CurrentCharacter
    {
        get
        {
            return PlayerPrefs.GetInt(TAG_CURRENT_CHARACTER, 0);
        }
        set
        {
            PlayerPrefs.SetInt(TAG_CURRENT_CHARACTER, value);
        }

    }
    public CharacterInfo[] CharacterDatas
    {
        get
        {
            return players;
        }
    }
    /// <summary>
    /// the info of the current character
    /// </summary>
    public CharacterInfo GetCurrentCharacter
    {
        get
        {
            if (CurrentCharacter >= 0 && CurrentCharacter < players.Length)
            {
                return players[CurrentCharacter];
            }
            return null;
        }
    }
    public FallingObjectsInfo[] GetAboveFallingObjects()
    {
        return aboveFallingObjects;
    }
    public FallingObjectsInfo[] GetLeftFallingObjects()
    {
        return leftFallingObjects;
    }
    public CharacterInfo CurrentCharacterInfo
    {
        get
        {

            return players[CurrentCharacter];

        }
    }
    /// <summary>
    /// returns the player name
    /// </summary>
    /// <param name="iOrder">The index of the player</param>
    /// <returns>Character Name</returns>
    public string PlayerName(int iOrder)
    {
        if (iOrder >= 0 && iOrder < players.Length)
        {
            return players[iOrder].CharacterName;
        }
        return string.Empty;
    }
    /// <summary>
    /// Character Bio 
    /// </summary>
    /// <param name="iOrder">The index of the character</param>
    /// <returns>Character Bio</returns>
    public string PlayerBio(int iOrder)
    {
        if (iOrder >= 0 && iOrder < players.Length)
        {
            return players[iOrder].CharacterBio;
        }
        return string.Empty;
    }
    /// <summary>
    /// returnds the background for the main game.
    /// </summary>
    public GameObject GetMainGameBGs
    {
        get { return mainGameBGs[0]; }
    }
    /// <summary>
    /// returns a back ground for title screen.
    /// </summary>
    public GameObject GetTitleScreenBGs
    {
        get { return titleScreenBGs[0]; }
    }
}
