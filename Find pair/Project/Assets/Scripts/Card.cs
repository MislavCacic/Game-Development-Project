using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject front;   // dijete "Front" (slika lica)  -> ACTIVE kad je otvorena
    [SerializeField] private GameObject back;    // dijete "Back"  (poleđina)    -> ACTIVE kad je zatvorena
    [SerializeField] private Image frontImage;   // Image komponenta unutar Front-a
    [SerializeField] private Button button;      // Button na rootu

    [Header("State (read-only)")]
    public int PairId { get; private set; }
    public bool IsRevealed { get; private set; }
    public bool IsMatched  { get; private set; }

    private void Reset()
    {
        // Auto-popuni reference po imenima, da ne moraš ručno.
        if (button == null) button = GetComponent<Button>();
        if (front  == null) front  = transform.Find("Front")?.gameObject;
        if (back   == null) back   = transform.Find("Back")?.gameObject;
        if (frontImage == null && front != null) frontImage = front.GetComponent<Image>();
    }

    private void Awake()
    {
        Reset();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClicked);
        }
        HideImmediate();
    }

    public void Setup(Sprite faceSprite, int pairId)
    {
        PairId = pairId;
        if (frontImage != null) frontImage.sprite = faceSprite;
        IsMatched = false;
        HideImmediate();
    }

    public void OnClicked()
    {
        if (IsMatched || IsRevealed) return;
        GameManager.Instance?.OnCardClicked(this);
    }

    public void Reveal()
    {
        IsRevealed = true;
        if (front) front.SetActive(true);
        if (back)  back.SetActive(false);
    }

    public void Hide()
    {
        IsRevealed = false;
        if (front) front.SetActive(false);
        if (back)  back.SetActive(true);
    }

    public void HideImmediate() => Hide();

    public void LockMatch()
    {
        IsMatched = true;
        IsRevealed = true;
        if (button) button.interactable = false;
    }
}
