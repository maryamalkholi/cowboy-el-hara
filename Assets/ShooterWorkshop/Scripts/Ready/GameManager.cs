using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// READY: start screen, win, lose and play again
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public EnemySpawner spawner;
    public PlayerMovement playerMovement;
    public PlayerShooting playerShooting;
    public AimUpDown aimUpDown;

    public GameObject startScreen;
    public GameObject gameScreen;
    public GameObject winScreen;
    public GameObject loseScreen;
    public Text enemiesLeftText;

    public bool IsPlaying { get; private set; }

    int enemiesLeft;

    void Awake()
    {
        Instance = this;
        enemiesLeft = spawner.howMany;
        UpdateText();
        SetPlaying(false);
        ShowScreen(startScreen);
    }

    // The PLAY button calls this
    public void StartGame()
    {
        SetPlaying(true);
        ShowScreen(gameScreen);
    }

    // The PLAY AGAIN button calls this
    public void PlayAgain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void EnemyKilled()
    {
        enemiesLeft--;
        UpdateText();
        if (enemiesLeft <= 0 && IsPlaying) EndGame(winScreen);
    }

    public void Lose()
    {
        if (IsPlaying) EndGame(loseScreen);
    }

    void EndGame(GameObject screen)
    {
        SetPlaying(false);
        ShowScreen(screen);
    }

    void SetPlaying(bool playing)
    {
        IsPlaying = playing;
        Time.timeScale = playing ? 1 : 0;
        playerMovement.enabled = playing;
        playerShooting.enabled = playing;
        aimUpDown.enabled = playing;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    void ShowScreen(GameObject screen)
    {
        startScreen.SetActive(screen == startScreen);
        gameScreen.SetActive(screen == gameScreen);
        winScreen.SetActive(screen == winScreen);
        loseScreen.SetActive(screen == loseScreen);
    }

    void UpdateText()
    {
        enemiesLeftText.text = enemiesLeft.ToString();
    }
}
