using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AircraftInfo
{
    public string aircraftName;
    public string rating;
    public int priceCP;
    [TextArea] public string description;
    public bool unlockedByDefault;

    public AircraftInfo(string name, string tier, int price, string info, bool unlocked = false)
    {
        aircraftName = name; rating = tier; priceCP = price;
        description = info; unlockedByDefault = unlocked;
    }
}

public class AircraftSelectionController : MonoBehaviour
{
    public List<AircraftInfo> aircraft = new List<AircraftInfo>();
    public Transform listContent;
    public Button itemButtonPrefab;
    public Text detailName;
    public Text detailRating;
    public Text detailPrice;
    public Text detailDescription;
    public Text cpText;
    public Button buyOrSelectButton;
    public InputField searchInput;

    AircraftInfo selected;
    const string WalletKey = "PCS_CP";
    const string SelectedKey = "PCS_SELECTED_AIRCRAFT";

    void Start()
    {
        if (aircraft.Count == 0) AddDefaultAircraft();
        if (searchInput != null) searchInput.onValueChanged.AddListener(Filter);
        RefreshList();
        RefreshWallet();
    }

    void AddDefaultAircraft()
    {
        string[] sx = { "TU144", "777", "767", "757", "747" };
        string[] x = { "737 NG", "727", "L-1011", "A320 FAMILY", "A32N FAMILY" };
        string[] s = { "SAAB340", "SAAB2000" };
        string[] a = { "737 CLASSIC", "787", "A350", "A340", "A330", "A380" };
        string[] b = { "A310", "A300", "A220" };
        string[] c = { "E-JET" };
        string[] d = { "717", "707", "7J7", "TU204", "IL112", "747SP" };
        string[] e = { "MD11", "B720", "CESSNA172", "ATR42", "ATR72" };
        string[] f = { "DC10", "Q100-400", "CONCORDE" };
        string[] z = { "DC10 CLASSIC", "737 MAX", "DASSAULT RAFALE", "SR22", "C182" };
        AddTier(sx, "SX", 0); AddTier(x, "X", 150); AddTier(s, "S", 250);
        AddTier(a, "A", 350); AddTier(b, "B", 450); AddTier(c, "C", 550);
        AddTier(d, "D", 650); AddTier(e, "E", 750); AddTier(f, "F", 850);
        AddTier(z, "Z", 950);
    }

    void AddTier(string[] names, string tier, int price)
    {
        foreach (string n in names)
            aircraft.Add(new AircraftInfo(n, tier, price, "Game aircraft class: " + tier,
                aircraft.Count == 0));
    }

    public void Filter(string query) { RefreshList(query); }

    public void RefreshList(string query = "")
    {
        if (listContent == null || itemButtonPrefab == null) return;
        foreach (Transform child in listContent) Destroy(child.gameObject);
        foreach (AircraftInfo info in aircraft)
        {
            if (!string.IsNullOrEmpty(query) &&
                !info.aircraftName.ToLower().Contains(query.ToLower())) continue;
            AircraftInfo captured = info;
            Button button = Instantiate(itemButtonPrefab, listContent);
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.text = info.aircraftName + "  [" + info.rating + "]";
            button.onClick.AddListener(() => Select(captured));
        }
    }

    void Select(AircraftInfo info)
    {
        selected = info;
        if (detailName != null) detailName.text = info.aircraftName;
        if (detailRating != null) detailRating.text = "Rating: " + info.rating;
        if (detailPrice != null) detailPrice.text = "Price: " + info.priceCP + " CP";
        if (detailDescription != null) detailDescription.text = info.description;
        if (buyOrSelectButton != null) buyOrSelectButton.interactable = true;
    }

    public void BuyOrSelect()
    {
        if (selected == null) return;
        string key = "PCS_AIRCRAFT_UNLOCK_" + selected.aircraftName;
        bool unlocked = selected.unlockedByDefault || PlayerPrefs.GetInt(key, 0) == 1;
        if (!unlocked)
        {
            int cp = PlayerPrefs.GetInt(WalletKey, 0);
            if (cp < selected.priceCP) return;
            PlayerPrefs.SetInt(WalletKey, cp - selected.priceCP);
            PlayerPrefs.SetInt(key, 1);
        }
        PlayerPrefs.SetString(SelectedKey, selected.aircraftName);
        PlayerPrefs.Save();
        RefreshWallet();
        if (detailPrice != null) detailPrice.text = "Selected: " + selected.aircraftName;
    }

    void RefreshWallet()
    {
        if (cpText != null) cpText.text = PlayerPrefs.GetInt(WalletKey, 0) + " CP";
    }
}
