
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ThemeManager : MonoBehaviour
{
    [Header("Theme Targets")]
    public Camera mainCamera;   // Optional: for preview
    public Image background;    // Optional: panel background

    [Header("Scene Indexes")]
    public int greenSceneIndex = 1;
    public int redSceneIndex = 2;
    public int blueSceneIndex = 3;

    // ------------------ COLOR BUTTONS ------------------

    public void PickGreen()
    {
        ApplyColor(Color.green);
        LoadSceneByIndex(greenSceneIndex);
    }

    public void PickRed()
    {
        ApplyColor(Color.red);
        LoadSceneByIndex(redSceneIndex);
    }

    public void PickBlue()
    {
        ApplyColor(Color.blue);
        LoadSceneByIndex(blueSceneIndex);
    }

    private void ApplyColor(Color color)
    {
        if (mainCamera != null)
            mainCamera.backgroundColor = color;

        if (background != null)
            background.color = color;

        Debug.Log("Theme picked: " + color);
    }

    private void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    // ------------------ OPTIONAL BACK BUTTON ------------------
    public void BackToMainMenu(int mainMenuIndex = 0)
    {
        SceneManager.LoadScene(mainMenuIndex);
    }
}
