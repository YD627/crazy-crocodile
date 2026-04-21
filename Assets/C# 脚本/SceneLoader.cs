using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGameScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadTutorialScene()
    {
        SceneManager.LoadScene("½Ì³Ì¹Ø");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}