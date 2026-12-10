using UnityEngine;
using UnityEngine.SceneManagement;

// Экран победы: на кнопку "Back to menu" вешаем BackToMenu() через On Click.
public class WinMenu : MonoBehaviour
{
    public void BackToMenu()
    {
        JuiceClock.ResetScene();
        GameScenes.Load(SceneNames.MainMenu);
    }
}
