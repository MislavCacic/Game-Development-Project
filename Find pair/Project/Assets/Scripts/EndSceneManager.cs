using UnityEngine;
using TMPro;

public class EndSceneManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeText;

    [Header("Nav (opcijsko uveži u Inspectoru)")]
    [SerializeField] private SceneLoader sceneLoader;

    private void Awake()
    {
        // Fallback samo ako nisi uvezao u Inspectoru
#if UNITY_2023_1_OR_NEWER
        if (sceneLoader == null) sceneLoader = FindFirstObjectByType<SceneLoader>();
#else
        if (sceneLoader == null) sceneLoader = FindObjectOfType<SceneLoader>();
#endif
    }

    private void Start()
    {
        if (scoreText)
        {
            int moves = GameResult.Moves;
            int t = GameResult.TimeSeconds;
            scoreText.text = $"Score: {moves}";
        }

        if (timeText)
        {
            int t = GameResult.TimeSeconds;
            int minutes = t / 60;
            int seconds = t % 60;
            timeText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }

    // (Ako želiš gumbe ovdje:)
    public void OnHome()  => sceneLoader?.LoadHome();
    public void OnReplay()=> sceneLoader?.LoadGame();
}
