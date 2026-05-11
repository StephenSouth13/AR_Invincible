using UnityEngine;
using UnityEngine.UI;

public class SnapScrolling : MonoBehaviour
{
    [Header("Setup")]
    public ScrollRect scrollRect;
    public RectTransform content;
    public HorizontalLayoutGroup layoutGroup;

    [Header("Settings")]
    public float snapSpeed = 10f; // Tốc độ hít
    public float scaleOffset = 0.3f; // Độ phóng to nhân vật ở giữa (0.3 = 130%)

    private GameObject[] instPanels;
    private float[] panelsDistance;
    private int centerPanelID;
    private bool isSnapping = false;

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
        // 1. Tính toán khoảng cách từ các nhân vật đến tâm Viewport
        for (int i = 0; i < instPanels.Length; i++)
        {
            panelsDistance[i] = Mathf.Abs(transform.position.x - instPanels[i].transform.position.x);
            
            // Hiệu ứng phóng to thằng ở giữa (Scale)
            float scale = Mathf.Max(1f, 1f + scaleOffset - (panelsDistance[i] / 500f));
            instPanels[i].transform.localScale = new Vector3(scale, scale, 1f);
        }

        // 2. Tìm thằng gần tâm nhất
        float minDistance = Mathf.Min(panelsDistance);
        for (int i = 0; i < panelsDistance.Length; i++)
        {
            if (minDistance == panelsDistance[i]) centerPanelID = i;
        }

        // 3. Nếu buông tay thì tự động hít (Snap)
        if (!Input.GetMouseButton(0))
        {
            float targetX = -instPanels[centerPanelID].GetComponent<RectTransform>().anchoredPosition.x;
            Vector2 targetPos = new Vector2(targetX, content.anchoredPosition.y);
            content.anchoredPosition = Vector2.Lerp(content.anchoredPosition, targetPos, Time.deltaTime * snapSpeed);
            
            // Lưu lại ID nhân vật đã chọn để sang Scene AR gọi ra
            CharacterManager.SelectedCharacterIndex = centerPanelID;
        }
    }
}