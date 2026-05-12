using UnityEngine;
using UnityEngine.InputSystem;

public class Rotation : MonoBehaviour
{
    public GameObject currentCharacter;
    public float rotationSpeed = 0.2f;

    void Update()
    {
        // Kiểm tra xem có đang chạm màn hình (hoặc nhấn chuột) không
        if (Pointer.current != null && Pointer.current.press.isPressed)
        {
            // Lấy độ lệch (delta) khi di chuyển ngón tay/chuột
            Vector2 delta = Pointer.current.delta.ReadValue();

            if (currentCharacter != null)
            {
                // Xoay nhân vật quanh trục Y dựa trên độ lệch X
                currentCharacter.transform.Rotate(0, -delta.x * rotationSpeed, 0);
            }
        }
    }

    // Hàm này được CharacterSwitcher gọi để gán nhân vật đang hiện
    public void SetCurrentCharacter(GameObject target)
    {
        currentCharacter = target;
    }
}