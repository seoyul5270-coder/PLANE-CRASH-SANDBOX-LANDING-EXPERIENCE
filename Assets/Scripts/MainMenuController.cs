using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Main Menu Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button aircraftButton;
    [SerializeField] private Button airportsButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button aboutButton;

    [Header("Bottom Menu Buttons")]
    [SerializeField] private Button multiplayerButton;
    [SerializeField] private Button leaderboardButton;
    [SerializeField] private Button dailyRewardsButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectPanel;
    [SerializeField] private GameObject aircraftPanel;
    [SerializeField] private GameObject airportsPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private GameObject multiplayerPanel;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject dailyRewardsPanel;

    [Header("Player Status")]
    [SerializeField] private Text crashPointsText;
    [SerializeField] private Text levelText;
    [SerializeField] private int startingCrashPoints = 0;
    [SerializeField] private int startingLevel = 1;

    private GameObject[] allPanels;

    private void Awake()
    {
        allPanels = new GameObject[]
        {
            mainMenuPanel,
            modeSelectPanel,
            aircraftPanel,
            airportsPanel,
            settingsPanel,
            aboutPanel,
            multiplayerPanel,
            leaderboardPanel,
            dailyRewardsPanel
        };

        AddButtonListener(playButton, ShowModeSelect);
        AddButtonListener(aircraftButton, ShowAircraft);
        AddButtonListener(airportsButton, ShowAirports);
        AddButtonListener(settingsButton, ShowSettings);
        AddButtonListener(aboutButton, ShowAbout);
        AddButtonListener(multiplayerButton, ShowMultiplayer);
        AddButtonListener(leaderboardButton, ShowLeaderboard);
        AddButtonListener(dailyRewardsButton, ShowDailyRewards);
    }

    private void Start()
    {
        ShowMainMenu();
        SetCrashPoints(startingCrashPoints);
        SetPlayerLevel(startingLevel);
    }

    private void AddButtonListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
    }

    private void HideAllPanels()
    {
        if (allPanels == null) return;

        foreach (GameObject panel in allPanels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }

    private void ShowPanel(GameObject panel)
    {
        HideAllPanels();

        if (panel != null)
        {
            panel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("A menu panel has not been assigned in the Inspector.");
        }
    }

    public void ShowMainMenu() { ShowPanel(mainMenuPanel); }
    public void ShowModeSelect() { ShowPanel(modeSelectPanel); }
    public void ShowAircraft() { ShowPanel(aircraftPanel); }
    public void ShowAirports() { ShowPanel(airportsPanel); }
    public void ShowSettings() { ShowPanel(settingsPanel); }
    public void ShowAbout() { ShowPanel(aboutPanel); }
    public void ShowMultiplayer() { ShowPanel(multiplayerPanel); }
    public void ShowLeaderboard() { ShowPanel(leaderboardPanel); }
    public void ShowDailyRewards() { ShowPanel(dailyRewardsPanel); }

    public void SetCrashPoints(int amount)
    {
        int safeAmount = Mathf.Max(0, amount);

        if (crashPointsText != null)
        {
            crashPointsText.text = safeAmount.ToString("N0") + " CP";
        }
    }

    public void SetPlayerLevel(int level)
    {
        int safeLevel = Mathf.Max(1, level);

        if (levelText != null)
        {
            levelText.text = "Lv. " + safeLevel;
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit requested.");
        Application.Quit();
    }
}
