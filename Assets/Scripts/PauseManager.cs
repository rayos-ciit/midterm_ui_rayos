using UnityEngine;


public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject soundPanel;
    private bool isPaused = false;

    void Update()
    {
        // Toggle pause with ESC key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freeze game time
        pausePanel.SetActive(true);

        // Optional: Play pause sound
        // AudioManager.Instance.PlaySFX(pauseSound);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume normal time
        pausePanel.SetActive(false);
        soundPanel.SetActive(false);
    }

    public void OpenSoundSettings()
    {
        soundPanel.SetActive(true);
        pausePanel.SetActive(false);

        // Debug: Check what AudioSources exist
        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        Debug.Log($"Found {allAudioSources.Length} AudioSources in scene:");
        foreach (AudioSource source in allAudioSources)
        {
            Debug.Log($"- {source.gameObject.name} - Playing: {source.isPlaying} - Clip: {source.clip?.name}");
        }
    }

    public void CloseSoundSettings()
    {
        soundPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Important: Reset time scale
        SceneLoader sceneLoader = FindObjectOfType<SceneLoader>();
        if (sceneLoader != null)
        {
            sceneLoader.LoadMainMenu();
        }
    }
}