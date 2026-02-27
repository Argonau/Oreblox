using UnityEngine;
using UnityEngine.SceneManagement; // จำเป็นต้องใช้เพื่อสลับหน้า Scene

public class MainMenuManager : MonoBehaviour
{
    // ฟังก์ชันสำหรับปุ่มเริ่มเกม
    public void StartGame()
    {
        // โหลดหน้าเกมหลักของเรา (ชื่อต้องตรงกับไฟล์ Scene ในโฟลเดอร์)
        SceneManager.LoadScene("GameScene");
    }

    // ฟังก์ชันสำหรับปุ่มออกเกม
    public void QuitGame()
    {
        Application.Quit(); // สั่งปิดแอป
        Debug.Log("ปิดเกมแล้ว!"); // แสดงข้อความใน Unity (เพราะในโปรแกรม Unity ปุ่ม Quit จะไม่ทำงานให้เห็นชัดๆ)
    }
}