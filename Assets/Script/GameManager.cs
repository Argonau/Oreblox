using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements - Main")]
    public TextMeshProUGUI goldText;
    public Slider progressGauge;

    [Header("UI Elements - Upgrade Menu")]
    public GameObject upgradeMenuPanel;        // ลาก Panel 'UpgradeMenu' มาใส่
    public TextMeshProUGUI clickUpgradeText;   // Text บนปุ่มอัปเกรดค้อน
    public TextMeshProUGUI passiveUpgradeText; // Text บนปุ่มจ้างผู้ช่วย

    [Header("Visuals")]
    public Image backgroundImage;
    public Sprite[] backgroundSprites;

    [Header("Game Stats")]
    public double gold = 0;
    public double goldPerClick = 1;
    public double goldPerSecond = 0;
    public double clickUpgradeCost = 10;
    public double passiveUpgradeCost = 25;
    public int blacksmithLevel = 1;
    public double currentGauge = 0;
    public double maxGauge = 100;

    void Start()
    {
        LoadGame();
        // ปิดหน้าต่างเมนูไว้ก่อนตอนเริ่มเกม
        if (upgradeMenuPanel != null) upgradeMenuPanel.SetActive(false);

        UpdateBackground();
        UpdateUI();
    }

    void Update()
    {
        // ระบบเงินเด้งอัตโนมัติ (Passive Income)
        if (goldPerSecond > 0)
        {
            gold += goldPerSecond * Time.deltaTime;
        }
        UpdateUI();
    }

    // --- ระบบการกด (Gameplay) ---
    public void ClickAnvil()
    {
        gold += goldPerClick;

        currentGauge += 10;
        if (currentGauge >= maxGauge)
        {
            currentGauge = 0;
            gold += 50 * blacksmithLevel;
            Debug.Log("ตีดาบสำเร็จ!");
        }

        UpdateUI();
    }

    // --- ระบบจัดการหน้าต่าง UI (Upgrade Windows) ---
    public void OpenUpgradeMenu()
    {
        if (upgradeMenuPanel != null)
        {
            upgradeMenuPanel.SetActive(true); // เปิดหน้าต่าง
            UpdateUI(); // อัปเดตราคาบนปุ่มทันทีที่เปิด
        }
    }

    public void CloseUpgradeMenu()
    {
        if (upgradeMenuPanel != null)
        {
            upgradeMenuPanel.SetActive(false); // ปิดหน้าต่าง
        }
    }

    // --- ระบบซื้ออัปเกรด (Upgrades) ---
    public void BuyClickUpgrade()
    {
        if (gold >= clickUpgradeCost)
        {
            gold -= clickUpgradeCost;
            goldPerClick += 1;
            clickUpgradeCost *= 1.6;
            CheckProgression();
            UpdateUI();
        }
    }

    public void BuyPassiveUpgrade()
    {
        if (gold >= passiveUpgradeCost)
        {
            gold -= passiveUpgradeCost;
            goldPerSecond += 2;
            passiveUpgradeCost *= 1.8;
            CheckProgression();
            UpdateUI();
        }
    }

    // --- ระบบเลเวลและฉากหลัง ---
    void CheckProgression()
    {
        if (goldPerSecond >= 10 && blacksmithLevel == 1)
        {
            blacksmithLevel = 2;
            UpdateBackground();
        }
    }

    void UpdateBackground()
    {
        int index = blacksmithLevel - 1;
        if (backgroundSprites != null && index < backgroundSprites.Length && backgroundSprites[index] != null)
        {
            backgroundImage.sprite = backgroundSprites[index];
        }
    }

    // --- ระบบแสดงผล (UI Update) ---
    void UpdateUI()
    {
        // แสดงทอง
        goldText.text = "ทอง: " + System.Math.Floor(gold).ToString();

        // อัปเดตราคาในเมนูอัปเกรด
        if (clickUpgradeText != null)
            clickUpgradeText.text = "Buy Hammer\nCost: " + System.Math.Floor(clickUpgradeCost);

        if (passiveUpgradeText != null)
            passiveUpgradeText.text = "Hire Assistant\nCost: " + System.Math.Floor(passiveUpgradeCost);

        // อัปเดตหลอดเกจ
        if (progressGauge != null)
        {
            progressGauge.value = (float)(currentGauge / maxGauge);
        }
    }

    // --- ระบบ Save/Load ---
    public void SaveGame()
    {
        PlayerPrefs.SetString("Gold", gold.ToString());
        PlayerPrefs.SetString("GoldPerClick", goldPerClick.ToString());
        PlayerPrefs.SetString("GoldPerSecond", goldPerSecond.ToString());
        PlayerPrefs.SetString("ClickCost", clickUpgradeCost.ToString());
        PlayerPrefs.SetString("PassiveCost", passiveUpgradeCost.ToString());
        PlayerPrefs.SetInt("Level", blacksmithLevel);
        PlayerPrefs.SetString("Gauge", currentGauge.ToString());
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("Gold"))
        {
            gold = double.Parse(PlayerPrefs.GetString("Gold"));
            goldPerClick = double.Parse(PlayerPrefs.GetString("GoldPerClick", "1"));
            goldPerSecond = double.Parse(PlayerPrefs.GetString("GoldPerSecond", "0"));
            clickUpgradeCost = double.Parse(PlayerPrefs.GetString("ClickCost", "10"));
            passiveUpgradeCost = double.Parse(PlayerPrefs.GetString("PassiveCost", "25"));
            blacksmithLevel = PlayerPrefs.GetInt("Level", 1);
            currentGauge = double.Parse(PlayerPrefs.GetString("Gauge", "0"));
        }
    }

    void OnApplicationPause(bool isPaused) { if (isPaused) SaveGame(); }
    void OnApplicationQuit() { SaveGame(); }
}