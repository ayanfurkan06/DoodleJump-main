using UnityEngine;

public class SafeArea : MonoBehaviour
{
    void Update()
    {
        Rect area = Screen.safeArea;
        RectTransform rt = GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
        rt.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
    }
}