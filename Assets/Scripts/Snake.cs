using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Snake : MonoBehaviour
{
  Vector2 direction = Vector2.up;
  List<Transform> tail = new List<Transform>();
  public GameObject tailPrefab;
  public SpawnFood spawnFood;
  public AdjustBorders borders;
  private bool isGrowing = false;

  private Vector2 touchStartPosition;
  private Vector2 touchEndPosition;
  private float minSwipeDistance = 20f;

  private float baseInterval = 0.2f;
  private float currentInterval = 0.2f;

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
    InvokeRepeating("Move", currentInterval, currentInterval);
  }

  void Update()
  {
    if (Keyboard.current != null)
    {
      if (Keyboard.current.rightArrowKey.wasPressedThisFrame && direction != Vector2.left)
        SetDirection(Vector2.right);
      else if (Keyboard.current.downArrowKey.wasPressedThisFrame && direction != Vector2.up)
        SetDirection(Vector2.down);
      else if (Keyboard.current.leftArrowKey.wasPressedThisFrame && direction != Vector2.right)
        SetDirection(Vector2.left);
      else if (Keyboard.current.upArrowKey.wasPressedThisFrame && direction != Vector2.down)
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
  }

  void SetDirection(Vector2 newDirection)
  {
    float angle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg - 90f;
    transform.rotation = Quaternion.Euler(0, 0, angle);
    direction = newDirection;
  }

  void DetectSwipe()
  {
    Vector2 swipeDelta = touchEndPosition - touchStartPosition;

    if (swipeDelta.magnitude < minSwipeDistance)
      return;

    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
    {
      if (swipeDelta.x > 0 && direction != Vector2.left)
        SetDirection(Vector2.right);
      else if (swipeDelta.x < 0 && direction != Vector2.right)
        SetDirection(Vector2.left);
    }
    else
    {
      if (swipeDelta.y > 0 && direction != Vector2.down)
        SetDirection(Vector2.up);
      else if (swipeDelta.y < 0 && direction != Vector2.down)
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

  private void AdjustSpeed()
  {
    int level = tail.Count / 10 + 1;
    float targetInterval = baseInterval;

    if (level >= 20)
      targetInterval = 0.05f;
    else if (level >= 10)
      targetInterval = 0.08f;

    if (!Mathf.Approximately(targetInterval, currentInterval))
    {
      currentInterval = targetInterval;
      CancelInvoke("Move");
      InvokeRepeating("Move", currentInterval, currentInterval);
    }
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

    currentInterval = baseInterval;
    CancelInvoke("Move");
    InvokeRepeating("Move", currentInterval, currentInterval);

    if (spawnFood != null)
    {
      spawnFood.ResetGame();
    }
  }
}