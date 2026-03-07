using UnityEngine;
using UnityEngine.UI;

public class UISpark : MonoBehaviour
{
    public float minSpeed = 200f; // ความเร็วพุ่งต่ำสุด
    public float maxSpeed = 500f; // ความเร็วพุ่งสูงสุด
    public float fadeSpeed = 2f;  // ความเร็วตอนจาง
    public float destroyTime = 1f; // เวลาอยู่บนจอ

    private Vector3 moveDir;
    private float currentSpeed;
    private Image sparkImage;
    private Color sparkColor;

    void Start()
    {
        sparkImage = GetComponent<Image>();
        if (sparkImage != null) sparkColor = sparkImage.color;

        // สุ่มทิศทางกระจายออกรอบๆ 360 องศา
        float angle = Random.Range(0f, 360f);
        float rad = angle * Mathf.Deg2Rad;
        moveDir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0).normalized;

        // สุ่มความเร็ว
        currentSpeed = Random.Range(minSpeed, maxSpeed);

        // ตั้งเวลาลบตัวเอง
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        // พุ่งไปในทิศทางที่สุ่มไว้
        transform.position += moveDir * currentSpeed * Time.deltaTime;

        // ค่อยๆ หนืดและช้าลง (แรงเสียดทาน)
        currentSpeed = Mathf.Lerp(currentSpeed, 0, Time.deltaTime * 5f);

        // ค่อยๆ จางหายไป
        if (sparkImage != null)
        {
            sparkColor.a -= fadeSpeed * Time.deltaTime;
            sparkImage.color = sparkColor;
        }
    }
}