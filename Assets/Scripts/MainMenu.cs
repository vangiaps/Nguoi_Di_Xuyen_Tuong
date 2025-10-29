using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject guidePanel;

    public GameObject Menu;
    public GameObject Play;
    public GameObject Tt;
    public GameObject Quit;

    public void StartGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void ShowGuide()
    {
        if (guidePanel != null)
            guidePanel.SetActive(true);

        Menu.SetActive(false);
        Play.SetActive(false);
        Tt.SetActive(false);
        Quit.SetActive(false);
    }

    public void CloseGuide()
    {
        if (guidePanel != null)
            guidePanel.SetActive(false);

        Menu.SetActive(true);
        Play.SetActive(true);
        Tt.SetActive(true);
        Quit.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
