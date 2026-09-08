using UnityEngine;
using TMPro;

public class Fruit : MonoBehaviour
{
  public TextMeshPro textMesh;
  public int value;
  public bool isResultFruit = false;

  public void Setup(int val, bool isResult = false)
  {
    value = val;
    isResultFruit = isResult;
    if (textMesh != null)
    {
      textMesh.text = val.ToString();
    }
  }
}