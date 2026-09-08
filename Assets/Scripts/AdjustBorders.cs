using UnityEngine;

public class AdjustBorders : MonoBehaviour
{
  public Transform borderTop;
  public Transform borderBottom;
  public Transform borderLeft;
  public Transform borderRight;

  public Camera mainCamera;

  void Awake()
  {
    if (mainCamera == null) mainCamera = Camera.main;

    int screenHeight = (int)mainCamera.orthographicSize;
    int screenWidth = (int)(screenHeight * mainCamera.aspect);

    borderTop.position = new Vector2(0, screenHeight);
    borderBottom.position = new Vector2(0, -screenHeight);
    borderLeft.position = new Vector2(-screenWidth, 0);
    borderRight.position = new Vector2(screenWidth, 0);
  }
}