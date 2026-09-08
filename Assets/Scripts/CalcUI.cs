using UnityEngine;
using TMPro;

public class CalcUI : MonoBehaviour
{
  public TextMeshPro leftNumberText;
  public TextMeshPro rightNumberText;

  private void Start()
  {
    UpdateDisplay(null, null);
  }

  public void UpdateDisplay(int? a, int? b)
  {
    leftNumberText.text = a.HasValue ? a.Value.ToString() : "?";
    rightNumberText.text = b.HasValue ? b.Value.ToString() : "?";
  }
}