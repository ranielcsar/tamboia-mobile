using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SpawnFood : MonoBehaviour
{
  public GameObject foodPrefab;
  public AdjustBorders borders;
  public Snake snake;
  public CalcUI calcUI;

  private int? valueA = null;
  private int? valueB = null;

  private GameObject currentNormalFruit;
  private GameObject currentResultFruit;
  private List<GameObject> extraFruits = new List<GameObject>();

  void Start()
  {
    ResetGame();
  }

  void Update()
  {
    UpdateExtraFruits();
  }

  public void OnFruitEaten(Fruit eatenFruit)
  {
    if (eatenFruit.isResultFruit)
    {
      ResetGame();
      if (snake != null) snake.Grow();
      return;
    }

    GameObject eatenObj = eatenFruit.gameObject;
    bool isExtra = extraFruits.Contains(eatenObj);

    if (isExtra)
    {
      extraFruits.Remove(eatenObj);
      Destroy(eatenObj);
    }

    if (valueA == null)
    {
      valueA = eatenFruit.value;

      if (!isExtra)
      {
        DestroyCurrentFruits();
        SpawnNormalFruit(null);
      }

      calcUI.UpdateDisplay(valueA, null);
      return;
    }

    if (valueB == null)
    {
      valueB = eatenFruit.value;

      if (!isExtra)
      {
        DestroyCurrentFruits();
      }

      calcUI.UpdateDisplay(valueA, valueB);

      if (valueA == 1 && valueB == 1)
      {
        ResetGame();
        if (snake != null) snake.Shrink();
        return;
      }

      int resultValue = CalculateResultValue(valueA.Value, valueB.Value);
      SpawnResultFruit(resultValue);

      if (currentNormalFruit == null)
      {
        SpawnNormalFruit(resultValue);
      }
      return;
    }

    if (!isExtra)
    {
      DestroyCurrentFruits();
    }

    ResetGame();
    if (snake != null) snake.Shrink();
  }

  private int CalculateResultValue(int a, int b)
  {
    return a * b;
  }

  private List<int> GetCandidates(int resultVal, int a, int b)
  {
    List<int> rawCandidates = new List<int>
    {
      a * (b - 1),
      a * (b + 1),
      (a - 1) * b,
      (a + 1) * b,
      resultVal - 2,
      resultVal + 2,
      resultVal - 4,
      resultVal + 4
    };

    return rawCandidates
      .Where(v => v >= 0 && v != resultVal && v % 2 == resultVal % 2)
      .Distinct()
      .ToList();
  }

  private int GetUniqueWrongValue(int resultVal)
  {
    List<int> existingValues = GetActiveFruitValues();

    List<int> candidates = GetCandidates(resultVal, valueA.Value, valueB.Value);

    List<int> availableCandidates = candidates
      .Where(v => !existingValues.Contains(v))
      .ToList();

    if (availableCandidates.Count > 0)
    {
      return availableCandidates[Random.Range(0, availableCandidates.Count)];
    }

    int offset = 2;
    int maxSearch = 100;
    while (maxSearch > 0)
    {
      int posVal = resultVal + offset;
      if (posVal >= 0 && posVal % 2 == resultVal % 2 && !existingValues.Contains(posVal))
      {
        return posVal;
      }

      int negVal = resultVal - offset;
      if (negVal >= 0 && negVal % 2 == resultVal % 2 && !existingValues.Contains(negVal))
      {
        return negVal;
      }

      offset += 2;
      maxSearch--;
    }

    return resultVal + 2;
  }

  private int? CalculateNewValue(int value, int a, int b)
  {
    if (a == 1 && b == 1) return null;

    if (a == 0 || a == 1 || b == 0 || b == 1)
    {
      return (a == 0 || b == 0) ? 0 : 1;
    }

    List<int> options = GetCandidates(value, a, b);

    if (options.Count > 0)
    {
      return options[Random.Range(0, options.Count)];
    }

    return value + 2;
  }

  private void SpawnNormalFruit(int? resultValue)
  {
    int randomVal;

    if (resultValue.HasValue && valueA.HasValue && valueB.HasValue)
    {
      int? newValue = CalculateNewValue(resultValue.Value, valueA.Value, valueB.Value);

      if (!newValue.HasValue)
      {
        ResetGame();
        return;
      }

      randomVal = newValue.Value;
    }
    else
    {
      randomVal = Random.Range(1, 10);
    }

    Vector2 pos = GetRandomGridPosition();
    currentNormalFruit = Instantiate(foodPrefab, pos, Quaternion.identity);
    currentNormalFruit.GetComponent<Fruit>()?.Setup(randomVal, false);
  }

  private void SpawnResultFruit(int resultValue)
  {
    Vector2 pos = GetRandomGridPosition();
    currentResultFruit = Instantiate(foodPrefab, pos, Quaternion.identity);
    currentResultFruit.GetComponent<Fruit>()?.Setup(resultValue, true);
  }

  public void ResetGame()
  {
    valueA = null;
    valueB = null;
    DestroyCurrentFruits();
    ClearExtraFruits();
    SpawnNormalFruit(null);
    calcUI.UpdateDisplay(null, null);
  }

  private void DestroyCurrentFruits()
  {
    if (currentNormalFruit != null) Destroy(currentNormalFruit);
    if (currentResultFruit != null) Destroy(currentResultFruit);
    currentNormalFruit = null;
    currentResultFruit = null;
  }

  private void ClearExtraFruits()
  {
    foreach (GameObject obj in extraFruits)
    {
      if (obj != null) Destroy(obj);
    }
    extraFruits.Clear();
  }

  private int GetLevel()
  {
    int tailCount = snake != null ? snake.TailCount : 0;
    return tailCount / 15 + 1;
  }

  private int GetTargetFruitCount()
  {
    int level = GetLevel();
    if (level <= 1) return 2;
    return Mathf.Min(1 + level, 6);
  }

  private void UpdateExtraFruits()
  {
    extraFruits.RemoveAll(f => f == null);

    if (!valueA.HasValue || !valueB.HasValue)
    {
      ClearExtraFruits();
      return;
    }

    if (valueA.Value == 1 || valueB.Value == 1)
    {
      ClearExtraFruits();
      EnsureSpecialOneFruit();
      return;
    }

    if (valueA.Value == 1 && valueB.Value == 1)
    {
      ClearExtraFruits();
      if (currentNormalFruit != null)
      {
        Destroy(currentNormalFruit);
        currentNormalFruit = null;
      }
      return;
    }

    int target = GetTargetFruitCount();
    int current = (currentNormalFruit != null ? 1 : 0) + (currentResultFruit != null ? 1 : 0) + extraFruits.Count;

    while (current < target)
    {
      int resultVal = CalculateResultValue(valueA.Value, valueB.Value);
      int val = GetUniqueWrongValue(resultVal);

      Vector2 pos = GetRandomGridPosition();
      GameObject obj = Instantiate(foodPrefab, pos, Quaternion.identity);
      obj.GetComponent<Fruit>()?.Setup(val, false);
      extraFruits.Add(obj);
      current++;
    }

    while (current > target && extraFruits.Count > 0)
    {
      GameObject last = extraFruits[extraFruits.Count - 1];
      extraFruits.RemoveAt(extraFruits.Count - 1);
      if (last != null) Destroy(last);
      current--;
    }
  }

  private void EnsureSpecialOneFruit()
  {
    if (currentNormalFruit == null)
    {
      Vector2 pos = GetRandomGridPosition();
      currentNormalFruit = Instantiate(foodPrefab, pos, Quaternion.identity);
      currentNormalFruit.GetComponent<Fruit>()?.Setup(1, false);
    }
    else
    {
      currentNormalFruit.GetComponent<Fruit>()?.Setup(1, false);
    }
  }

  private List<int> GetActiveFruitValues()
  {
    List<int> values = new List<int>();

    if (currentNormalFruit != null)
    {
      Fruit f = currentNormalFruit.GetComponent<Fruit>();
      if (f != null) values.Add(f.value);
    }

    if (currentResultFruit != null)
    {
      Fruit f = currentResultFruit.GetComponent<Fruit>();
      if (f != null) values.Add(f.value);
    }

    foreach (GameObject obj in extraFruits)
    {
      if (obj != null)
      {
        Fruit f = obj.GetComponent<Fruit>();
        if (f != null) values.Add(f.value);
      }
    }

    return values;
  }

  private bool IsPositionOccupied(Vector2 pos)
  {
    if (snake != null && snake.IsPositionOccupiedBySnake(pos)) return true;
    if (currentNormalFruit != null && (Vector2)currentNormalFruit.transform.position == pos) return true;
    if (currentResultFruit != null && (Vector2)currentResultFruit.transform.position == pos) return true;

    foreach (GameObject extra in extraFruits)
    {
      if (extra != null && (Vector2)extra.transform.position == pos) return true;
    }

    return false;
  }

  private Vector2 GetRandomGridPosition()
  {
    int attempts = 0;
    Vector2 pos;

    do
    {
      int x = (int)Random.Range(borders.borderLeft.position.x + 1, borders.borderRight.position.x);
      int y = (int)Random.Range(borders.borderBottom.position.y + 1, borders.borderTop.position.y);
      pos = new Vector2(x, y);
      attempts++;
    } while (IsPositionOccupied(pos) && attempts < 1000);

    return pos;
  }
}