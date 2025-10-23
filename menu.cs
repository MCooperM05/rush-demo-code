using UnityEngine;
using UnityEngine.SceneManagement;


public class menu : MonoBehaviour
{
    public GameObject loadingscreen;
    public string sceneGame;
    public string sceneMenu;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void playGame()
    {
        loadingscreen.SetActive(true);
        SceneManager.LoadScene(sceneGame);
    }
    public void quitToMenu()
    {
        loadingscreen.SetActive(true);
        SceneManager.LoadScene(sceneMenu);
    }
    public void quitToDesktop()
    {
        Debug.Log("This will quit the game, only works in actual build, not Unity editor.");
        Application.Quit();
    }
    public void itchProfile()
    {
        Application.OpenURL("https://cooper-murphy.itch.io/");
    }
}
