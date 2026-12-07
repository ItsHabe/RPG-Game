using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public BoardManager BoardManager;
    public PlayerController PlayerController;
    public TurnManager TurnManager { get; private set; }
    public ObjectMover ObjectMover { get; private set; }

    [Header("Audio")]
    public AudioSource MusicSource;
    public AudioClip BackgroundMusicClip;
    [Range(0f, 1f)] public float MusicVolume = 0.35f;

    public AudioSource SfxSource;
    public AudioClip TickClip;
    public AudioClip WalkClip;
    public AudioClip PickupClip;
    [Range(0f, 1f)] public float WalkPickupVolume = 0.5f;

    public UIDocument UIDoc;
    private Label m_FoodLabel;
    private Label m_StrengthLabel;
    private Label m_DefenseLabel;

    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;

    private VisualElement m_MainMenuPanel;
    private VisualElement m_SettingsPanel;
    private Button m_StartGameButton;
    private Button m_SettingsButton;
    private Slider m_VolumeSlider;
    private Button m_QuitGameButton;

    private VisualElement m_PauseMenuPanel;
    private Button m_ResumeButton;
    private Button m_PauseMainMenuButton;
    private Button m_PauseQuitButton;

    private int m_FoodAmount = 100;
    private int m_CurrentLevel = 1;
    private bool m_IsInMainMenu = true;
    private bool m_IsPaused = false;

    public bool IsGameplayBlocked => m_IsInMainMenu || m_IsPaused;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ObjectMover = gameObject.AddComponent<ObjectMover>();
    }

    void Start()
    {
        SetupAudio();

        TurnManager = new TurnManager();
        TurnManager.OnTick += OnTurnHappen;

        var root = UIDoc.rootVisualElement;
        m_FoodLabel = root.Q<Label>("FoodLabel");
        m_StrengthLabel = root.Q<Label>("StrengthLabel");
        m_DefenseLabel = root.Q<Label>("DefenseLabel");

        m_GameOverPanel = root.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel != null ? m_GameOverPanel.Q<Label>("GameOverMessage") : null;

        m_MainMenuPanel = root.Q<VisualElement>("MainMenuPanel");
        m_SettingsPanel = root.Q<VisualElement>("SettingsPanel");
        m_StartGameButton = root.Q<Button>("StartGameButton");
        m_SettingsButton = root.Q<Button>("SettingsButton");
        m_VolumeSlider = root.Q<Slider>("VolumeSlider");
        m_QuitGameButton = root.Q<Button>("QuitGameButton");

        m_PauseMenuPanel = root.Q<VisualElement>("PauseMenuPanel");
        m_ResumeButton = root.Q<Button>("ResumeButton");
        m_PauseMainMenuButton = root.Q<Button>("PauseMainMenuButton");
        m_PauseQuitButton = root.Q<Button>("PauseQuitButton");

        BindMenuEvents();
        OpenMainMenu();
    }

    private void SetupAudio()
    {
        if (MusicSource != null && BackgroundMusicClip != null)
        {
            MusicSource.clip = BackgroundMusicClip;
            MusicSource.loop = true;
            MusicSource.volume = MusicVolume;
            if (!MusicSource.isPlaying)
            {
                MusicSource.Play();
            }
        }
    }

    void Update()
    {
        if (MusicSource != null)
        {
            MusicSource.volume = MusicVolume;
        }

        if (m_IsInMainMenu)
        {
            return;
        }

        if (m_GameOverPanel != null && m_GameOverPanel.style.visibility == Visibility.Visible)
        {
            return;
        }

        if (UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (m_IsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void BindMenuEvents()
    {
        if (m_StartGameButton != null)
        {
            m_StartGameButton.clicked += StartNewGame;
        }

        if (m_SettingsButton != null)
        {
            m_SettingsButton.clicked += ToggleSettings;
        }

        if (m_VolumeSlider != null)
        {
            m_VolumeSlider.value = AudioListener.volume;
            m_VolumeSlider.RegisterValueChangedCallback(evt =>
            {
                AudioListener.volume = evt.newValue;
            });
        }

        if (m_QuitGameButton != null)
        {
            m_QuitGameButton.clicked += QuitGame;
        }

        if (m_ResumeButton != null)
        {
            m_ResumeButton.clicked += ResumeGame;
        }

        if (m_PauseMainMenuButton != null)
        {
            m_PauseMainMenuButton.clicked += OpenMainMenu;
        }

        if (m_PauseQuitButton != null)
        {
            m_PauseQuitButton.clicked += QuitGame;
        }
    }

    private void ToggleSettings()
    {
        if (m_SettingsPanel == null)
        {
            return;
        }

        bool isVisible = m_SettingsPanel.style.visibility == Visibility.Visible;
        m_SettingsPanel.style.visibility = isVisible ? Visibility.Hidden : Visibility.Visible;
    }

    public void OpenMainMenu()
    {
        m_IsInMainMenu = true;
        m_IsPaused = false;
        Time.timeScale = 0f;

        if (m_MainMenuPanel != null)
        {
            m_MainMenuPanel.style.visibility = Visibility.Visible;
        }

        if (m_SettingsPanel != null)
        {
            m_SettingsPanel.style.visibility = Visibility.Hidden;
        }

        if (m_PauseMenuPanel != null)
        {
            m_PauseMenuPanel.style.visibility = Visibility.Hidden;
        }

        if (m_GameOverPanel != null)
        {
            m_GameOverPanel.style.visibility = Visibility.Hidden;
        }
    }

    public void PauseGame()
    {
        if (m_IsInMainMenu)
        {
            return;
        }

        m_IsPaused = true;
        Time.timeScale = 0f;

        if (m_PauseMenuPanel != null)
        {
            m_PauseMenuPanel.style.visibility = Visibility.Visible;
        }
    }

    public void ResumeGame()
    {
        m_IsPaused = false;
        Time.timeScale = 1f;

        if (m_PauseMenuPanel != null)
        {
            m_PauseMenuPanel.style.visibility = Visibility.Hidden;
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void StartNewGame()
    {
        m_IsInMainMenu = false;
        m_IsPaused = false;
        Time.timeScale = 1f;

        if (m_MainMenuPanel != null)
        {
            m_MainMenuPanel.style.visibility = Visibility.Hidden;
        }

        if (m_PauseMenuPanel != null)
        {
            m_PauseMenuPanel.style.visibility = Visibility.Hidden;
        }

        if (m_GameOverPanel != null)
        {
            m_GameOverPanel.style.visibility = Visibility.Hidden;
        }

        ObjectMover.CancelAllMoves();

        m_CurrentLevel = 1;
        m_FoodAmount = 20;
        if (m_FoodLabel != null)
        {
            m_FoodLabel.text = "Food : " + m_FoodAmount;
        }

        BoardManager.Clean();
        BoardManager.Init();

        PlayerController.Init();
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
        UpdateStatsUI();
    }

    public void NewLevel()
    {
        ObjectMover.CancelAllMoves();
        BoardManager.Clean();
        BoardManager.Init();
        PlayerController.ResetStats();
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
        UpdateStatsUI();
        m_CurrentLevel++;
    }

    public void UpdateStatsUI()
    {
        if (PlayerController == null)
        {
            return;
        }

        if (m_StrengthLabel != null)
        {
            m_StrengthLabel.text = "STR : " + PlayerController.Strength;
        }

        if (m_DefenseLabel != null)
        {
            m_DefenseLabel.text = "DEF : " + PlayerController.Defense;
        }
    }

    void OnTurnHappen()
    {
        if (SfxSource != null && TickClip != null)
        {
            SfxSource.PlayOneShot(TickClip);
        }

        ChangeFood(-1);
    }

    public void PlayWalkSound()
    {
        if (SfxSource != null && WalkClip != null)
        {
            SfxSource.PlayOneShot(WalkClip, WalkPickupVolume);
        }
    }

    public void PlayPickupSound()
    {
        if (SfxSource != null && PickupClip != null)
        {
            SfxSource.PlayOneShot(PickupClip, WalkPickupVolume);
        }
    }

    public void DamagePlayer(int amount)
    {
        PlayerController.TakeDamage();
        ChangeFood(-amount);
    }

    public void ChangeFood(int amount)
    {
        m_FoodAmount += amount;
        if (m_FoodLabel != null)
        {
            m_FoodLabel.text = "Food : " + m_FoodAmount;
        }

        if (m_FoodAmount <= 0)
        {
            PlayerController.GameOver();
            if (m_GameOverPanel != null)
            {
                m_GameOverPanel.style.visibility = Visibility.Visible;
            }

            if (m_GameOverMessage != null)
            {
                m_GameOverMessage.text = "Game Over!\n\nYou traveled through " + m_CurrentLevel + " levels\n\nPress Enter to restart";
            }
        }
    }
}