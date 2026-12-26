using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AirlineInfo
{
    public string airlineName;
    [TextArea] public string description;
    public Sprite logo;
    public AirlineInfo(string name, string info)
    { airlineName = name; description = info; }
}

public class AirlineSelectionController : MonoBehaviour
{
    public List<AirlineInfo> airlines = new List<AirlineInfo>();
    public Transform listContent;
    public Button itemButtonPrefab;
    public InputField searchInput;
    public Text selectedNameText;
    public Text descriptionText;
    public Image logoImage;
    public Button confirmButton;

    AirlineInfo selected;
    const string SelectedKey = "PCS_SELECTED_AIRLINE";

    void Start()
    {
        if (airlines.Count == 0) AddDefaultAirlines();
        if (searchInput != null) searchInput.onValueChanged.AddListener(RefreshList);
        RefreshList("");
        if (confirmButton != null) confirmButton.interactable = false;
    }

    void AddDefaultAirlines()
    {
        string[] names = {
            "low fares no maintenance", "goldenhour express", "straw berry airlines",
            "AER BINGUS", "byan air", "Middle ruha CARGO regional", "hero air",
            "Paro air system", "japan intl. Airlines", "Korean air system",
            "korean air commuter", "korean air cargo", "korean express air",
            "korean business", "us fly", "bracing air", "ciel", "hanuel", "Mirai",
            "jetmaster", "aeronautica", "avionics express", "pta", "USEX",
            "aurelian", "mainlynx"
        };
        foreach (string name in names)
            airlines.Add(new AirlineInfo(name, "Player airline selection."));
    }

    public void RefreshList(string query)
    {
        if (listContent == null || itemButtonPrefab == null) return;
        foreach (Transform child in listContent) Destroy(child.gameObject);
        foreach (AirlineInfo info in airlines)
        {
            if (!string.IsNullOrEmpty(query) &&
                !info.airlineName.ToLower().Contains(query.ToLower())) continue;
            AirlineInfo captured = info;
            Button button = Instantiate(itemButtonPrefab, listContent);
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.text = info.airlineName;
            button.onClick.AddListener(() => Select(captured));
        }
    }

    void Select(AirlineInfo info)
    {
        selected = info;
        if (selectedNameText != null) selectedNameText.text = info.airlineName;
        if (descriptionText != null) descriptionText.text = info.description;
        if (logoImage != null)
        {
            logoImage.sprite = info.logo;
            logoImage.enabled = info.logo != null;
        }
        if (confirmButton != null) confirmButton.interactable = true;
    }

    public void ConfirmSelection()
    {
        if (selected == null) return;
        PlayerPrefs.SetString(SelectedKey, selected.airlineName);
        PlayerPrefs.Save();
        if (selectedNameText != null)
            selectedNameText.text = "Selected: " + selected.airlineName;
    }
}
