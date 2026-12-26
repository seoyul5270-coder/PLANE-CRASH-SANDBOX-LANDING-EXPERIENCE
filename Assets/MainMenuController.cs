using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject modeSelectPanel;
    public GameObject aircraftPanel;
    public GameObject airportPanel;
    public GameObject airlinePanel;
    public GameObject settingsPanel;
    public GameObject aboutPanel;

    [Header("Optional labels")]
    public Text crashPointsText;
    public Text levelText;

    void Start()
    {
        ShowMainMenu();
        RefreshStatus();
    }

    public void ShowMainMenu()
    {
        SetOnly(mainMenuPanel);
    }

    public void OpenModeSelect() { SetOnly(modeSelectPanel); }
    public void OpenAircraft() { SetOnly(aircraftPanel); }
    public void OpenAirports() { SetOnly(airportPanel); }
    public void OpenAirlines() { SetOnly(airlinePanel); }
    public void OpenSettings() { SetOnly(settingsPanel); }
    public void OpenAbout() { SetOnly(aboutPanel); }

    public void RefreshStatus()
    {
        if (crashPointsText != null)
            crashPointsText.text = "CP: " + PlayerPrefs.GetInt("PCS_CP", 0);
        if (levelText != null)
            levelText.text = "LEVEL " + PlayerPrefs.GetInt("PCS_LEVEL", 1);
    }

    void SetOnly(GameObject target)
    {
        GameObject[] panels = { mainMenuPanel, modeSelectPanel, aircraftPanel,
            airportPanel, airlinePanel, settingsPanel, aboutPanel };
        foreach (GameObject panel in panels)
            if (panel != null) panel.SetActive(panel == target);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
