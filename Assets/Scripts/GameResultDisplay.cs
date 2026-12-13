using System.Text;
using TMPro;
using UnityEngine;

public class GameResultDisplay : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private TextMeshProUGUI scoreText;

    private StringBuilder stringBuilder  = new StringBuilder();
    
    public void DisplayResults(float playerScore)
    {
        stringBuilder.Clear();
        stringBuilder.Append(playerScore);
        scoreText.SetText(stringBuilder);
    }
    
}
