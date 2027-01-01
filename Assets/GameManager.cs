using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    //シングルトンの宣言
    public static GameManager Instance = null;

    [Header("所持金")]
    public int PlayerMoney;
    public SaveManager Saves { get; private set; }
    public int BestBattleProgress => Saves?.BestProgress ?? 0;


    [Header("プレイ時間")]
    public float PlayTime = 0f;
    private bool countPlayTime; // メインシーンの滞在時間だけを記録する。

    [Header("決定音、キャンセル")]
    public AudioClip decision;
    public AudioClip cancel;
    public AudioSource audioSource;
    public GameAudioManager Audio { get; private set; }

    //初期化処理
    private void Awake()
    {
        //シングルトンがあるかどうかのチェック
        if (Instance == null)
        {
            Instance = this;//インスタンスを設定
            Saves = new SaveManager(this);
            Saves.Initialize();
            SceneManager.sceneLoaded += InitializeSave;
            DontDestroyOnLoad(this.gameObject);//破棄されないようにする
        }
        else
        {
            // 破棄されるまでの間、他のAwakeから重複側のDBを取得させない。
            gameObject.SetActive(false);
            Destroy(this.gameObject);//nullでなければ削除
            return;
        }

        // AudioSource の用意（Inspector未設定なら取得/追加）
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // 永続マネージャーに音源とSE用AudioSourceを渡す。
        Audio = GetComponent<GameAudioManager>();
        Audio?.Initialize(audioSource, decision, cancel);
    }

    // 起動時にDBが見つからなかった場合は、ゲームシーンの読み込み後に取得する。
    private void InitializeSave(Scene scene, LoadSceneMode mode)
    {
        countPlayTime = scene.name == SceneTransition.MainScene;
        Saves?.Initialize();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Saves?.Flush();
    }

    private void OnApplicationQuit() => Saves?.Flush();
    private void OnDestroy() => SceneManager.sceneLoaded -= InitializeSave;

    private void Update()
    {
        // タイトル滞在中も保存の完了確認は続ける。
        if (countPlayTime)
            PlayTime += Time.deltaTime;
        Saves?.Tick();
    }
}
