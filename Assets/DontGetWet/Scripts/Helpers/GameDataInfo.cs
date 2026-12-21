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
            PlayerPrefs.GetInt(TAG_CURRENT_CHARACTER, value);
        }

    }

    /// <summary>
    /// returns the player name
    /// </summary>
    /// <param name="iOrder">The index of the player</param>
    /// <returns></returns>
    public string PlayerName(int iOrder)
    {
        if (iOrder >= 0 && iOrder < players.Length)
        {
            return players[iOrder].CharacterName;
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
