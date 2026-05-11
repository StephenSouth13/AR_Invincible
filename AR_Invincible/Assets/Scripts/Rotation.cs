using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 100f;
    private GameObject currentCharacter;

    // Hàm này để script Switcher gán nhân vật đang hiện vào
    public void SetCurrentCharacter(GameObject character) {
        currentCharacter = character;
    }

    void Update()
    {
        if (currentCharacter == null || !currentCharacter.activeSelf) return;

        // Auto rotate (Showcase mode)
        currentCharacter.transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Xoay bằng chuột (PC Debug)
        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            currentCharacter.transform.Rotate(0, -rotX, 0);
        }

        // Xoay bằng vuốt (Mobile)
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                float rot = touch.deltaPosition.x * rotationSpeed * 0.01f * Time.deltaTime;
                currentCharacter.transform.Rotate(0, -rot, 0);
            }
        }
    }
}