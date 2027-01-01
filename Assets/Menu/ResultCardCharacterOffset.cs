using UnityEngine;

/// <summary>結果カードが表示されている間だけ、立ち絵を左に寄せる。</summary>
[DisallowMultipleComponent]
public sealed class ResultCardCharacterOffset : MonoBehaviour
{
    [SerializeField] private RectTransform character;
    [SerializeField, Min(0)] private float leftOffset;

    private Vector2 normalPosition;

    private void OnEnable()
    {
        if (character == null) return;

        normalPosition = character.anchoredPosition;
        character.anchoredPosition = normalPosition + Vector2.left * leftOffset;
    }

    private void OnDisable()
    {
        if (character != null)
            character.anchoredPosition = normalPosition;
    }
}
