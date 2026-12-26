using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AirportInfo
{
    public string airportName;
    [TextArea] public string description;
    public Sprite previewImage;
    public AirportInfo(string name, string info)
    { airportName = name; description = info; }
}

public class AirportSelectionController : MonoBehaviour
{
    public List<AirportInfo> airports = new List<AirportInfo>();
    public Transform listContent;
    public Button itemButtonPrefab;
    public InputField searchInput;
    public Text selectedNameText;
    public Text descriptionText;
    public Image previewImage;
    public Button confirmButton;

    AirportInfo selected;
    const string SelectedKey = "PCS_SELECTED_AIRPORT";

    void Start()
    {
        if (airports.Count == 0) AddDefaultAirports();
        if (searchInput != null) searchInput.onValueChanged.AddListener(RefreshList);
        RefreshList("");
        if (confirmButton != null) confirmButton.interactable = false;
    }

    void AddDefaultAirports()
    {
        airports.Add(new AirportInfo("캑터스 공군기지", "사용자 제작 공항"));
        airports.Add(new AirportInfo("우르르서스", "사용자 제작 공항"));
        airports.Add(new AirportInfo("록히 록히", "사용자 제작 공항"));
        airports.Add(new AirportInfo("마히 마리디아 국제공항", "사용자 제작 공항"));
        airports.Add(new AirportInfo("메리디안 타운", "사용자 제작 공항"));
        airports.Add(new AirportInfo("파라", "사용자 제작 공항"));
        airports.Add(new AirportInfo("스토니온 비행장", "사용자 제작 공항"));
    }

    public void RefreshList(string query)
    {
        if (listContent == null || itemButtonPrefab == null) return;
        foreach (Transform child in listContent) Destroy(child.gameObject);
        foreach (AirportInfo info in airports)
        {
            if (!string.IsNullOrEmpty(query) &&
                !info.airportName.ToLower().Contains(query.ToLower())) continue;
            AirportInfo captured = info;
            Button button = Instantiate(itemButtonPrefab, listContent);
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.text = info.airportName;
            button.onClick.AddListener(() => Select(captured));
        }
    }

    void Select(AirportInfo info)
    {
        selected = info;
        if (selectedNameText != null) selectedNameText.text = info.airportName;
        if (descriptionText != null) descriptionText.text = info.description;
        if (previewImage != null)
        {
            previewImage.sprite = info.previewImage;
            previewImage.enabled = info.previewImage != null;
        }
        if (confirmButton != null) confirmButton.interactable = true;
    }

    public void ConfirmSelection()
    {
        if (selected == null) return;
        PlayerPrefs.SetString(SelectedKey, selected.airportName);
        PlayerPrefs.Save();
        if (selectedNameText != null)
            selectedNameText.text = "Selected: " + selected.airportName;
    }
}
