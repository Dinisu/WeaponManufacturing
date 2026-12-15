using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AudioSettingsPanel : MonoBehaviour
{
    [Header("音量スライダーと表示")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;
    [SerializeField] private TMP_Text bgmValue;
    [SerializeField] private TMP_Text seValue;
    [SerializeField] private Button settingsButton;

    /// <summary>現在の音量を表示し、背後の画面の状態を保ったままパネルを開く。</summary>
    public void Open()
    {
        var audio = GameManager.Instance?.Audio;
        if (audio == null || gameObject.activeSelf)
            return;

        int bgmPercent = Mathf.RoundToInt(audio.BgmVolume * 100f);
        int sePercent = Mathf.RoundToInt(audio.SeVolume * 100f);
        // 初期表示では変更イベントを発火させず、保存済みの値を読み取るだけにする。
        bgmSlider.SetValueWithoutNotify(bgmPercent);
        seSlider.SetValueWithoutNotify(sePercent);
        bgmValue.text = $"{bgmPercent}%";
        seValue.text = $"{sePercent}%";

        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(bgmSlider.gameObject);
    }

    /// <summary>操作で変更した値を確定して元の画面へ戻る。</summary>
    public void Close()
    {
        GameManager.Instance?.Audio?.SaveVolumes();
        gameObject.SetActive(false);
        if (settingsButton != null && settingsButton.isActiveAndEnabled)
            EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
    }

    public void SetBgmPercent(float percent)
    {
        int value = Mathf.Clamp(Mathf.RoundToInt(percent), 0, 100);
        GameManager.Instance?.Audio?.SetBgmVolume(value / 100f);
        bgmValue.text = $"{value}%";
    }

    public void SetSePercent(float percent)
    {
        int value = Mathf.Clamp(Mathf.RoundToInt(percent), 0, 100);
        GameManager.Instance?.Audio?.SetSeVolume(value / 100f);
        seValue.text = $"{value}%";
    }

    /// <summary>現在の効果音量で共通の決定音を鳴らす。</summary>
    public void PreviewSe()
    {
        GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.Decision);
    }
}
