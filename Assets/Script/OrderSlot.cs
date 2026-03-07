using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderSlot : MonoBehaviour
{
    public TextMeshProUGUI infoText;   // บอกจำนวนที่ต้องการ "Need: 5"
    public TextMeshProUGUI rewardText; // บอกเงินรางวัล "Reward: 500 G"
    public TextMeshProUGUI timeText;   // บอกเวลาที่เหลือ "30s"
    public Button sellButton;          // ปุ่มขาย
    public Button cancelButton;        // ปุ่มยกเลิก (กากบาท)
}