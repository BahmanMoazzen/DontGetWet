using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Don't Get Wet/GameData")]
public class GameData : ScriptableObject
{
    [SerializeField] string[] playerNames = { "Girl", "Bald", "Kid" };

    public int CurrentCharacter = 0;

    public string PlayerName(int iOrder)
    {
        if (iOrder >= 0 && iOrder < playerNames.Length)
        {
            return playerNames[iOrder];
        }
        return string.Empty;
    }
}
