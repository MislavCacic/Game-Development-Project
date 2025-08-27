using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class UIButtonFX : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Scale FX")]
    public float pressedScale = 0.92f;
    public float tweenTime = 0.08f;


    [Header("Optional color override (inače koristi Button -> Color Tint)")]
    public bool overrideColor = false;
    public Image targetImage;       
    public Color downColor = new Color(0.91f, 0.11f, 0.11f, 1f);

    Vector3 startScale;
    Coroutine tween;
    Color upColor;

    void Awake()
    {
        startScale = transform.localScale;

        if (!targetImage)
            targetImage = GetComponent<Image>();

        if (targetImage)
            upColor = targetImage.color;
    }

    public void OnPointerDown (PointerEventData e) => StartTween (startScale * pressedScale, true);
    public void OnPointerUp (PointerEventData e) => StartTween (startScale, false);
    public void OnPointerExit (PointerEventData e) => StartTween (startScale, false);

    void StartTween (Vector3 target, bool isDown)
    {
        if (tween != null)
            StopCoroutine(tween);

        tween = StartCoroutine(Tween(target, isDown));
    }

    IEnumerator Tween (Vector3 target, bool isDown)
    {
        Vector3 fromS = transform.localScale;
        Color fromC = targetImage ? targetImage.color : Color.white;
        Color toC = isDown ? downColor : upColor;

        float t = 0f;

        while (t < tweenTime)
        {
            t += Time.unscaledDeltaTime;

            float k = Mathf.Clamp01(t / tweenTime);
            float e = 1f - Mathf.Pow(1f - k, 3f);

            transform.localScale = Vector3.LerpUnclamped(fromS, target, e);

            if (overrideColor && targetImage)
                targetImage.color = Color.LerpUnclamped(fromC, toC, e);

            yield return null;
        }

        transform.localScale = target;

        if (overrideColor && targetImage)
            targetImage.color = toC;

        tween = null;
    }
}