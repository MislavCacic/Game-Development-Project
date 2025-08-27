using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    public void PlayNoTimer ()
    {
        GameModeConfig.Selected = GameMode.NoTimer;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayClassic ()
    {
        GameModeConfig.Selected = GameMode.Classic;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayHardcore ()
    {
        GameModeConfig.Selected = GameMode.Hardcore;
        SceneManager.LoadScene("GameScene");
    }
}