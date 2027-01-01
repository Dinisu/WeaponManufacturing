using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>シーンの読み込み中も残るフェード画面で、移動中の二重操作を防ぐ。</summary>
public class SceneTransition : MonoBehaviour
{
    public const string MainScene = "SampleScene";
    public const string TitleScene = "TitleScene";
    private const float FadeSeconds = 0.3f; // 片道のフェード時間
    private static SceneTransition active; // 移動中だけ存在する画面
    private Image curtain; // 操作を遮る黒い画像

    /// <summary>ボタンの連打と未登録シーンへの移動を防止する。</summary>
    public static void Load(string destination)
    {
        if (active != null) return;
        if (!Application.CanStreamedLevelBeLoaded(destination))
        {
            Debug.LogError($"シーンが登録されていません: {destination}");
            return;
        }

        var overlay = new GameObject("Scene Fade", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(overlay);
        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        active = overlay.AddComponent<SceneTransition>();
        active.StartCoroutine(active.ChangeScene(destination));
    }

    /// <summary>暗転後に操作元を停止し、保存してからシーンを入れ替える。</summary>
    private IEnumerator ChangeScene(string destination)
    {
        var game = GameManager.Instance;
        game.Audio?.PlayEffect(GameAudioManager.Effect.Decision);
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = false;

        curtain = new GameObject("Fade", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var rect = curtain.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        curtain.color = Color.clear;
        yield return Fade(0f, 1f);

        if (destination == TitleScene)
        {
            // 返却後に旧画面のゲーム処理が再び素材を消費しないようにする。
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.GetComponent<Canvas>() != null)
                    root.SetActive(false);
            game.Saves.ReturnReservedItems();
            game.Audio?.SaveVolumes();
            game.Saves.Flush();
        }

        yield return SceneManager.LoadSceneAsync(destination, LoadSceneMode.Single);
        yield return Fade(1f, 0f);
        Destroy(gameObject);
    }

    /// <summary>ゲーム内の時間倍率に依存しないフェード。</summary>
    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < FadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            curtain.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, elapsed / FadeSeconds));
            yield return null;
        }
    }
}
