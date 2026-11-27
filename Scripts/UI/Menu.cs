using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [Header("All Menu's")]
    public GameObject pauseMenuUI;
    public GameObject Speedometer;
    public static bool GameIsStopped = false;

    [Header("Buttons to Hide on Pause")]
    public GameObject[] buttonsToHideOnPause ; // Assign Car1, Car2, Car3, FOR, BAC, LEF, RIG, BR here

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Speedometer.SetActive(true);
        ShowGameplayButtons();
        Time.timeScale = 1f;
        GameIsStopped = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Speedometer.SetActive(false);
        HideGameplayButtons();
        Time.timeScale = 0f;
        GameIsStopped = true;
    }

    private void HideGameplayButtons()
    {
        foreach (GameObject button in buttonsToHideOnPause)
        {
            if (button != null)
                button.SetActive(false);
        }
    }

    private void ShowGameplayButtons()
    {
        foreach (GameObject button in buttonsToHideOnPause)
        {
            if (button != null)
                button.SetActive(true);
        }
    }

    public void Day()
    {
        SceneManager.LoadScene("scene_day");
        Time.timeScale = 1f;
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("Garage");
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

    public void night()
    {
        SceneManager.LoadScene("scene_night");
        Time.timeScale = 1f;
    }

    public void Rainy()
    {
        SceneManager.LoadScene("scene_overcast");
        Time.timeScale = 1f;
    }

    public void Restartday()
    {
        SceneManager.LoadScene("scene_day");
        Time.timeScale = 1f;
    }

    public void Restartnight()
    {
        SceneManager.LoadScene("scene_night");
        Time.timeScale = 1f;
    }

    public void Resatartraining()
    {
        SceneManager.LoadScene("scene_overcast");
        Time.timeScale = 1f;
    }
}