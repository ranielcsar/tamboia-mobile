using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Snake : MonoBehaviour
{
  Vector2 direction = Vector2.up;
  Vector2 nextDirection = Vector2.up;
  bool directionChangedThisFrame = false;

  List<Transform> tail = new List<Transform>();
  public GameObject tailPrefab;
  public SpawnFood spawnFood;
  public AdjustBorders borders;
  public ScoreManager scoreManager;
  private bool isGrowing = false;

  private Vector2 touchStartPosition;
  private Vector2 touchEndPosition;
  private float minSwipeDistance = 20f;

  private float baseInterval = 0.3f;
  private float currentInterval = 0.1f;
  private float moveTimer = 0f;

  public int TailCount => tail.Count;

  void OnEnable()
  {
    EnhancedTouchSupport.Enable();
  }

  void OnDisable()
  {
    EnhancedTouchSupport.Disable();
  }

  void Start()
  {
    currentInterval = baseInterval;
    moveTimer = 0f;
  }

  void Update()
  {
    if (Keyboard.current != null)
    {
      if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        SetDirection(Vector2.right);
      else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        SetDirection(Vector2.down);
      else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        SetDirection(Vector2.left);
      else if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        SetDirection(Vector2.up);
    }

    if (UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count > 0)
    {
      var touch = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches[0];

      if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
      {
        touchStartPosition = touch.screenPosition;
      }
      else if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended)
      {
        touchEndPosition = touch.screenPosition;
        DetectSwipe();
      }
    }

    moveTimer += Time.deltaTime;
    if (moveTimer >= currentInterval)
    {
      moveTimer = 0f;
      Move();
    }
  }

  public void SetDirection(Vector2 newDirection)
  {
    if (directionChangedThisFrame) return;

    if (newDirection == -direction) return;

    nextDirection = newDirection;
    directionChangedThisFrame = true;
  }

  void DetectSwipe()
  {
    Vector2 swipeDelta = touchEndPosition - touchStartPosition;

    if (swipeDelta.magnitude < minSwipeDistance)
      return;

    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
    {
      if (swipeDelta.x > 0)
        SetDirection(Vector2.right);
      else if (swipeDelta.x < 0)
        SetDirection(Vector2.left);
    }
    else
    {
      if (swipeDelta.y > 0)
        SetDirection(Vector2.up);
      else if (swipeDelta.y < 0)
        SetDirection(Vector2.down);
    }
  }

  void OnTriggerEnter2D(Collider2D collider)
  {
    Fruit fruit = collider.GetComponent<Fruit>();

    if (fruit != null)
    {
      if (spawnFood != null)
      {
        spawnFood.OnFruitEaten(fruit);
      }
    }
    else
    {
      GameOver();
    }
  }

  public void Grow()
  {
    isGrowing = true;
  }

  void Move()
  {
    direction = nextDirection;
    directionChangedThisFrame = false;

    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
    transform.rotation = Quaternion.Euler(0, 0, angle);

    Vector2 position = transform.position;
    Vector2 newPosition = position + direction;

    if (borders != null)
    {
      int leftBound = (int)borders.borderLeft.position.x;
      int rightBound = (int)borders.borderRight.position.x;
      int bottomBound = (int)borders.borderBottom.position.y;
      int topBound = (int)borders.borderTop.position.y;

      int newX = (int)newPosition.x;
      int newY = (int)newPosition.y;

      if (newX < leftBound)
        newX = rightBound;
      else if (newX > rightBound)
        newX = leftBound;

      if (newY < bottomBound)
        newY = topBound;
      else if (newY > topBound)
        newY = bottomBound;

      newPosition = new Vector2(newX, newY);
    }

    if (IsPositionOccupiedByTail(newPosition))
    {
      GameOver();
      return;
    }

    transform.position = newPosition;

    if (isGrowing)
    {
      GameObject obj = Instantiate(tailPrefab, position, Quaternion.identity);
      tail.Insert(0, obj.transform);
      isGrowing = false;
    }
    else if (tail.Count > 0)
    {
      tail.Last().position = position;
      tail.Insert(0, tail.Last());
      tail.RemoveAt(tail.Count - 1);
    }

    AdjustSpeed();
  }

  private bool IsPositionOccupiedByTail(Vector2 targetPos)
  {
    foreach (Transform segment in tail)
    {
      if (segment != null && (Vector2)segment.position == targetPos)
        return true;
    }
    return false;
  }

  public bool IsPositionOccupiedBySnake(Vector2 pos)
  {
    if ((Vector2)transform.position == pos) return true;
    return IsPositionOccupiedByTail(pos);
  }

  private void AdjustSpeed()
  {
    int level = scoreManager != null ? scoreManager.GetLevel() : (tail.Count / 15 + 1);
    currentInterval = Mathf.Max(0.05f, 0.1f - (level - 1) * 0.005f);
  }

  public void Shrink()
  {
    if (tail.Count > 0)
    {
      Destroy(tail[tail.Count - 1].gameObject);
      tail.RemoveAt(tail.Count - 1);
    }
    else
    {
      GameOver();
    }
  }

  private void GameOver()
  {
    foreach (Transform segment in tail)
    {
      if (segment != null) Destroy(segment.gameObject);
    }
    tail.Clear();

    transform.position = Vector2.zero;
    transform.rotation = Quaternion.identity;
    direction = Vector2.up;
    nextDirection = Vector2.up;
    directionChangedThisFrame = false;

    currentInterval = baseInterval;
    moveTimer = 0f;

    if (spawnFood != null)
    {
      spawnFood.ResetGame();
    }
  }
}