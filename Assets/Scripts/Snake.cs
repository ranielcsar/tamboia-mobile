using UnityEngine;
using UnityEngine.InputSystem; // Importante para a nova API
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Snake : MonoBehaviour
{
  Vector2 direction = Vector2.up;
  List<Transform> tail = new List<Transform>();
  bool hasEatedFood = false;
  public GameObject tailPrefab;

  private Vector2 touchStartPosition;
  private Vector2 touchEndPosition;
  private float minSwipeDistance = 20f;

  void Start()
  {
    InvokeRepeating("Move", 0.3f, 0.3f);
  }

  void Update()
  {
    // 1. Teclado (para testes no Editor)
    if (Keyboard.current != null)
    {
      if (Keyboard.current.rightArrowKey.wasPressedThisFrame && direction != Vector2.left)
        direction = Vector2.right;
      else if (Keyboard.current.downArrowKey.wasPressedThisFrame && direction != Vector2.up)
        direction = Vector2.down;
      else if (Keyboard.current.leftArrowKey.wasPressedThisFrame && direction != Vector2.right)
        direction = Vector2.left;
      else if (Keyboard.current.upArrowKey.wasPressedThisFrame && direction != Vector2.down)
        direction = Vector2.up;
    }

    // 2. Toque no Celular (Touchscreen)
    if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
    {
      var touch = Touchscreen.current.primaryTouch;

      if (touch.press.wasPressedThisFrame)
        touchStartPosition = touch.position.ReadValue();

      if (touch.press.wasReleasedThisFrame)
      {
        touchEndPosition = touch.position.ReadValue();
        DetectSwipe();
      }
    }
    // 3. Mouse (para simular no Editor ou Simulator)
    else if (Mouse.current != null)
    {
      if (Mouse.current.leftButton.wasPressedThisFrame)
        touchStartPosition = Mouse.current.position.ReadValue();

      if (Mouse.current.leftButton.wasReleasedThisFrame)
      {
        touchEndPosition = Mouse.current.position.ReadValue();
        DetectSwipe();
      }
    }
  }

  void DetectSwipe()
  {
    Vector2 swipeDelta = touchEndPosition - touchStartPosition;

    if (swipeDelta.magnitude < minSwipeDistance)
      return;

    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
    {
      if (swipeDelta.x > 0 && direction != Vector2.left)
        direction = Vector2.right;
      else if (swipeDelta.x < 0 && direction != Vector2.right)
        direction = Vector2.left;
    }
    else
    {
      if (swipeDelta.y > 0 && direction != Vector2.down)
        direction = Vector2.up;
      else if (swipeDelta.y < 0 && direction != Vector2.up)
        direction = Vector2.down;
    }
  }

  void OnTriggerEnter2D(Collider2D collider)
  {
    if (collider.name.StartsWith("fruit-prefab"))
    {
      hasEatedFood = true;
      Destroy(collider.gameObject);
    }
    else
    {
      // ToDo 'You lose' screen
    }
  }

  void Move()
  {
    Vector2 position = transform.position;
    transform.Translate(direction);

    if (hasEatedFood)
    {
      GameObject obj = (GameObject)Instantiate(tailPrefab, position, Quaternion.identity);
      tail.Insert(0, obj.transform);
      hasEatedFood = false;
    }
    else if (tail.Count > 0)
    {
      tail.Last().position = position;
      tail.Insert(0, tail.Last());
      tail.RemoveAt(tail.Count - 1);
    }
  }
}