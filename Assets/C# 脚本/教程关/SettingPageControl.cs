using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingPageControl : MonoBehaviour
{
    [SerializeField] private GameObject settingPage;
    [SerializeField] private Button gearButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;

    private bool isMenuOpen = false;
    // Start is called before the first frame update
    void Start()
    {
        // 初始隐藏菜单
        settingPage.SetActive(false);

        // 齿轮按钮点击事件
        gearButton.onClick.AddListener(ToggleSettingMenu);
        // 菜单按钮事件
        homeButton.onClick.AddListener(GoToHome);
        restartButton.onClick.AddListener(RestartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    void ToggleSettingMenu()
    {
        isMenuOpen = !isMenuOpen;
        settingPage.SetActive(true);
    }
    void GoToHome()
    {
        SceneManager.LoadScene("StartScene");
    }
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
