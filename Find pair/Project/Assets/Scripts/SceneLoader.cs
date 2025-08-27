using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadHome () => SceneManager.LoadScene ("HomeScene");
    public void LoadGame () => SceneManager.LoadScene ("GameScene");
    public void LoadEnd ()  => SceneManager.LoadScene ("EndScene");
    public void Reload ()   => SceneManager.LoadScene (SceneManager.GetActiveScene().buildIndex);
    public void QuitApp ()  => Application.Quit();
}