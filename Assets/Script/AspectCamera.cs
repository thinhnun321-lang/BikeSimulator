using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FixedAspect4460x1040 : MonoBehaviour
{
    // 4460 / 1040 ≈ 4.28846
    public float targetAspect = 4460f / 1040f;

    void Start()
    {
        ApplyAspect();
    }

    void ApplyAspect()
    {
        Camera cam = GetComponent<Camera>();

        float screenAspect = (float)Screen.width / Screen.height;
        float scaleHeight = screenAspect / targetAspect;

        if (scaleHeight < 1f)
        {
            // Màn hình HẸP hơn game → viền đen trên & dưới
            Rect rect = cam.rect;
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) / 2f;
            cam.rect = rect;
        }
        else
        {
            // Màn hình RỘNG hơn game → viền đen trái & phải
            float scaleWidth = 1f / scaleHeight;

            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0f;
            cam.rect = rect;
        }
    }
}