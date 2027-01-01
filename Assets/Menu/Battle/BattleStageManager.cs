using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>有効なステージの順番と、戦闘画面内の暗転・背景差し替えを管理する。</summary>
public class BattleStageManager : MonoBehaviour
{
    [Header("ステージ移行演出")]
    [SerializeField] private CanvasGroup curtain; // 戦闘領域を覆う暗転パネル
    [SerializeField] private TMP_Text stageTitle; // 番号とステージ名
    private const float FadeSeconds = 0.5f; // 片道の暗転時間
    private const float DisplaySeconds = 1.5f; // 完全に暗転している時間

    private readonly List<BattleStageData> stages = new(); // 未完成のデータを除いた進行順
    private Panel[] backgrounds, grounds; // 起動時に取得するスクロールパネル
    private int currentStageIndex; // 現在のステージ番号（0始まり）
    private float elapsed; // 演出の経過時間
    private bool switched; // 暗転中の重複切り替え防止

    public BattleStageData Current => stages.Count == 0 ? null : stages[currentStageIndex];
    public bool IsTransitioning { get; private set; } // 演出中だけ戦闘を停止する

    /// <summary>先頭は開始・死亡時に戻る森。森が使えなければ従来の戦闘を続ける。</summary>
    public void Initialize(List<BattleStageData> list, Transform[] backgroundPanels, Transform[] groundPanels)
    {
        if (!curtain || !stageTitle || list == null || list.Count == 0)
        {
            Debug.LogWarning("ステージリストか演出UIが未設定のため、従来の森を使用します。", this);
            return;
        }

        backgrounds = CachePanels(backgroundPanels);
        grounds = CachePanels(groundPanels);
        if (backgrounds == null || grounds == null)
        {
            Debug.LogWarning("スクロールパネルを確認してください。従来の森を使用します。", this);
            return;
        }

        for (int i = 0; i < list.Count; i++)
        {
            var stage = list[i];
            string error = stage == null ? "データ未設定" : stage.GetConfigurationError();
            if (error == null && System.Array.Exists(backgrounds, p => p.Images.Length < stage.backgroundSprites.Length))
                error = "背景のレイヤーが不足しています";
            if (error != null)
            {
                Debug.LogWarning($"Stage List [{i}] を使用できません。{error}", this);
                if (i == 0) return;
                continue;
            }
            stages.Add(stage);
        }
        ResetToForest();
    }

    /// <summary>戦闘開始時・死亡時は最初のステージに戻す。</summary>
    public void ResetToForest()
    {
        if (stages.Count == 0) return;
        IsTransitioning = false;
        curtain.gameObject.SetActive(false);
        ApplyStage(0);
    }

    /// <summary>有効なステージが森だけなら、暗転なしで同じ森を周回する。</summary>
    public bool BeginTransition()
    {
        if (stages.Count < 2 || IsTransitioning) return false;
        IsTransitioning = true;
        switched = false;
        elapsed = 0f;
        curtain.alpha = 0f;
        stageTitle.text = string.Empty;
        curtain.transform.SetAsLastSibling();
        curtain.gameObject.SetActive(true);
        return true;
    }

    /// <summary>戦闘画面を離れている間は時間を進めない。画像を切り替えたフレームだけtrue。</summary>
    public bool TickTransition(float deltaTime)
    {
        if (!IsTransitioning) return false;
        elapsed += deltaTime;
        bool changeStage = !switched && elapsed >= FadeSeconds;
        if (changeStage)
        {
            switched = true;
            ApplyStage((currentStageIndex + 1) % stages.Count);
            stageTitle.text = $"STAGE {currentStageIndex + 1}\n{Current.stageName}";
        }

        float remaining = FadeSeconds * 2f + DisplaySeconds - elapsed;
        curtain.alpha = Mathf.Clamp01(Mathf.Min(elapsed, remaining) / FadeSeconds);
        if (remaining <= 0f)
        {
            curtain.gameObject.SetActive(false);
            IsTransitioning = false;
        }
        return changeStage;
    }

    // 3組のパネルを同時に切り替え、使用しない背景レイヤーは隠す。
    private void ApplyStage(int index)
    {
        currentStageIndex = index;
        foreach (var panel in backgrounds)
            panel.Apply(Current.backgroundSprites, null);
        foreach (var panel in grounds)
            panel.Apply(null, Current.groundSprite);
    }

    // 画像数が変わっても、隠したレイヤーを次のステージで再利用できるよう保持する。
    private static Panel[] CachePanels(Transform[] roots)
    {
        if (roots == null || roots.Length == 0) return null;
        var panels = new Panel[roots.Length];
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] == null) return null;
            panels[i] = new Panel(roots[i]);
            if (panels[i].Images.Length == 0) return null;
        }
        return panels;
    }

    // 元のパネル位置と描画順を保持し、スクロール中に画像を再検索しない。
    private sealed class Panel
    {
        private readonly Transform root;
        private readonly Vector3 initialPosition;
        public readonly Image[] Images;

        public Panel(Transform panel)
        {
            root = panel;
            initialPosition = panel.localPosition;
            Images = panel.GetComponentsInChildren<Image>(true);
        }

        public void Apply(Sprite[] layers, Sprite tile)
        {
            root.localPosition = initialPosition;
            for (int i = 0; i < Images.Length; i++)
            {
                var image = Images[i];
                image.sprite = layers == null ? tile : i < layers.Length ? layers[i] : null;
                image.enabled = image.sprite != null;
                image.type = Image.Type.Simple;
                image.preserveAspect = true;
            }
        }
    }
}
