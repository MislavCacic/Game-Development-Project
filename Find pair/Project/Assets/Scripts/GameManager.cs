using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Refs")]
    [SerializeField] private Transform cardsParent;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI scoreText;


    [Header("Faces (10 unikatnih spriteova za parove)")]
    [SerializeField] private List<Sprite> faceSprites = new List<Sprite>();


    [Header("Settings")]
    [SerializeField] private float hideDelay = 0.8f;
    [SerializeField] private AudioClip winSound;


    private readonly List<Card> cards = new List<Card>();
    private Card first, second;
    private bool inputLocked;
    private int moves;
    private int matchedPairs;
    private bool timerRunning;
    private int pairsTarget;
    private bool isCountdown;
    private int timeLimitSec;
    private float time;
    private float elapsed;

    private void Awake ()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); return;
        }

        Instance = this;

        //UČITAVANJE GAME MODA
        (pairsTarget, isCountdown, timeLimitSec) = GameModeConfig.Get();
    }

    private void Start ()
    {
        cards.Clear();

        if (cardsParent == null)
            cardsParent = GameObject.Find("Cards")?.transform;
            
        if (cardsParent != null)
            cards.AddRange(cardsParent.GetComponentsInChildren<Card>(true));

        var deck = BuildShuffledDeck(pairsTarget);

        int needed = pairsTarget * 2;

        for (int i = 0; i < cards.Count; i++)
        {
            bool shouldBeActive = i < needed;

            cards[i].gameObject.SetActive(shouldBeActive);

            if (!shouldBeActive)
                continue;

            Sprite face = deck[i].sprite;

            int pid = deck[i].pairId;

            cards[i].Setup(face, pid);
        }

        //RESET UI I TIMERA
        moves = 0;
        matchedPairs = 0;
        timerRunning = false;
        elapsed = 0f;
        time = isCountdown ? timeLimitSec : 0f;

        UpdateUI();
    }

    private void Update ()
    {
        if (!timerRunning)
            return;

        if (isCountdown)
        {
            elapsed += Time.deltaTime;
            time -= Time.deltaTime;

            if (time <= 0f)
            {
                time = 0f;
                timerRunning = false;

                EndGame(win: false);
                
                return;
            }
        }
        else
        {
            time += Time.deltaTime;
        }

        UpdateUI();
    }

    private void UpdateUI ()
    {
        if (scoreText)
            scoreText.text = $"Score: {moves}";

        if (timerText)
        {
            int t = Mathf.FloorToInt(time);
            int minutes = t / 60;
            int seconds = t % 60;

            timerText.text = $"Timer : {minutes:00}:{seconds:00}";
        }
    }

    //CARD CLICK
    public void OnCardClicked (Card card)
    {
        if (inputLocked)
            return;

        if (!timerRunning) 
            timerRunning = true;

        if (first == null)
        {
            first = card;
            first.Reveal();

            return;
        }

        if (card == first) return; // isti klik

        if (second == null)
        {
            second = card;
            second.Reveal();

            // potez
            moves++;
            UpdateUI();

            // provjera para
            if (first.PairId == second.PairId)
            {
                first.LockMatch();
                second.LockMatch();

                matchedPairs++;

                first = null;
                second = null;

                if (matchedPairs >= pairsTarget)
                {
                    timerRunning = false;
                    EndGame(win: true);
                }
            }
            else
            {
                StartCoroutine(HideBothAfterDelay());

                first.MissFeedback();
                second.MissFeedback();
            }
        }
    }

    private IEnumerator HideBothAfterDelay ()
    {
        inputLocked = true;
        yield return new WaitForSeconds(hideDelay);

        if (first != null) first.Hide();
        if (second != null) second.Hide();

        first = null;
        second = null;
        inputLocked = false;
    }

    private void EndGame (bool win)
    {
        int timeForSave = isCountdown
            ? Mathf.FloorToInt(elapsed)          
            : Mathf.FloorToInt(time);            

        GameResult.Moves = moves;
        GameResult.TimeSeconds = timeForSave;

        Leaderboard.AddResult(GameResult.Moves, GameResult.TimeSeconds);

        if (win && winSound != null)
        {
            var go = new GameObject("WinSFX");
            DontDestroyOnLoad(go);

            var src = go.AddComponent<AudioSource>();
            src.spatialBlend = 0f;
            src.playOnAwake = false;
            src.volume = 1f;
            src.PlayOneShot(winSound);

            Destroy(go, winSound.length);
        }

        SceneManager.LoadScene("EndScene");
    }

    private struct CardFace { public Sprite sprite; public int pairId; }

    private List<CardFace> BuildShuffledDeck(int pairs)
    {
        var pool = new List<Sprite>(faceSprites);

        if (pool.Count > pairs)
        {
            Shuffle(pool);
            pool = pool.GetRange(0, pairs);
        }

        var deck = new List<CardFace>(pairs * 2);

        for (int i = 0; i < pairs; i++)
        {
            var s = pool[i];
            deck.Add(new CardFace { sprite = s, pairId = i });
            deck.Add(new CardFace { sprite = s, pairId = i });
        }

        Shuffle(deck);

        return deck;
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = Random.Range(i, list.Count);

            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}