using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; // Thêm dòng này ở trên cùng

public class SnapScrolling : MonoBehaviour
{
    [Header("Setup")]
    public ScrollRect scrollRect;
    public RectTransform content;
    public HorizontalLayoutGroup layoutGroup;

    [Header("Settings")]
    public float snapSpeed = 10f; 
    public float scaleOffset = 0.3f; 

    private GameObject[] instPanels;
    private float[] panelsDistance;
    private int centerPanelID;

    void Start()
    {
        int childCount = content.childCount;
        instPanels = new GameObject[childCount];
        panelsDistance = new float[childCount];

        for (int i = 0; i < childCount; i++)
        {
            instPanels[i] = content.GetChild(i).gameObject;
        }
    }

    void Update()
    {
        // 1. Tính khoảng cách và hiệu ứng Scale
        for (int i = 0; i < instPanels.Length; i++)
        {
            panelsDistance[i] = Mathf.Abs(transform.position.x - instPanels[i].transform.position.x);
            float scale = Mathf.Max(1f, 1f + scaleOffset - (panelsDistance[i] / 500f));
            instPanels[i].transform.localScale = new Vector3(scale, scale, 1f);
        }

        float minDistance = Mathf.Min(panelsDistance);
        for (int i = 0; i < panelsDistance.Length; i++)
        {
            if (minDistance == panelsDistance[i]) centerPanelID = i;
        }

        // 2. Kiểm tra Input bằng Input System mới
        // Touchscreen.current != null dành cho Mobile, Mouse.current dành cho PC
        bool isPressed = false;
        if (Pointer.current != null)
        {
            isPressed = Pointer.current.press.isPressed;
        }

        // 3. Nếu không chạm màn hình thì Hít (Snap)
        if (!isPressed)
        {
            float targetX = -instPanels[centerPanelID].GetComponent<RectTransform>().anchoredPosition.x;
            Vector2 targetPos = new Vector2(targetX, content.anchoredPosition.y);
            content.anchoredPosition = Vector2.Lerp(content.anchoredPosition, targetPos, Time.deltaTime * snapSpeed);
            
            CharacterManager.SelectedCharacterIndex = centerPanelID;
        }
    }
}