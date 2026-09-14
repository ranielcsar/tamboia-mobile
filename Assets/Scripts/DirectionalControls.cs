using UnityEngine;
using UnityEngine.EventSystems;

public class DirectionalControls : MonoBehaviour
{
  public Snake snake;

  public void OnPressUp()
  {
    if (snake != null) snake.SetDirection(Vector2.up);
  }

  public void OnPressDown()
  {
    if (snake != null) snake.SetDirection(Vector2.down);
  }

  public void OnPressLeft()
  {
    if (snake != null) snake.SetDirection(Vector2.left);
  }

  public void OnPressRight()
  {
    if (snake != null) snake.SetDirection(Vector2.right);
  }
}