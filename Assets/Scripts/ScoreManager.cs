using UnityEngine;

public class ScoreManager : MonoBehaviour
{
  public Snake snake;
  public CalcUI calcUI;

  private int currentScore = 0;
  private int currentLevel = 1;

  void Update()
  {
    if (snake == null) return;

    int newScore = Mathf.Max(0, snake.TailCount);
    int newLevel = (newScore / 15) + 1;

    if (newScore != currentScore || newLevel != currentLevel)
    {
      currentScore = newScore;
      currentLevel = newLevel;
      UpdateUI();
    }
  }

  private void UpdateUI()
  {
    if (calcUI != null)
    {
      calcUI.UpdateScoreAndLevel(currentScore, currentLevel);
    }
  }

  public int GetLevel()
  {
    return currentLevel;
  }
}