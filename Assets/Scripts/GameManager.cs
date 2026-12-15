using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject Menu_panel;
    public GameObject Setting_panel;
    public GameObject control_panel;
    public GameObject Pause_panel;
    public GameObject Pause_B;
    public Transform player;
    public GameObject Control_buttons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0f;
        Menu_panel.SetActive(true);
        Pause_panel.SetActive(false);
        Pause_B.SetActive(false);
        Control_buttons.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void play()
    {
        Time.timeScale = 1f;
        Menu_panel.SetActive(false);
        Pause_B.SetActive(true);
        Control_buttons.SetActive(true);
    }

    public void setting()
    {
        Pause_B.SetActive(false);
        Setting_panel.SetActive(true);
    }

    public void Setting_Back()
    {
        Setting_panel.SetActive(false);
    }

    public void back()
    {
        control_panel.SetActive(false);
        Pause_B.SetActive(true);
    }

    public void Controls()
    {
        control_panel.SetActive(true);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        Pause_B.SetActive(false);
        Pause_panel.SetActive(true);
        Control_buttons.SetActive(false);
    }

    public void Resume()
    {
        Control_buttons.SetActive(true);
        Time.timeScale = 1f;
        Pause_panel.SetActive(false);
        Pause_B.SetActive(true);
    }

    public void Restart()
    {
        Control_buttons.SetActive(true);
        Time.timeScale = 1f;
        Pause_panel.SetActive(false);
        Pause_B.SetActive(true);
        player.transform.position = new Vector3(40f, 0.5f, -60f);
        player.transform.rotation = Quaternion.Euler(0, -90, 0);
    }

    public void Main_Menu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit_game()
    {
        Application.Quit();
    }
}
