using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Refs")]
    [SerializeField] private Transform cardsParent;       // tvoj "Cards" GameObject (container)
    [SerializeField] private TextMeshProUGUI timerText;   // "Timer : 00:00"
    [SerializeField] private TextMeshProUGUI scoreText;   // "Score: xxxx"

    [Header("Faces (10 unikatnih spriteova za parove)")]
    [SerializeField] private List<Sprite> faceSprites = new List<Sprite>(); // drag & drop 10 različitih

    [Header("Settings")]
    [SerializeField] private float hideDelay = 0.8f;  // koliko čekati prije skrivanja kad nije par

    private List<Card> cards = new List<Card>();
    private Card first, second;
    private bool inputLocked;
    private int moves;              // broj okretanja u pokušajima (svaka 2 klika = 1 move)
    private int matchedPairs;       // broj pogođenih parova
    private float time;             // vrijeme u sekundama
    private bool timerRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // pokupi sve karte iz containera
        cards.Clear();
        if (cardsParent == null)
            cardsParent = GameObject.Find("Cards")?.transform;

        if (cardsParent != null)
            cards.AddRange(cardsParent.GetComponentsInChildren<Card>(true));

        // minimalna provjera
        int pairsNeeded = cards.Count / 2;
        if (faceSprites.Count < pairsNeeded)
        {
            Debug.LogError($"Nedovoljno faceSprites! Treba {pairsNeeded}, a ima {faceSprites.Count}.");
        }

        // složi deck parova i nasumično rasporedi
        var deck = BuildShuffledDeck(pairsNeeded);
        for (int i = 0; i < cards.Count; i++)
        {
            Sprite face = deck[i].sprite;
            int    pid  = deck[i].pairId;
            cards[i].Setup(face, pid);
        }

        // reset UI
        moves = 0;
        matchedPairs = 0;
        timerRunning = false;
        time = 0f;
        UpdateUI();
    }

    private void Update()
    {
        if (timerRunning)
        {
            time += Time.deltaTime;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        // Score prikaz – ovdje koristimo broj poteza (moves). Možeš promijeniti po želji.
        if (scoreText) scoreText.text = $"Score: {moves}";
        if (timerText)
        {
            int t = Mathf.FloorToInt(time);
            int minutes = t / 60;
            int seconds = t % 60;
            timerText.text = $"Timer : {minutes:00}:{seconds:00}";
        }
    }

    // poziva Card kad je kliknuta
    public void OnCardClicked(Card card)
    {
        if (inputLocked) return;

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

            // imamo dvije -> to je jedan potez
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

                // win?
                if (matchedPairs >= cards.Count / 2)
                {
                    timerRunning = false;
                    SaveResultAndEnd();
                }
            }
            else
            {
                // nisu par -> sakrij nakon kratkog delay-a
                StartCoroutine(HideBothAfterDelay());
            }
        }
    }

    private IEnumerator HideBothAfterDelay()
    {
        inputLocked = true;
        yield return new WaitForSeconds(hideDelay);

        if (first != null)  first.Hide();
        if (second != null) second.Hide();

        first = null;
        second = null;
        inputLocked = false;
    }

    private void SaveResultAndEnd()
    {
        // Spremi rezultat za EndScene
        GameResult.Moves = moves;
        GameResult.TimeSeconds = Mathf.FloorToInt(time);

        // Možeš dodati i “bolji score = manje poteza + manje vremena” po želji
        SceneManager.LoadScene("EndScene");
    }

    // --- helperi ---
    private struct CardFace { public Sprite sprite; public int pairId; }

    private List<CardFace> BuildShuffledDeck(int pairs)
    {
        // uzmi prvih 'pairs' spriteova (ili nasumično iz liste), dupliciraj, pa shuffle
        var pool = new List<Sprite>(faceSprites);

        // Ako ima više od potrebnog, nasumično odaberemo 'pairs'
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
