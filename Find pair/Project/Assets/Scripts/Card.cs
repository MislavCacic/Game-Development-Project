using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class Card : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;
    [SerializeField] private Image frontImage;
    [SerializeField] private Button button;


    [Header("FX")]
    [SerializeField] private float flipDuration = 0.25f;
    [SerializeField] private AnimationCurve flipCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private float matchPunch = 1.1f;
    [SerializeField] private float matchPunchTime = 0.12f;
    [SerializeField] private float missShake = 12f;
    [SerializeField] private float missShakeTime = 0.15f;

    public int PairId { get; private set; }
    public bool IsRevealed { get; private set; }
    public bool IsMatched { get; private set; }

    void Awake ()
    {
        if (!button)
            button = GetComponent<Button>();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClicked);

        HideImmediate();
    }

    public void Setup (Sprite faceSprite, int pairId)
    {
        PairId = pairId;
        IsMatched = false;

        if (frontImage)
            frontImage.sprite = faceSprite;

        HideImmediate();
    }

    void HideImmediate ()
    {
        IsRevealed = false;

        if (front)
            front.SetActive(false);

        if (back)
            back.SetActive(true);

        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
    }

    public void Reveal ()
    {
        if (!IsRevealed && !IsMatched)
            StartCoroutine(Flip(true));
    }

    public void Hide ()
    {
        if (IsRevealed && !IsMatched)
            StartCoroutine(Flip(false));
    }

    public void LockMatch ()
    {
        IsMatched = true;

        StartCoroutine(MatchPunch());

        button.interactable = false;
    }

    public void MissFeedback ()
    {
        if (!IsMatched)
            StartCoroutine(MissShake());
    }

    IEnumerator Flip (bool showFront)
    {
        IsRevealed = showFront;

        float half = flipDuration * 0.5f;
        float t = 0f;

        while (t < half)
        {
            t += Time.deltaTime;

            float k = flipCurve.Evaluate(t / half);
            Vector3 s = transform.localScale;

            s.x = Mathf.Lerp(1f, 0f, k);
            transform.localScale = s;

            yield return null;
        }

        if (front)
            front.SetActive(showFront);

        if (back)
            back.SetActive(!showFront);

        t = 0f;

        while (t < half)
        {
            t += Time.deltaTime;

            float k = flipCurve.Evaluate(t / half);
            Vector3 s = transform.localScale;

            s.x = Mathf.Lerp(0f, 1f, k);
            transform.localScale = s;

            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    IEnumerator MatchPunch ()
    {
        float t = 0f;

        while (t < matchPunchTime)
        {
            t += Time.deltaTime;

            float k = t / matchPunchTime;
            float scale = Mathf.Lerp(1f, matchPunch, Mathf.Sin(k * Mathf.PI));

            transform.localScale = Vector3.one * scale;

            yield return null;
        }
        
        transform.localScale = Vector3.one;
    }

    IEnumerator MissShake ()
    {
        float t = 0f;

        while (t < missShakeTime)
        {
            t += Time.deltaTime;

            float p = Mathf.Sin(t * 50f);
            float z = p * missShake * (1f - t / missShakeTime);

            transform.localRotation = Quaternion.Euler(0, 0, z);

            yield return null;
        }

        transform.localRotation = Quaternion.identity;
    }

    void OnClicked ()
    {
        if (IsMatched || IsRevealed) return;

        GameManager.Instance.OnCardClicked(this);
    }
}