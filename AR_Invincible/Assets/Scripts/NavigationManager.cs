using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có dòng này

public class NavigationManager : MonoBehaviour
{
    public void GoBackToHome()
    {
        // Thay "HomeScreen" bằng đúng tên Scene chọn nhân vật của ông
        SceneManager.LoadScene("HomeScreen");
    }
}