using UnityEngine;
using UnityEngine.UI;

/// <summary>判定を持たないドット絵の表示。短い演出だけ寿命を持たせる。</summary>
public sealed class PixelEffect : MonoBehaviour
{
    private const float PixelScale = 2f;
    private Image image;
    private float duration;
    private float fadeIn;
    private float elapsed;

    public static Image Create(Sprite sprite, Transform parent)
    {
        var obj = new GameObject(sprite.name, typeof(RectTransform), typeof(Image));
        obj.layer = parent.gameObject.layer;
        var view = obj.GetComponent<Image>();
        view.raycastTarget = false;
        view.sprite = sprite;
        var rect = view.rectTransform;
        rect.SetParent(parent, false);
        rect.pivot = sprite.pivot / sprite.rect.size;
        rect.sizeDelta = sprite.rect.size * PixelScale;
        return view;
    }

    public static void Flash(Sprite sprite, Transform parent, Vector3 worldPoint, float seconds,
        bool mirror = false, float fadeInSeconds = 0f, int siblingIndex = -1, float iconSize = 0f)
    {
        if (!sprite || !parent || !parent.gameObject.activeInHierarchy) return;

        var view = Create(sprite, parent);
        var rect = view.rectTransform;
        if (iconSize > 0f)
        {
            rect.sizeDelta = Vector2.one * iconSize;
            rect.pivot = Vector2.one * 0.5f;
            view.preserveAspect = true;
        }
        rect.position = worldPoint;
        rect.anchoredPosition = Vector2Int.RoundToInt(rect.anchoredPosition);
        if (mirror) rect.localScale = new Vector3(-1f, 1f, 1f);
        if (siblingIndex >= 0) rect.SetSiblingIndex(siblingIndex);

        var flash = view.gameObject.AddComponent<PixelEffect>();
        flash.image = view;
        flash.duration = seconds;
        flash.fadeIn = fadeInSeconds;
        if (fadeInSeconds > 0f) view.canvasRenderer.SetAlpha(0f);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (elapsed >= duration)
        {
            Destroy(gameObject);
            return;
        }

        float peak = fadeIn > 0f ? fadeIn : duration * 0.4f;
        float alpha = elapsed < fadeIn ? elapsed / fadeIn :
            Mathf.InverseLerp(duration, peak, elapsed);
        image.canvasRenderer.SetAlpha(alpha);
    }

    private void OnDisable()
    {
        // メニューの再表示時に途中の閃光を残さない。
        if (!gameObject.activeInHierarchy && elapsed < duration) Destroy(gameObject);
    }
}
