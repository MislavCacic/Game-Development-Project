using UnityEngine;
using TMPro;

public class EndSceneManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI leaderboardText;


    [Header("Nav (opcija – uveži u Inspectoru)")]
    [SerializeField] private SceneLoader sceneLoader;

    private void Awake ()
    {
        #if UNITY_2023_1_OR_NEWER
                if (sceneLoader == null) sceneLoader = FindFirstObjectByType<SceneLoader>();
        #else
                if (sceneLoader == null) sceneLoader = FindObjectOfType<SceneLoader>();
        #endif
    }

    private void Start()
    {
        int moves = GameResult.Moves;
        int t = GameResult.TimeSeconds;

        if (scoreText)
            scoreText.text = $"Score: {moves}";
            
        if (timeText)
           timeText.text = $"Time: {t / 60:00}:{t % 60:00}";

        if (leaderboardText)
        {
            var top = Leaderboard.GetTop(5);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("Leaderboard:");

            for (int i = 0; i < top.Count; i++)
            {
                var (m, s, mode) = top[i];
                sb.AppendLine($"{i + 1}. {m,3}  |  {s / 60:00}:{s % 60:00}  |  {mode}");
            }

            leaderboardText.text = sb.ToString();
        }
    }

    public void OnHome()   => sceneLoader?.LoadHome();
    public void OnReplay() => sceneLoader?.LoadGame();
}