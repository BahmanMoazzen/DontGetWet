using UnityEngine;
using TMPro;
public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    public void UpdateScore(int iScore)
    {
        scoreText.text = iScore.ToString();
    }
}


