using UnityEngine;

public class CharacterSwitcher : MonoBehaviour
{
    [Header("Danh sách nhân vật")]
    public GameObject[] characters; // Kéo Mark, Conquest, Immortal vào đây theo đúng thứ tự 0, 1, 2

    void Start()
    {
        // Khi vừa vào Scene AR, tự động lấy số Index từ CharacterManager để hiện nhân vật
        ShowCharacter(CharacterManager.SelectedCharacterIndex);
    }

    public void ShowCharacter(int index)
    {
        // Tắt hết tất cả trước
        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null)
                characters[i].SetActive(false);
        }

        // Bật đúng thằng được chọn
        if (index >= 0 && index < characters.Length)
        {
            characters[index].SetActive(true);
            // Gán nhân vật đang hiện vào script Rotation để xoay
            if (GetComponent<Rotation>() != null) {
                GetComponent<Rotation>().SetCurrentCharacter(characters[index]);
            }
        }
    }
}