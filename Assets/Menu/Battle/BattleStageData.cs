using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Collections.Generic;
using UnityEngine;

/// <summary>進捗100m分の背景、敵、戦闘曲をまとめたステージ設定。</summary>
[CreateAssetMenu(menuName = "ScriptableObject/Data/Battle Stage", fileName = "Stage_")]
public class BattleStageData : ScriptableObject
{
    [Header("ステージ名")]
    public string stageName; // 移行時に表示する名前

    [Header("背景・地面")]
    public Sprite[] backgroundSprites; // 奥から手前の順に最大7枚
    [Min(0)] public float backgroundScrollSpeed = 100f; // 背景の移動速度
    [Min(1)] public float backgroundLoopWidth = 1900f; // 背景の折り返し幅
    public Sprite groundSprite; // すべての地面タイルで共通の画像
    [Min(0)] public float groundScrollSpeed = 100f; // 地面の移動速度
    [Min(1)] public float groundLoopWidth = 1900f; // 地面の折り返し幅

    [Header("出現する敵")]
    public List<D_Ch_StatusData> earlyPhaseEnemyList = new(); // 前半の通常敵
    public D_Ch_StatusData midBossData; // 50m地点の中ボス
    public List<D_Ch_StatusData> latePhaseEnemyList = new(); // 後半の通常敵
    public D_Ch_StatusData bossData; // 100m地点のボス
    [Min(0.1f)] public float enemySpawnInterval = 5f; // 通常敵の生成間隔

    [Header("戦闘曲（未指定なら従来の曲を使用）")]
    public AudioClip stageBGM; // 通常戦
    public AudioClip midBossBGM; // 中ボス戦
    public AudioClip bossBGM; // ボス戦

    /// <summary>節目の敵が生成できず進行不能になる設定を開始前に除外する。</summary>
    public string GetConfigurationError()
    {
        if (string.IsNullOrWhiteSpace(stageName)) return "ステージ名がありません";
        if (backgroundSprites == null || backgroundSprites.Length < 1 || backgroundSprites.Length > 7 ||
            System.Array.Exists(backgroundSprites, sprite => sprite == null))
            return "背景を1～7枚設定してください";
        if (groundSprite == null) return "地面がありません";
        if (backgroundLoopWidth <= 0 || groundLoopWidth <= 0 || enemySpawnInterval <= 0 ||
            backgroundScrollSpeed < 0 || groundScrollSpeed < 0) return "スクロール設定か出現間隔が不正です";
        if (!HasEnemies(earlyPhaseEnemyList) || !HasEnemies(latePhaseEnemyList))
            return "前半・後半の通常敵を確認してください";
        if (!CanSpawn(midBossData) || !CanSpawn(bossData)) return "中ボス・ボスを確認してください";
        return null;
    }

    // 抽選候補に未設定の枠がある場合も警告の対象にする。
    private static bool HasEnemies(List<D_Ch_StatusData> enemies) =>
        enemies != null && enemies.Count > 0 && enemies.TrueForAll(CanSpawn);

    // 撃破通知を送るEnemyBehaviorはプレハブのルートに必要。
    private static bool CanSpawn(D_Ch_StatusData enemy) =>
        enemy != null && enemy.Character != null && enemy.Character.activeSelf &&
        enemy.Character.TryGetComponent<EnemyBehavior>(out var behavior) && behavior.enabled;
}
