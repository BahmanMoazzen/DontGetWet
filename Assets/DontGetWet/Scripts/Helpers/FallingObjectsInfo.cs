using UnityEngine;

[CreateAssetMenu(fileName = "FallingObjectsInfo", menuName = "Don't Get Wet/FallingObject")]
public class FallingObjectsInfo : ScriptableObject
{
    public string objectName;
    public Sprite objectSprite;
    public GameObject objectBody;
    public Vector2 objectSpeed;
    public int objectScore;

}
