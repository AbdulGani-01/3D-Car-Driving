using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public GameObject Setting_panel;
    public GameObject control_panel;
    public GameObject start_panel;
    public GameObject gameover_panel;
    public GameObject finish_panel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0f;
        start_panel.SetActive(true);
        gameover_panel.SetActive(false);
        finish_panel.SetActive(false);
        Setting_panel.SetActive(false);
        control_panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void play()
    {
        Time.timeScale = 1f;
        start_panel.SetActive(false);
    }

    public void Next_level()
    {
        Time.timeScale = 1f;
        finish_panel.SetActive(false);
        SceneManager.LoadScene("Scene 2");
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("Exited");
    }

    public void Control()
    {
        Time.timeScale = 0f;
        control_panel.SetActive(true);
    }

    public void Setting()
    {
        Setting_panel.SetActive(true);
        //start_panel.SetActive(false);
    }

    public void back()
    {
        control_panel.SetActive(false);
        Setting_panel.SetActive(false);
    }

    public void restart()
    {
        Time.timeScale = 1f;
        finish_panel.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void menu()
    {
        finish_panel.SetActive(false);
        SceneManager.LoadScene("Scene 1");
    }
}
