using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 100f; // ความเร็วตอนลอยขึ้น (UI ต้องใช้เลขเยอะหน่อย)
    public float fadeSpeed = 1.5f; // ความเร็วตอนจางหาย
    public float destroyTime = 1.5f; // เวลาที่จะทำลายตัวเองทิ้ง (วินาที)

    private TextMeshProUGUI textMesh;
    private Color textColor;

    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        if (textMesh != null)
        {
            textColor = textMesh.color;
        }

        // สั่งทำลายตัวเองอัตโนมัติเมื่อหมดเวลา จะได้ไม่เป็นขยะเต็มฉาก
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        if (textMesh != null)
        {
            // ลอยขึ้นข้างบน
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;

            // ค่อยๆ จางหายไป (ลดค่า Alpha)
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;
        }
    }
}