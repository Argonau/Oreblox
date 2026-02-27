using UnityEngine;
using UnityEngine.UI; // ต้องมีบรรทัดนี้เพื่อใช้งาน Image และ Slider
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI goldText;

    // --- ส่วนของฉากหลังและเกจ ---
    public Image backgroundImage; // ช่องใส่ UI ภาพฉากหลัง
    public Sprite[] backgroundSprites; // ช่องใส่รูปฉากหลังแต่ละเลเวล (เลเวล 1 ใส่ช่อง 0, เลเวล 2 ใส่ช่อง 1)
    public Slider progressGauge; // ช่องใส่ UI หลอดเกจ
    public double currentGauge = 0; // ค่าเกจปัจจุบัน
    public double maxGauge = 100; // ค่าเกจสูงสุด

    public double gold = 0;
    public double goldPerClick = 1;
    public double goldPerSecond = 0;
    public double clickUpgradeCost = 10;
    public double passiveUpgradeCost = 25;
    public int blacksmithLevel = 1;

    void Start()
    {
        LoadGame();
        UpdateBackground(); // อัปเดตฉากหลังทันทีตอนเปิดเกม
        UpdateUI();
    }

    void Update()
    {
        gold += goldPerSecond * Time.deltaTime;
        UpdateUI();
    }

    public void ClickAnvil()
    {
        gold += goldPerClick;

        // เพิ่มเกจทุกครั้งที่คลิก
        currentGauge += 10;
        if (currentGauge >= maxGauge)
        {
            currentGauge = 0; // รีเซ็ตเกจเมื่อเต็ม
            gold += 50; // โบนัสทองเมื่อตีเกจเต็ม (แก้ตัวเลขได้ตามชอบ)
            Debug.Log("ได้โบนัสตีดาบสำเร็จ!");
        }

        UpdateUI();
    }

    public void BuyClickUpgrade()
    {
        if (gold >= clickUpgradeCost)
        {
            gold -= clickUpgradeCost;
            goldPerClick += 1;
            clickUpgradeCost *= 1.5;
            CheckProgression();
        }
    }

    public void BuyPassiveUpgrade()
    {
        if (gold >= passiveUpgradeCost)
        {
            gold -= passiveUpgradeCost;
            goldPerSecond += 2;
            passiveUpgradeCost *= 1.5;
            CheckProgression();
        }
    }

    void CheckProgression()
    {
        // ถ้าเตาหลอมทำงานเกิน 10 และยังอยู่เลเวล 1 ให้อัปเกรดเป็นเลเวล 2
        if (goldPerSecond >= 10 && blacksmithLevel == 1)
        {
            blacksmithLevel = 2;
            UpdateBackground(); // เรียกใช้ฟังก์ชันสลับรูป
        }
    }

    // ฟังก์ชันสำหรับเปลี่ยนรูปฉากหลังตามเลเวล
    void UpdateBackground()
    {
        int index = blacksmithLevel - 1; // Array เริ่มนับจาก 0 (เลเวล 1 = ตำแหน่ง 0)

        if (index < backgroundSprites.Length && backgroundSprites[index] != null)
        {
            backgroundImage.sprite = backgroundSprites[index];
        }
    }

    // --- ระบบ Save/Load เหมือนเดิม เพิ่มการเซฟเกจ ---
    public void SaveGame()
    {
        PlayerPrefs.SetString("Gold", gold.ToString());
        PlayerPrefs.SetString("GoldPerClick", goldPerClick.ToString());
        PlayerPrefs.SetString("GoldPerSecond", goldPerSecond.ToString());
        PlayerPrefs.SetString("ClickCost", clickUpgradeCost.ToString());
        PlayerPrefs.SetString("PassiveCost", passiveUpgradeCost.ToString());
        PlayerPrefs.SetInt("Level", blacksmithLevel);

        PlayerPrefs.SetString("Gauge", currentGauge.ToString()); // เซฟหลอดเกจ
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("Gold"))
        {
            gold = double.Parse(PlayerPrefs.GetString("Gold"));
            goldPerClick = double.Parse(PlayerPrefs.GetString("GoldPerClick"));
            goldPerSecond = double.Parse(PlayerPrefs.GetString("GoldPerSecond"));
            clickUpgradeCost = double.Parse(PlayerPrefs.GetString("ClickCost", "10"));
            passiveUpgradeCost = double.Parse(PlayerPrefs.GetString("PassiveCost", "25"));
            blacksmithLevel = PlayerPrefs.GetInt("Level", 1);

            currentGauge = double.Parse(PlayerPrefs.GetString("Gauge", "0"));
        }
    }

    void OnApplicationPause(bool isPaused) { if (isPaused) SaveGame(); }
    void OnApplicationQuit() { SaveGame(); }

    void UpdateUI()
    {
        goldText.text = "ทอง: " + System.Math.Floor(gold).ToString();

        // ทำให้หลอดเกจขยับตามค่าปัจจุบัน
        if (progressGauge != null)
        {
            progressGauge.value = (float)(currentGauge / maxGauge);
        }
    }
}