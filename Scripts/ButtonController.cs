using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    public void MenuButton()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }
    public void StartButton()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
    }
    public void ExitButton()
    {
        Application.Quit();
    }
}
