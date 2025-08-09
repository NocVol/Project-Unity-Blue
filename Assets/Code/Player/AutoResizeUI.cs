using UnityEngine;
using UnityEngine.UI;

public class UIAnchorTopLeft : MonoBehaviour
{
    public Canvas canvas;

    void Start()
    {
        // ตั้งค่า Canvas Scaler ให้ปรับตามหน้าจอ
        CanvasScaler canvasScaler = canvas.GetComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);
        canvasScaler.matchWidthOrHeight = 0.5f;  // ปรับขนาดทั้งความกว้างและสูง

        // ตั้งค่า UI ให้ยึดที่มุมซ้ายบน
        RectTransform rectTransform = GetComponent<RectTransform>();

        // ตั้งค่า Anchor และ Pivot ที่มุมซ้ายบน
        rectTransform.anchorMin = new Vector2(0, 1);  // Anchor ที่มุมซ้ายบน
        rectTransform.anchorMax = new Vector2(0, 1);  // Anchor ที่มุมซ้ายบน
        rectTransform.pivot = new Vector2(0, 1);      // Pivot ที่มุมซ้ายบน

        // ปรับตำแหน่งเล็กน้อยให้ห่างจากมุมซ้ายบน
        rectTransform.anchoredPosition = new Vector2(10, -10); // ตัวเลขปรับได้ตามที่ต้องการ
    }
}
