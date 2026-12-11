using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Title screen: click or Space starts the game, Esc quits (only in a built game, not in the editor).
public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            SceneManager.LoadScene("Game");
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Application.Quit();
    }
}
