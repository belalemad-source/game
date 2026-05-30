// MainMenuManager.cs
// ده الـ Script بتاع شاشة البداية

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // زرار "العب دلوقتي"
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // زرار "كيف تلعب"
    public void ShowHowToPlay()
    {
        // ممكن تعمل Panel وتظهره هنا
        Debug.Log("كيف تلعب: شوف الكلمة العربية واختار الترجمة الفرنسية الصح!");
    }

    // زرار "خروج"
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("تم الخروج من اللعبة");
    }
}
