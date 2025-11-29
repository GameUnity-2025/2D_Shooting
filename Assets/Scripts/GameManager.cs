using UnityEngine;
using Cinemachine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Thiết lập hồi sinh")]
    public Transform spawnPoint;
    public GameObject playerPrefab;

    [Header("Số mạng người chơi")]
    public int maxLives = 2;
    [HideInInspector] public int playerLives;

    [Header("UI")]
    public GameObject gameOverUI;
    public TextMeshProUGUI livesText;
    public GameObject winText;
    public HealthBar healthBar;

    [Header("Score System")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    [HideInInspector] public int currentScore = 0;
    [HideInInspector] public int highScore = 0;

    [Header("Âm thanh")]
    public AudioClip gameOverSound;
    public AudioClip winSound;

    [Header("Camera")]
    public CinemachineVirtualCamera vcam;

    [Header("Level System")]
    public string menuScene = "MainMenu";
    [HideInInspector] public int enemiesRemaining;

    private AudioSource audioSource;
    [HideInInspector] public GameObject currentPlayer;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (playerLives <= 0)
            playerLives = maxLives;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);
        if (winText != null)
            winText.SetActive(false);

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        currentScore = 0;
        UpdateScoreUI();

        Invoke("InitCurrentScene", 0.1f);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitCurrentScene();
    }

    void InitCurrentScene()
    {
        StartCoroutine(SetupSceneRoutine());
    }

    IEnumerator SetupSceneRoutine()
    {
        yield return null;

        GameObject spawnObj = GameObject.FindGameObjectWithTag("SpawnPoint");
        if (spawnObj != null)
            spawnPoint = spawnObj.transform;

        if (livesText == null)
        {
            var textObj = GameObject.Find("LivesText");
            if (textObj != null)
                livesText = textObj.GetComponent<TextMeshProUGUI>();
        }

        if (scoreText == null)
        {
            var sObj = GameObject.Find("ScoreText");
            if (sObj != null)
                scoreText = sObj.GetComponent<TextMeshProUGUI>();
        }

        if (highScoreText == null)
        {
            var hObj = GameObject.Find("HighScoreText");
            if (hObj != null)
                highScoreText = hObj.GetComponent<TextMeshProUGUI>();
        }

        if (gameOverUI == null)
        {
            GameObject panel = GameObject.Find("GameOverUI");
            if (panel != null)
                gameOverUI = panel;
        }

        CountEnemies();
        UpdateLivesUI();
        UpdateScoreUI();

        if (currentPlayer == null)
            SpawnNewPlayer();

        yield return new WaitForSeconds(0.05f);

        if (vcam == null)
            vcam = FindObjectOfType<CinemachineVirtualCamera>();
        if (vcam != null && currentPlayer != null)
            vcam.Follow = currentPlayer.transform;

        Time.timeScale = 1f;
    }

    void CountEnemies()
    {
        enemiesRemaining = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log("Enemies in level: " + enemiesRemaining);
    }

    public void EnemyDied()
    {
        enemiesRemaining--;
        Debug.Log("Enemy died! Remaining: " + enemiesRemaining);

        if (enemiesRemaining <= 0)
            StartCoroutine(WinLevel());
    }

    public void AddScore(int amount)
    {
        currentScore += amount;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore;
        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    IEnumerator WinLevel()
    {
        if (audioSource != null && winSound != null)
            audioSource.PlayOneShot(winSound);

        if (winText != null)
        {
            winText.SetActive(true);
            yield return new WaitForSeconds(2f);
            winText.SetActive(false);
        }

        LoadNextLevel();
    }

    void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            vcam = null;
            SceneManager.LoadScene(nextIndex);
        }
        else
            LoadMainMenu();
    }

    public void SpawnNewPlayer()
    {
        if (currentPlayer != null && currentPlayer.Equals(null))
            currentPlayer = null;

        GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null)
            currentPlayer = existingPlayer;
        else if (playerPrefab != null && spawnPoint != null)
            currentPlayer = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);

        if (currentPlayer == null)
            return;

        var playerHealth = currentPlayer.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.currentHealth = playerHealth.maxHealth;
            if (healthBar != null)
            {
                healthBar.SetMaxHealth(playerHealth.maxHealth);
                healthBar.SetHealth(playerHealth.maxHealth);
            }
        }

        if (vcam == null)
            vcam = FindObjectOfType<CinemachineVirtualCamera>();
        if (vcam != null)
            vcam.Follow = currentPlayer.transform;

        // --- Re-assign Player cho MobileControlsUI ---
        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.SetPlayer(currentPlayer);

        UpdateLivesUI();
        UpdateScoreUI();
    }

    public void PlayerDied()
    {
        playerLives--;
        UpdateLivesUI();

        if (playerLives > 0)
            StartCoroutine(RespawnDelay());
        else
            GameOver();
    }

    IEnumerator RespawnDelay()
    {
        yield return new WaitForSeconds(1f);
        if (currentPlayer != null)
            Destroy(currentPlayer);
        SpawnNewPlayer();
    }

    public void GameOver()
    {
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        // Khôi phục các giá trị
        Time.timeScale = 1f;
        playerLives = maxLives;
        currentScore = 0;

        UpdateLivesUI();
        UpdateScoreUI();

        // Tắt UI Game Over
        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        // Xoá player cũ nếu còn
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }

        // Reset Enemy trên map
        CountEnemies();

        // Respawn lại player
        SpawnNewPlayer();

        // Đảm bảo MobileControlsUI vẫn hoạt động
        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(true);
    }


    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        playerLives = maxLives;
        SceneManager.LoadScene(menuScene);

        // Không được destroy Mobile Controls
        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(true);
    }


    public void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + playerLives;
    }
}
