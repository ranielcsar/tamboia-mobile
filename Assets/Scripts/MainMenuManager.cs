using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
  public void PlayGame()
  {
    SceneManager.LoadScene("game-scene");
  }

  public void OpenAbout()
  {
    SceneManager.LoadScene("about-scene");
  }

  public void BackToMenu()
  {
    SceneManager.LoadScene("main-menu-scene");
  }

  public void QuitGame()
  {
    Application.Quit();
  }
}