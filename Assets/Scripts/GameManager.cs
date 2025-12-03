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

    [HideInInspector] public GameObject currentPlayer;

    // **Giữ máu giữa các level**
    [HideInInspector] public float playerCurrentHealth = 0f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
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
    }

    public void EnemyDied()
    {
        enemiesRemaining--;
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
        UpdateText(scoreText, "Score: ", currentScore);
        UpdateText(highScoreText, "High Score: ", highScore);
    }

    void UpdateText(TextMeshProUGUI textComp, string prefix, int value)
    {
        if (textComp == null) return;
        textComp.text = prefix + value.ToString("N0");
        textComp.enableWordWrapping = false;
        textComp.enableAutoSizing = true;
        textComp.fontSizeMin = 14;
        textComp.fontSizeMax = 36;
        textComp.overflowMode = TMPro.TextOverflowModes.Overflow;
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
        {
            LoadMainMenu(); // hết level thì restart từ đầu
        }
    }

    public void SpawnNewPlayer(bool fullHealth = false)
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
            if (fullHealth || playerCurrentHealth <= 0)
            {
                // Hồi full khi mất mạng
                playerHealth.currentHealth = playerHealth.maxHealth;
                playerCurrentHealth = playerHealth.maxHealth; // update luôn
            }
            else
            {
                // Qua màn → giữ nguyên máu
                playerHealth.currentHealth = playerCurrentHealth;
            }

            if (healthBar != null)
            {
                healthBar.gameObject.SetActive(true);
                healthBar.SetMaxHealth(playerHealth.maxHealth);
                healthBar.SetHealth(playerHealth.currentHealth);
            }
        }

        // UI và camera
        if (livesText != null) livesText.gameObject.SetActive(true);
        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (highScoreText != null) highScoreText.gameObject.SetActive(true);

        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(true);

        if (vcam == null)
            vcam = FindObjectOfType<CinemachineVirtualCamera>();
        if (vcam != null)
            vcam.Follow = currentPlayer.transform;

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

        // Hồi sinh → máu full
        SpawnNewPlayer(fullHealth: true);
    }


    public void GameOver()
    {
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
        if (highScoreText != null)
            highScoreText.gameObject.SetActive(false);
        if (livesText != null)
            livesText.gameObject.SetActive(false);

        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(false);

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        currentScore = 0;
        playerLives = maxLives;
        playerCurrentHealth = 0f; // reset máu full khi restart

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }

        if (healthBar != null) healthBar.gameObject.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (highScoreText != null) highScoreText.gameObject.SetActive(false);
        if (livesText != null) livesText.gameObject.SetActive(false);

        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(false);

        // Load lại Level 1
        SceneManager.LoadScene(1);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        playerLives = maxLives;
        playerCurrentHealth = 0f;

        if (healthBar != null)
            healthBar.gameObject.SetActive(false);
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
        if (highScoreText != null)
            highScoreText.gameObject.SetActive(false);
        if (livesText != null)
            livesText.gameObject.SetActive(false);

        if (MobileControlsUI.Instance != null)
            MobileControlsUI.Instance.gameObject.SetActive(false);

        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }

        SceneManager.LoadScene(menuScene);
    }

    public void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + playerLives;
    }
}
