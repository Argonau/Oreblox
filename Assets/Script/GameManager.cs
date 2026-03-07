using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class WeaponData
{
    public string weaponName;
    public bool isUnlocked;
    public int currentTier = 0;
    public int maxTier = 5;
    public double baseIncome = 1;
    public double[] tierUpgradeCosts;
    public Sprite weaponIcon;
}

[System.Serializable]
public class CustomerOrder
{
    public int reqAmount;
    public double reward;
    public float timeLeft;
    public bool isVip;
    public OrderSlot uiSlot;
}

public class GameManager : MonoBehaviour
{
    [Header("UI Panels (Tabs)")]
    public GameObject mainGamePanel;
    public GameObject customerPanel;
    public GameObject upgradePanel;

    [Header("UI Elements - Global")]
    public TextMeshProUGUI globalResourcesText;

    [Header("UI Elements - Main")]
    public TextMeshProUGUI goldText;
    public Slider playerGauge;
    public Slider workerGauge;
    public TextMeshProUGUI currentWeaponText;

    [Header("UI Elements - Upgrade Menu")]
    public TextMeshProUGUI weaponUpgradeButtonText;
    public TextMeshProUGUI shopUpgradeButtonText;
    public TextMeshProUGUI hireWorkerText;
    public TextMeshProUGUI playerUpgradeText;
    public TextMeshProUGUI workerYieldUpgradeText;

    [Header("Customer Order Board System")]
    public int craftedWeapons = 0;
    public TextMeshProUGUI inventoryText;
    public int maxOrders = 5;
    public float orderSpawnInterval = 3f;
    private float orderSpawnTimer = 0f;
    public GameObject orderPrefab;
    public Transform orderContainer;
    private List<CustomerOrder> activeOrders = new List<CustomerOrder>();

    [Header("End Game System (G-18)")]
    public GameObject endGamePanel;
    public GameObject g18ButtonObj;
    public TextMeshProUGUI g18ButtonText;
    public double g18Cost = 100000;
    public bool isGameWon = false;

    [Header("Visuals")]
    public SpriteRenderer backgroundImage;
    public Image weaponDisplayImage;
    public Sprite[] shopBackgrounds;

    [Header("Animation System")]
    public Animator blacksmithAnimator;

    [Header("Floating Text & VFX System")]
    public GameObject floatingTextPrefab;
    public Transform textSpawnPoint; // [✨ ของใหม่] ต้องอยู่นอก Canvas
    public Transform canvasTransform;
    public GameObject uiSparkPrefab;
    public int sparkAmount = 10;

    [Header("Game Data - Weapons")]
    public WeaponData[] weapons;
    public int currentWeaponIndex = 0;

    [Header("Game Data - Shop & Stats")]
    public double gold = 0;
    public int shopLevel = 1;
    public float sellPriceMultiplier = 1.0f;
    public float workerSpeedMultiplier = 1.0f;

    [Header("Game Data - Progression (5 Tier / 3 Round)")]
    public int playerTier = 0;
    public int playerRound = 0;
    public double playerBaseCost = 100;

    public int workerLevel = 0;
    public int workerTier = 0;
    public double workerBaseCost = 500;

    public int workerYield = 1;
    public double workerYieldUpgradeCost = 1000;

    public int totalClicks = 0;

    [Header("Upgrade Costs")]
    public double shopUpgradeCost_Lv2 = 5000;
    public double shopUpgradeCost_Lv3 = 15000;

    private double currentPlayerGaugeValue = 0;
    private double currentWorkerGaugeValue = 0;
    private double maxGauge = 100;

    void Start()
    {
        if (weapons == null || weapons.Length == 0)
        {
            weapons = new WeaponData[1];
            weapons[0] = new WeaponData { weaponName = "Basic Hammer", isUnlocked = true, tierUpgradeCosts = new double[] { 50, 150, 300, 500, 800 } };
        }

        LoadGame();
        UpdateShopBuffs();
        UpdateUI();

        SwitchTab(0);
        if (endGamePanel != null) endGamePanel.SetActive(false);
        // GenerateOrder(); // เอาออก เพราะเดี๋ยวจะพังถ้า Prefab ยังไม่พร้อม ปล่อยให้ Update จัดการ
    }

