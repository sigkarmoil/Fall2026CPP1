using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class CanvasManager : MonoBehaviour
{
    Action toTitle = () => SceneManager.LoadScene("Title");   // field, so it can be unsubscribed
    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        CreditsMenu,
        PauseMenu,
        None
    }

    [Header("UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;


    [Header("In-Game UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject creditsMenu;

    [SerializeField] private GameObject pauseMenu;
    
    [Header("Player Controller")]
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioSource sfx;
    private GroundCheck groundCheck;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startButton)
        {
            startButton.onClick.AddListener(() => TransitionSystem.vid_transition?.Invoke());
            TransitionSystem.vid_finished += GameManager.Instance.LoadGame;
        }
        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (backButton)
            backButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));
        if (resumeButton)
            resumeButton.onClick.AddListener(() =>
            {
                SetMenu(MenuType.None);
                Time.timeScale = 1;
                player.canControl = true;
            });
        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(() =>
            {
                if (SceneManager.GetActiveScene().name == "GameEnds")
                {
                    mainMenuButton.interactable = false;
                    DeliverySequence.delivery_start?.Invoke();
                }
                else SceneManager.LoadScene("Title");
            });

        if (livesText && player)
            UpdateLivesText(player.currentHealth);

        DeliverySequence.delivery_finished += toTitle;

    }

    void Awake()
    {
        if (player) groundCheck = player.GetComponentInChildren<GroundCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseMenu) return; //early return if pauseMenu is not assigned - this prevents input from being checked if the pauseMenu is not assigned. HINT: Think about where you can use this pattern to prevent other inputs from happening...

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
                Time.timeScale = 1;
                player.canControl = true;
            }
            else
            {
                if (groundCheck.isGrounded)
                {
                    SetMenu(MenuType.PauseMenu);
                    Time.timeScale = 0;
                    player.canControl = false;
                }
                else
                {
                    sfx.Play();
                }
                
            }
        }
    }

    void QuitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy() // make sure button clicks are no longer effective
    {
        if (startButton)
            startButton.onClick.RemoveAllListeners();
        if (settingsButton)
            settingsButton.onClick.RemoveAllListeners();
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (backButton)
            backButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
        if (mainMenuButton)
            mainMenuButton.onClick.RemoveAllListeners();
        TransitionSystem.vid_finished -= GameManager.Instance.LoadGame;

        DeliverySequence.delivery_finished -= toTitle;

        //live Text Program part 2
        //if (livesText)
        //    GameManager.Instance.OnLivesChanged.RemoveAllListeners();
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (settingsMenu) settingsMenu.SetActive(type == MenuType.SettingsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);
        if (creditsMenu) creditsMenu.SetActive(type == MenuType.CreditsMenu);
    }

    public void UpdateLivesText(int health)
    {
        if (livesText) livesText.text = $"Lives: {health}";
    }
}
