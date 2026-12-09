using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStats playerStats;

    [Header("UI")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverScreen;

    [Header("Rewarded ad")]
    [SerializeField] private Button watchAdButton;
    [SerializeField] private int bonusLives = 1;

    private int currentLives;
    private bool isGameOver;
    private LocalizedNumberText livesLocalized;

    private void Awake()
    {
        if (livesText != null)
            livesLocalized = livesText.GetComponent<LocalizedNumberText>();
    }

    private void Start()
    {
        if (playerStats == null)
        {
            Debug.LogError("GameOverManager: PlayerStats is not assigned", this);
            return;
        }

        currentLives = playerStats.startingLives;
        UpdateLivesUI();

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }
    }

    public void ReduceLives()
    {
        if (isGameOver) return;

        currentLives--;

        UpdateLivesUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
        else if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDeathSound();   
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText == null) return;

        if (livesLocalized != null)
            livesLocalized.SetValue(currentLives);      
        else
            livesText.text = "Lives: " + currentLives;  
    }

    private void GameOver()
    {
        isGameOver = true;

        if (watchAdButton != null)
        watchAdButton.gameObject.SetActive(AdsManager.Instance != null && AdsManager.Instance.IsRewardedReady);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayLoseSound();

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        Time.timeScale = 0f;
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetPaused(true);
    }

    public void RestartLevel()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }

        ResetLives();

        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.ResetScore();
        }

        Time.timeScale = 1f;

        if (SoundManager.Instance != null)
            SoundManager.Instance.SetPaused(false); 

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void WatchAdToContinue()
    {
    if (AdsManager.Instance == null || !AdsManager.Instance.IsRewardedReady) return;

    AdsManager.Instance.ShowRewarded(() =>
     {
        currentLives = bonusLives;
        isGameOver = false;
        UpdateLivesUI();

        if (gameOverScreen != null) gameOverScreen.SetActive(false);

        Time.timeScale = 1f;
        if (SoundManager.Instance != null) SoundManager.Instance.SetPaused(false);
      });
    }

    public void ResetLives()
    {
        currentLives = playerStats.startingLives;
        isGameOver = false;
        UpdateLivesUI();
    }
}