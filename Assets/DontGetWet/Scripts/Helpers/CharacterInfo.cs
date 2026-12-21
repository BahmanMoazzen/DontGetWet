using UnityEngine;

[CreateAssetMenu(fileName = "CharacterInfo", menuName = "Don't Get Wet/CharacterInfo")]
public class CharacterInfo : ScriptableObject
{
    public string CharacterName;
    public string CharacterBio;
    public int CharacterHealth;
    public AudioClip[] CharacterSound;
    public AudioClip[] CharacterContactSounds;
    public GameObject CharacterPrefab;

}
