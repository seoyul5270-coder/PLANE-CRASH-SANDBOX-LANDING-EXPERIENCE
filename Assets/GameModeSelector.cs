using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class GameModeSelector : MonoBehaviour
{
    public enum GameMode { LandingExperience, FreeFlight, EmergencyMode, SandboxMode }

    [Header("Panels")]
    public GameObject modePanel;
    public GameObject confirmPanel;

    [Header("UI")]
    public Text selectedModeText;
    public Text confirmText;
    public Button confirmButton;

    [Header("Optional scene names")]
    public string landingScene = "";
    public string freeFlightScene = "";
    public string emergencyScene = "";
    public string sandboxScene = "";

    public GameMode SelectedMode { get; private set; }
    public event Action<GameMode> OnModeConfirmed;

    public void ChooseLanding() { Choose(GameMode.LandingExperience); }
    public void ChooseFreeFlight() { Choose(GameMode.FreeFlight); }
    public void ChooseEmergency() { Choose(GameMode.EmergencyMode); }
    public void ChooseSandbox() { Choose(GameMode.SandboxMode); }

    void Choose(GameMode mode)
    {
        SelectedMode = mode;
        if (selectedModeText != null) selectedModeText.text = mode.ToString();
        if (confirmText != null) confirmText.text = "Start " + mode + "?";
        if (modePanel != null) modePanel.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(true);
    }

    public void BackToModes()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (modePanel != null) modePanel.SetActive(true);
    }

    public void ConfirmMode()
    {
        PlayerPrefs.SetString("PCS_SELECTED_MODE", SelectedMode.ToString());
        PlayerPrefs.Save();
        OnModeConfirmed?.Invoke(SelectedMode);

        string scene = GetSceneName(SelectedMode);
        if (!string.IsNullOrWhiteSpace(scene))
            SceneManager.LoadScene(scene);
    }

    string GetSceneName(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.LandingExperience: return landingScene;
            case GameMode.FreeFlight: return freeFlightScene;
            case GameMode.EmergencyMode: return emergencyScene;
            case GameMode.SandboxMode: return sandboxScene;
            default: return "";
        }
    }
}
