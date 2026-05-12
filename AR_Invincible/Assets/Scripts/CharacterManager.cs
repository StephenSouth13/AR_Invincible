//D:\VTC_Academy\AR\AR_Invincible\AR_Invincible\Assets\Scripts\CharacterManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterManager : MonoBehaviour
{
    // Biến static để lưu lựa chọn xuyên suốt các Scene mà không bị mất
    public static int SelectedCharacterIndex = 0; 

    public void SelectCharacterAndPlay(int index)
    {
        SelectedCharacterIndex = index;
        // Chuyển sang Scene tên là "Planet" (đảm bảo tên này khớp với tên Scene AR của ông)
        SceneManager.LoadScene("Planet");
    }
    public void BackToHome() {
    UnityEngine.SceneManagement.SceneManager.LoadScene("HomeScreen");
}
}