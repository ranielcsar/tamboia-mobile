using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AndroidBackButton : MonoBehaviour
{
  void Update()
  {
    if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
    {
      SceneManager.LoadScene("main-menu-scene");
    }
  }
}