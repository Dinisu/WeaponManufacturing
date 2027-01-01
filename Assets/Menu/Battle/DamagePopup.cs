using DG.Tweening;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float moveY = 60f;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Ease ease = Ease.OutQuad;

    private RectTransform damageTextRect;
    private Vector2 initialAnchoredPosition;
    private RectTransform dropList;
    private Sequence sequence;

    private void Awake()
    {
        if (damageText == null)
        {
            Debug.LogWarning($"[DamagePopup] damageText が設定されていません: {name}");
            return;
        }

        damageTextRect = damageText.rectTransform;
        initialAnchoredPosition = damageTextRect.anchoredPosition;
        damageText.alpha = 0f;
        damageText.gameObject.SetActive(false);
    }

    // 敵画像の上端に合わせる。プレイヤー側はPrefabの初期位置を維持。
    public void AlignAbove(RectTransform visual, RectTransform dropArea)
    {
        if (damageTextRect == null)
            return;

        const float gap = 12f;
        initialAnchoredPosition = new Vector2(visual.localPosition.x,
            visual.localPosition.y + visual.rect.yMax + gap - damageTextRect.rect.yMin);
        dropList = dropArea;
    }

    private void AvoidDropList()
    {
        if (dropList == null || dropList.childCount == 0 || !dropList.gameObject.activeInHierarchy)
            return;

        // ボスが画面左端に近づいた時は、上昇中の数字もドロップ欄の右へ逃がす。
        var corner = dropList.TransformPoint(new Vector3(dropList.rect.xMax, dropList.rect.yMin));
        var edge = transform.InverseTransformPoint(corner);
        if (initialAnchoredPosition.y + moveY + damageTextRect.rect.yMax <= edge.y)
            return;

        var position = damageTextRect.anchoredPosition;
        position.x = Mathf.Max(initialAnchoredPosition.x, edge.x + 8f + damageText.preferredWidth * 0.5f);
        damageTextRect.anchoredPosition = position;
    }

    public void ShowDamage(int amount)
    {
        if (damageText == null)
            return;

        if (sequence != null && sequence.IsActive())
        {
            sequence.Kill();
        }

        damageText.text = amount.ToString();
        damageText.alpha = 1f;
        damageText.gameObject.SetActive(true);

        if (damageTextRect != null)
        {
            damageTextRect.anchoredPosition = initialAnchoredPosition;
        }

        sequence = DOTween.Sequence();
        if (damageTextRect != null)
        {
            sequence.Append(damageTextRect.DOAnchorPosY(initialAnchoredPosition.y + moveY, duration).SetEase(ease));
        }
        sequence.Join(damageText.DOFade(0f, duration));
        if (dropList != null)
        {
            AvoidDropList();
            sequence.OnUpdate(AvoidDropList);
        }
        sequence.OnComplete(() =>
        {
            if (damageText != null)
            {
                damageText.gameObject.SetActive(false);
            }
        });
    }

    private void OnDisable()
    {
        if (sequence != null && sequence.IsActive())
        {
            sequence.Kill();
        }
    }
}
