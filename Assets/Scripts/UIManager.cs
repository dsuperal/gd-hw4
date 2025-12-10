using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public int startSceneIndex = 1;
    public int themeSceneIndex = 2;

    public GameObject themePanel;
    public GameObject rulesPanel;

    void Start()
    {
        if (themePanel != null)
            themePanel.SetActive(false);

        if (rulesPanel != null)
            rulesPanel.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(startSceneIndex);
    }

    public void LoadThemeScene()
    {
        SceneManager.LoadScene(themeSceneIndex);
    }

    public void OpenThemePanel()
    {
        themePanel.SetActive(true);
    }

    public void OpenRulesPanel()
    {
        rulesPanel.SetActive(true);
    }

    public void ClosePanels()
    {
        themePanel.SetActive(false);
        rulesPanel.SetActive(false);
    }
}
