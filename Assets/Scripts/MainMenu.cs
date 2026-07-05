using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioClip menuMusic;
    
    private void Start()
    {
        // Замена трека на музыку главного меню + проверка, чтобы не перезапускать музыку
        if(AudioSettings.instance.musicAudio.clip != menuMusic)
        {
            AudioSettings.instance.musicAudio.clip = menuMusic;
            AudioSettings.instance.musicAudio.Play();
        }
    }
    
    public void StartGame()
    {
        SceneManager.LoadSceneAsync("LevelTest");
    }

    public void OpenSettingsMenu()
    {
        SceneManager.LoadScene("SettingsMenu");
    }

    public void ExitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