    void Update()
    {
        if ((workerLevel > 0 || workerTier > 0) && !isGameWon)
        {
            double workerPower = (5 + (workerLevel * 5) + (workerTier * 2));
            currentWorkerGaugeValue += (workerPower * workerSpeedMultiplier) * Time.deltaTime;

            while (currentWorkerGaugeValue >= maxGauge)
            {
                currentWorkerGaugeValue -= maxGauge;
                ProcessCraftSuccess(false);
            }
        }
        ManageOrders();
        UpdateUI();
    }

    public void ClickAnvil()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayAnvilHit();
        SpawnUISparks(); // [✨ ของใหม่] โค้ดที่เรียกใช้การแก้พิกัด
        totalClicks++;

        if (blacksmithAnimator != null) blacksmithAnimator.SetTrigger("Hit");

        double clickPower = 10 + (playerRound * 10) + (playerTier * 2);
        currentPlayerGaugeValue += clickPower;

        SpawnFloatingText("Hit!", Color.gray, 0f); // [✨ ของใหม่] โค้ดที่เรียกใช้การแก้พิกัด

        while (currentPlayerGaugeValue >= maxGauge)
        {
            currentPlayerGaugeValue -= maxGauge;
            ProcessCraftSuccess(true);
        }
        UpdateUI();
    }

    private void ProcessCraftSuccess(bool isPlayer)
    {
        WeaponData currentWp = weapons[currentWeaponIndex];
        int baseDrop = isPlayer ? 1 : workerYield;
        int finalDrop = baseDrop;

        float critChance = (currentWeaponIndex * 5 + currentWp.currentTier) * 0.005f;
        int critMult = (currentWeaponIndex / 3) + 2;

        if (Random.value <= critChance)
        {
            finalDrop = baseDrop * critMult;
            SpawnFloatingText($"CRITICAL!\n+{finalDrop}", Color.yellow, 50f);
        }
        else if (isPlayer) SpawnFloatingText("Crafted!\n+1", Color.white, 50f);
        else SpawnFloatingText($"Worker Craft!\n+{baseDrop}", Color.cyan, 50f);

        craftedWeapons += finalDrop;
    }

    public void BuyPlayerUpgrade() { /* ของเดิม (ข้ามเพื่อความกระชับ) */ if (playerRound >= 3 && shopLevel < 2 || playerRound >= 6 && shopLevel < 3) { AudioManager.instance?.PlayBuyFail(); return; } double cost = playerBaseCost * Mathf.Pow(1.45f, (playerRound * 5 + playerTier)); if (gold >= cost) { gold -= cost; playerTier++; if (playerTier >= 5) { playerTier = 0; playerRound++; } AudioManager.instance?.PlayBuySuccess(); SaveGame(); UpdateUI(); } else { AudioManager.instance?.PlayBuyFail(); } }
    public void BuyWorker() { /* ของเดิม (ข้ามเพื่อความกระชับ) */ int maxRounds = (shopLevel == 1) ? 3 : (shopLevel == 2) ? 6 : 9; if (workerLevel >= maxRounds) { AudioManager.instance?.PlayBuyFail(); return; } double cost = workerBaseCost * Mathf.Pow(1.5f, (workerLevel * 5 + workerTier)); if (gold >= cost) { gold -= cost; workerTier++; if (workerTier >= 5) { workerTier = 0; workerLevel++; } AudioManager.instance?.PlayBuySuccess(); SaveGame(); UpdateUI(); } else { AudioManager.instance?.PlayBuyFail(); } }
    public void BuyWorkerYieldUpgrade() { /* ของเดิม (ข้ามเพื่อความกระชับ) */ if ((workerLevel > 0 || workerTier > 0) && gold >= workerYieldUpgradeCost) { gold -= workerYieldUpgradeCost; workerYieldUpgradeCost *= 2.5; workerYield++; AudioManager.instance?.PlayBuySuccess(); SaveGame(); UpdateUI(); } else { AudioManager.instance?.PlayBuyFail(); } }
    public void BuyWeaponUpgrade() { /* ของเดิม (ข้ามเพื่อความกระชับ) */ if (CanUpgradeShop()) { AudioManager.instance?.PlayBuyFail(); return; } WeaponData currentWp = weapons[currentWeaponIndex]; if (currentWp.currentTier < currentWp.maxTier) { double cost = currentWp.tierUpgradeCosts[currentWp.currentTier]; if (gold >= cost) { gold -= cost; currentWp.currentTier++; AudioManager.instance?.PlayBuySuccess(); if (currentWp.currentTier >= currentWp.maxTier && currentWeaponIndex + 1 < weapons.Length) { int nIdx = currentWeaponIndex + 1; if (!((nIdx == 3 && shopLevel < 2) || (nIdx == 6 && shopLevel < 3))) { weapons[nIdx].isUnlocked = true; currentWeaponIndex++; } } SaveGame(); UpdateUI(); } else { AudioManager.instance?.PlayBuyFail(); } } }
    public void BuyShopUpgrade() { /* ของเดิม (ข้ามเพื่อความกระชับ) */ if (shopLevel == 1 && gold >= shopUpgradeCost_Lv2 && CanUpgradeShop()) { gold -= shopUpgradeCost_Lv2; shopLevel = 2; UpdateShopBuffs(); AudioManager.instance?.PlayBuySuccess(); SaveGame(); } else if (shopLevel == 2 && gold >= shopUpgradeCost_Lv3 && CanUpgradeShop()) { gold -= shopUpgradeCost_Lv3; shopLevel = 3; UpdateShopBuffs(); AudioManager.instance?.PlayBuySuccess(); SaveGame(); } else { AudioManager.instance?.PlayBuyFail(); } UpdateUI(); }

    public void SaveGame()
    {
        PlayerPrefs.SetString("Gold", gold.ToString());
        PlayerPrefs.SetInt("ShopLevel", shopLevel);
        PlayerPrefs.SetInt("WeaponIndex", currentWeaponIndex);
        PlayerPrefs.SetInt("CurrentWeaponTier", weapons[currentWeaponIndex].currentTier);
        PlayerPrefs.SetInt("PlayerRound", playerRound);
        PlayerPrefs.SetInt("PlayerTier", playerTier);
        PlayerPrefs.SetInt("WorkerLevel", workerLevel);
        PlayerPrefs.SetInt("WorkerTier", workerTier);
        PlayerPrefs.SetInt("WorkerYield", workerYield);
        PlayerPrefs.SetString("WorkerYieldCost", workerYieldUpgradeCost.ToString());
        PlayerPrefs.SetInt("TotalClicks", totalClicks);
        PlayerPrefs.SetInt("IsGameWon", isGameWon ? 1 : 0);
        PlayerPrefs.SetInt("CraftedWeapons", craftedWeapons);
        for (int i = 0; i < weapons.Length; i++) PlayerPrefs.SetInt("WpUnlocked_" + i, weapons[i].isUnlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("Gold"))
        {
            gold = double.Parse(PlayerPrefs.GetString("Gold"));
            shopLevel = PlayerPrefs.GetInt("ShopLevel", 1);
            currentWeaponIndex = PlayerPrefs.GetInt("WeaponIndex", 0);
            playerRound = PlayerPrefs.GetInt("PlayerRound", 0);
            playerTier = PlayerPrefs.GetInt("PlayerTier", 0);
            workerLevel = PlayerPrefs.GetInt("WorkerLevel", 0);
            workerTier = PlayerPrefs.GetInt("WorkerTier", 0);
            workerYield = PlayerPrefs.GetInt("WorkerYield", 1);
            workerYieldUpgradeCost = double.Parse(PlayerPrefs.GetString("WorkerYieldCost", "1000"));
            totalClicks = PlayerPrefs.GetInt("TotalClicks", 0);
            isGameWon = PlayerPrefs.GetInt("IsGameWon", 0) == 1;
            craftedWeapons = PlayerPrefs.GetInt("CraftedWeapons", 0);
            for (int i = 0; i < weapons.Length; i++) weapons[i].isUnlocked = PlayerPrefs.GetInt("WpUnlocked_" + i, i == 0 ? 1 : 0) == 1;
            weapons[currentWeaponIndex].currentTier = PlayerPrefs.GetInt("CurrentWeaponTier", 0);
        }
    }

    public void SwitchTab(int t) { AudioManager.instance?.PlayMenuOpen(); mainGamePanel.SetActive(t == 0); customerPanel.SetActive(t == 1); upgradePanel.SetActive(t == 2); }
    public bool CanUpgradeShop() { if (shopLevel == 1 && weapons.Length > 2 && weapons[2].currentTier >= weapons[2].maxTier) return true; if (shopLevel == 2 && weapons.Length > 5 && weapons[5].currentTier >= weapons[5].maxTier) return true; return false; }

    void UpdateShopBuffs()
    {
        if (shopLevel == 1) { sellPriceMultiplier = 1.0f; workerSpeedMultiplier = 1.0f; }
        else if (shopLevel == 2) { sellPriceMultiplier = 1.30f; workerSpeedMultiplier = 1.25f; if (shopBackgrounds.Length >= 2) backgroundImage.sprite = shopBackgrounds[1]; }
        else if (shopLevel == 3) { sellPriceMultiplier = 1.60f; workerSpeedMultiplier = 1.50f; if (shopBackgrounds.Length >= 3) backgroundImage.sprite = shopBackgrounds[2]; }
    }

    void UpdateUI()
    {
        if (globalResourcesText != null) globalResourcesText.text = $"Gold: {System.Math.Floor(gold)}  |  Stock: {craftedWeapons}  |  Clicks: {totalClicks}";
        if (playerGauge != null) playerGauge.value = (float)(currentPlayerGaugeValue / maxGauge);

        // [✨ ของใหม่] แก้ไขให้ตรงตามที่อาจารย์สั่ง: ซ่อนหลอดคนงานถ้ายังไม่จ้าง
        if (workerGauge != null)
        {
            bool hasWorker = (workerLevel > 0 || workerTier > 0);
            workerGauge.gameObject.SetActive(hasWorker);
            if (hasWorker) workerGauge.value = (float)(currentWorkerGaugeValue / maxGauge);
        }

        // [ส่วนที่เหลือเป็นของเดิมทั้งหมด ข้ามเพื่อความกระชับ]
        WeaponData curWp = weapons[currentWeaponIndex]; int wCat = (currentWeaponIndex / 3) + 1; int wR = currentWeaponIndex % 3; float crit = (currentWeaponIndex * 5 + curWp.currentTier) * 0.5f;
        if (weaponUpgradeButtonText != null) { if (CanUpgradeShop()) weaponUpgradeButtonText.text = $"<color=red>UPGRADE SHOP\nTO UNLOCK LV.{wCat + 1}</color>"; else weaponUpgradeButtonText.text = $"Weapon Level {wCat} ({wR}/3)\nCrit: {crit}% | Tier {curWp.currentTier}/5\nCost: {curWp.tierUpgradeCosts[Mathf.Min(curWp.currentTier, 4)]} G"; }
        if (playerUpgradeText != null) { int pL = (playerRound / 3) + 1; int pR = playerRound % 3; double pP = 10 + (playerRound * 10) + (playerTier * 2); if (playerRound >= 3 && shopLevel < 2 || playerRound >= 6 && shopLevel < 3) playerUpgradeText.text = $"<color=red>UPGRADE SHOP\nTO UNLOCK LV.{pL}</color>"; else playerUpgradeText.text = $"Clicker Level {pL} ({pR}/3)\nPower: +{pP} | Tier {playerTier}/5\nCost: {System.Math.Floor(playerBaseCost * Mathf.Pow(1.45f, (playerRound * 5 + playerTier)))} G"; }
        if (hireWorkerText != null) { int wL = (workerLevel / 3) + 1; int wRound = workerLevel % 3; double wS = (5 + (workerLevel * 5) + (workerTier * 2)); if (workerLevel >= 3 && shopLevel < 2 || workerLevel >= 6 && shopLevel < 3) hireWorkerText.text = $"<color=red>UPGRADE SHOP\nTO UNLOCK LV.{wL}</color>"; else hireWorkerText.text = $"Worker Level {wL} ({wRound}/3)\nSpeed: +{wS} | Tier {workerTier}/5\nCost: {System.Math.Floor(workerBaseCost * Mathf.Pow(1.5f, (workerLevel * 5 + workerTier)))} G"; }
        if (workerYieldUpgradeText != null) { if (workerLevel > 0 || workerTier > 0) workerYieldUpgradeText.text = $"Upgrade Worker Yield\nCurrent: +{workerYield} per Craft\nCost: {System.Math.Floor(workerYieldUpgradeCost)} G"; else workerYieldUpgradeText.text = "<color=red>LOCKED</color>\n(Hire Worker First)"; }
        if (shopUpgradeButtonText != null) { if (shopLevel == 1) shopUpgradeButtonText.text = CanUpgradeShop() ? $"Upgrade Shop Lv.2\nCost: {shopUpgradeCost_Lv2}" : "Shop Lv.1\n(Max 3 Weapons to Unlock)"; else if (shopLevel == 2) shopUpgradeButtonText.text = CanUpgradeShop() ? $"Upgrade Shop Lv.3\nCost: {shopUpgradeCost_Lv3}" : "Shop Lv.2\n(Max 6 Weapons to Unlock)"; else shopUpgradeButtonText.text = "Shop Max Level"; }
    }

    private void ManageOrders() { if (activeOrders.Count < maxOrders) { orderSpawnTimer += Time.deltaTime; if (orderSpawnTimer >= orderSpawnInterval) { orderSpawnTimer = 0f; GenerateOrder(); } } for (int i = activeOrders.Count - 1; i >= 0; i--) { CustomerOrder order = activeOrders[i]; order.timeLeft -= Time.deltaTime; if (order.timeLeft <= 0) { RemoveOrder(order); continue; } if (order.uiSlot != null) { order.uiSlot.timeText.text = Mathf.CeilToInt(order.timeLeft).ToString() + "s"; if (craftedWeapons >= order.reqAmount) { order.uiSlot.sellButton.interactable = true; order.uiSlot.infoText.color = Color.green; } else { order.uiSlot.sellButton.interactable = false; order.uiSlot.infoText.color = Color.white; } } } }

    // [แก้ไขเล็กน้อยเพื่อให้ UI อัปเดตทันทีตอนเกิด Order ใหม่]
    private void GenerateOrder() { if (orderPrefab == null || orderContainer == null) return; CustomerOrder newOrder = new CustomerOrder(); newOrder.isVip = Random.value <= 0.15f; WeaponData currentWp = weapons[currentWeaponIndex]; double basePrice = (20 + (currentWp.baseIncome * 12)) * shopLevel * sellPriceMultiplier; if (newOrder.isVip) { newOrder.reqAmount = Random.Range(10, 25); newOrder.reward = basePrice * newOrder.reqAmount * 3; newOrder.timeLeft = 60f; } else { newOrder.reqAmount = Random.Range(3, 10); newOrder.reward = basePrice * newOrder.reqAmount; newOrder.timeLeft = 40f; } GameObject obj = Instantiate(orderPrefab, orderContainer); newOrder.uiSlot = obj.GetComponent<OrderSlot>(); string vipTag = newOrder.isVip ? "<color=yellow>[VIP]</color> " : ""; newOrder.uiSlot.infoText.text = $"{vipTag}Need {newOrder.reqAmount}"; newOrder.uiSlot.rewardText.text = $"{System.Math.Floor(newOrder.reward)} G"; newOrder.uiSlot.sellButton.onClick.AddListener(() => SellOrder(newOrder)); newOrder.uiSlot.cancelButton.onClick.AddListener(() => CancelOrder(newOrder)); activeOrders.Add(newOrder); }

    public void SellOrder(CustomerOrder order) { if (craftedWeapons >= order.reqAmount) { craftedWeapons -= order.reqAmount; gold += order.reward; AudioManager.instance?.PlaySellSword(); SaveGame(); RemoveOrder(order); UpdateUI(); } }
    public void CancelOrder(CustomerOrder order) { RemoveOrder(order); }
    private void RemoveOrder(CustomerOrder order) { if (order.uiSlot != null) Destroy(order.uiSlot.gameObject); activeOrders.Remove(order); }

    // [✨ ของใหม่] แปลงพิกัดเพื่อให้ SpawnText ตรงกับทั่งบน Poco X6
    private void SpawnUISparks() { if (uiSparkPrefab != null && textSpawnPoint != null) { Vector3 screenPos = Camera.main.WorldToScreenPoint(textSpawnPoint.position); for (int i = 0; i < sparkAmount; i++) { GameObject spark = Instantiate(uiSparkPrefab, screenPos, Quaternion.identity, canvasTransform); spark.transform.localPosition += new Vector3(Random.Range(-30f, 30f), Random.Range(-30f, 30f), 0); } } }
    private void SpawnFloatingText(string msg, Color col, float off) { if (floatingTextPrefab != null && textSpawnPoint != null) { Vector3 screenPos = Camera.main.WorldToScreenPoint(textSpawnPoint.position); GameObject go = Instantiate(floatingTextPrefab, screenPos, Quaternion.identity, canvasTransform); go.transform.localPosition += new Vector3(Random.Range(-40f, 40f), off, 0); go.GetComponent<TextMeshProUGUI>().text = msg; go.GetComponent<TextMeshProUGUI>().color = col; } }

    public void BuyG18() { if (gold >= g18Cost) { gold -= g18Cost; isGameWon = true; SaveGame(); if (endGamePanel != null) endGamePanel.SetActive(true); UpdateUI(); } }
    void OnApplicationPause(bool isPaused) { if (isPaused) SaveGame(); }
    void OnApplicationQuit() { SaveGame(); }
}