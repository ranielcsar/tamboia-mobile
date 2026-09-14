using UnityEngine;
using TMPro;

public class CalcUI : MonoBehaviour
{
  public TextMeshProUGUI leftNumberText;
  public TextMeshProUGUI rightNumberText;
  public TextMeshPro levelText;
  public TextMeshPro scoreText;

  private void Start()
  {
    UpdateDisplay(null, null);
    UpdateScoreAndLevel(0, 1);
  }

  public void UpdateDisplay(int? a, int? b)
  {
    if (leftNumberText != null)
      leftNumberText.text = a.HasValue ? a.Value.ToString() : "?";

    if (rightNumberText != null)
      rightNumberText.text = b.HasValue ? b.Value.ToString() : "?";
  }

  public void UpdateScoreAndLevel(int score, int level)
  {
    if (levelText != null)
      levelText.text = $"nível: {level}";

    if (scoreText != null)
      scoreText.text = $"{score} pontos";
  }
}