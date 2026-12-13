using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "PrismArena";
    [SerializeField] private GameObject commandsPanel;

    [Header("Musique")]
    [SerializeField] private AudioSource music;
    [SerializeField] private Image musicButtonImage;
    [SerializeField] private Sprite musicOnSprite;
    [SerializeField] private Sprite musicOffSprite;

    private const string MusicKey = "MusicOn";

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        commandsPanel.SetActive(false);
        ApplyMusic(PlayerPrefs.GetInt(MusicKey, 1) == 1);
    }

    public void Play() => SceneManager.LoadScene(gameScene);

    public void ShowCommands() => commandsPanel.SetActive(true);

    public void HideCommands() => commandsPanel.SetActive(false);

    public void ToggleMusic()
    {
        bool on = PlayerPrefs.GetInt(MusicKey, 1) != 1;
        PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusic(on);
    }

    private void ApplyMusic(bool on)
    {
        if (music != null) music.mute = !on;
        if (musicButtonImage != null)
            musicButtonImage.sprite = on ? musicOnSprite : musicOffSprite;
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}