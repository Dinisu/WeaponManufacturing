using TMPro;
using UnityEngine;

/// <summary>タイトルの表示とゲーム開始を管理する。</summary>
public class TitleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text versionText; // ビルド設定のバージョン表示

    private void Start()
    {
        versionText.text = $"Ver. {Application.version}";
        GameManager.Instance.Audio?.PlayTitleMusic();
    }

    /// <summary>ゲーム開始ボタンから既存のメインシーンを開く。</summary>
    public void StartGame()
    {
        SceneTransition.Load(SceneTransition.MainScene);
    }
}
