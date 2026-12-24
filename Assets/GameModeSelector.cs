using UnityEngine;
using UnityEngine.UI;

public class GameModeSelector : MonoBehaviour
{
    public enum GameMode
    {
        None,
        LandingExperience,
        FreeFlight,
        EmergencyMode,
        SandboxMode
    }

    [Header("Mode Buttons")]
    [SerializeField] private Button landingExperienceButton;
    [SerializeField] private Button freeFlightButton;
    [SerializeField] private Button emergencyModeButton;
    [SerializeField] private Button sandboxModeButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button confirmButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject modeSelectPanel;
    [SerializeField] private GameObject confirmationPanel;

    [Header("UI Text")]
    [SerializeField] private Text selectedModeText;
    [SerializeField] private Text descriptionText;

    [Header("Scene Loading (Optional)")]
    [Tooltip("Leave blank to use the mode selection event without loading a scene.")]
    [SerializeField] private string landingSceneName = "";
    [SerializeField] private string freeFlightSceneName = "";
    [SerializeField] private string emergencySceneName = "";
    [SerializeField] private string sandboxSceneName = "";

    public GameMode SelectedMode { get; private set; } = GameMode.None;

    public System.Action<GameMode> OnModeConfirmed;

    private void Awake()
    {
        AddListener(landingExperienceButton, SelectLandingExperience);
        AddListener(freeFlightButton, SelectFreeFlight);
        AddListener(emergencyModeButton, SelectEmergencyMode);
        AddListener(sandboxModeButton, SelectSandboxMode);
        AddListener(backButton, BackToMainMenu);
        AddListener(confirmButton, ConfirmSelectedMode);

        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);
    }

    private void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    public void OpenModeSelection()
    {
        SelectedMode = GameMode.None;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (modeSelectPanel != null)
            modeSelectPanel.SetActive(true);

        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        UpdateSelectionText();
    }

    public void SelectLandingExperience()
    {
        SelectMode(GameMode.LandingExperience,
            "착륙 경험 모드: 다양한 공항에서 착륙 도전을 진행합니다.");
    }

    public void SelectFreeFlight()
    {
        SelectMode(GameMode.FreeFlight,
            "자유 비행 모드: 자유롭게 비행 환경을 탐험합니다.");
    }

    public void SelectEmergencyMode()
    {
        SelectMode(GameMode.EmergencyMode,
            "비상 상황 모드: 가상의 비상 시나리오를 체험합니다.");
    }

    public void SelectSandboxMode()
    {
        SelectMode(GameMode.SandboxMode,
            "샌드박스 모드: 자유로운 실험과 게임 내 물리 효과를 관찰합니다.");
    }

    private void SelectMode(GameMode mode, string description)
    {
        SelectedMode = mode;
        UpdateSelectionText(description);

        if (confirmationPanel != null)
            confirmationPanel.SetActive(true);
    }

    private void UpdateSelectionText(string description = "")
    {
        if (selectedModeText != null)
        {
            selectedModeText.text = SelectedMode == GameMode.None
                ? "선택된 모드: 없음"
                : "선택된 모드: " + GetModeDisplayName(SelectedMode);
        }

        if (descriptionText != null)
            descriptionText.text = description;
    }

    public void ConfirmSelectedMode()
    {
        if (SelectedMode == GameMode.None)
        {
            Debug.LogWarning("먼저 게임 모드를 선택하세요.");
            return;
        }

        Debug.Log("선택한 게임 모드: " + SelectedMode);
        OnModeConfirmed?.Invoke(SelectedMode);

        string sceneName = GetSceneName(SelectedMode);

        if (!string.IsNullOrWhiteSpace(sceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("씬 이름이 설정되지 않았습니다. 모드 선택 이벤트만 전달했습니다.");
        }
    }

    public void BackToMainMenu()
    {
        SelectedMode = GameMode.None;

        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        if (modeSelectPanel != null)
            modeSelectPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        UpdateSelectionText();
    }

    private string GetModeDisplayName(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.LandingExperience: return "LANDING EXPERIENCE";
            case GameMode.FreeFlight: return "FREE FLIGHT";
            case GameMode.EmergencyMode: return "EMERGENCY MODE";
            case GameMode.SandboxMode: return "SANDBOX MODE";
            default: return "NONE";
        }
    }

    private string GetSceneName(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.LandingExperience: return landingSceneName;
            case GameMode.FreeFlight: return freeFlightSceneName;
            case GameMode.EmergencyMode: return emergencySceneName;
            case GameMode.SandboxMode: return sandboxSceneName;
            default: return "";
        }
    }
}
