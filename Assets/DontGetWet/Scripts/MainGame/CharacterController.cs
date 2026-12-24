using UnityEngine;

public class CharacterController : MonoBehaviour
{
    CharacterInfo characterInfo;

    public void SetCharacter(CharacterInfo iInfo)
    {
        characterInfo = iInfo;
        // Additional initialization code can go here
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision Detected with: " + collision.gameObject.name);
    }
    private void OnMouseDown()
    {
        AudioSource.PlayClipAtPoint(characterInfo.CharacterSound[0], Camera.main.transform.position);
    }
}
