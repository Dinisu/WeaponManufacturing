using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
[DefaultExecutionOrder(-90)]
public class GameAudioManager : MonoBehaviour
{
    public enum BattleTrack { Forest, MidBoss, Boss }

    public enum Effect
    {
        Decision, Cancel, Invalid, Equip, WeaponHit, PlayerHit, MagicCast, MagicHit,
        Drop, Trade, ForgeSuccess, ForgeGreat, ForgeMiss, ForgeComplete, Enchant
    }

    [Header("BGM")]
    [SerializeField] private AudioClip forest, midBoss, boss, blacksmith, enchantment, town;
    [SerializeField, Range(0f, 1f)] private float bgmVolume = 0.35f;
    [SerializeField, Min(0f)] private float fadeSeconds = 0.5f;

    [Header("効果音")]
    [SerializeField] private AudioClip invalid, equip, weaponHit, playerHit, magicCast, magicHit;
    [SerializeField] private AudioClip drop, trade, forgeSuccess, forgeGreat, forgeMiss, forgeComplete, enchant;
    [SerializeField, Range(0f, 1f)] private float seVolume = 0.65f;

    private const string BgmVolumeKey = "Audio.BgmVolume";
    private const string SeVolumeKey = "Audio.SeVolume";
    private const float SaveDelaySeconds = 0.5f;

    private AudioSource musicA, musicB, effectSource;
    private AudioClip decision, cancel, requestedMusic;
    private Coroutine fadeRoutine, loadRoutine;
    private Coroutine saveRoutine;
    private bool volumesDirty;
    private float musicGainA, musicGainB;
    private MenuManager.BackgroundType? currentScreen; // タイトルではメニューの選択なし
    private readonly Dictionary<Effect, float> nextEffectTime = new();

    public float BgmVolume => bgmVolume;
    public float SeVolume => seVolume;

#if UNITY_WEBGL && !UNITY_EDITOR
    private bool waitingForInput = true;

    private void Update()
    {
        // ブラウザーでは、初回のタップ・クリック・キー入力後にBGMを開始する。
        if (!waitingForInput ||
            !(Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true ||
              Mouse.current?.leftButton.wasPressedThisFrame == true ||
              Keyboard.current?.anyKey.wasPressedThisFrame == true ||
              Gamepad.current?.buttonSouth.wasPressedThisFrame == true))
            return;

        waitingForInput = false;
        QueueMusic(requestedMusic);
    }
#endif

    /// <summary>既存の決定・キャンセル音とAudioSourceを引き継ぐ。</summary>
    public void Initialize(AudioSource source, AudioClip decisionClip, AudioClip cancelClip)
    {
        // 保存済みの音量を最初の再生前に読み込む。
        bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(BgmVolumeKey, bgmVolume));
        seVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SeVolumeKey, seVolume));
        effectSource = source;
        decision = decisionClip;
        cancel = cancelClip;
        ConfigureSource(effectSource, false);
        effectSource.volume = seVolume;
        musicA = gameObject.AddComponent<AudioSource>();
        musicB = gameObject.AddComponent<AudioSource>();
        ConfigureSource(musicA, true);
        ConfigureSource(musicB, true);
        SetMusicGain(musicA, 0f);
        SetMusicGain(musicB, 0f);
    }

    /// <summary>フェードの進み具合を保ったまま、両方のBGMに音量を反映する。</summary>
    public void SetBgmVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (bgmVolume == volume)
            return;

        bgmVolume = volume;
        if (musicA != null && musicB != null)
        {
            SetMusicGain(musicA, musicGainA);
            SetMusicGain(musicB, musicGainB);
        }
        ScheduleVolumeSave();
    }

    /// <summary>再生中の音も含めて効果音の音量を更新する。</summary>
    public void SetSeVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (seVolume == volume)
            return;

        seVolume = volume;
        if (effectSource != null)
            effectSource.volume = seVolume;
        ScheduleVolumeSave();
    }

    private void ScheduleVolumeSave()
    {
        volumesDirty = true;
        if (saveRoutine != null)
            StopCoroutine(saveRoutine);
        saveRoutine = StartCoroutine(SaveVolumesAfterDelay());
    }

    private IEnumerator SaveVolumesAfterDelay()
    {
        // ドラッグ中は値を反映するだけにし、操作が止まってから保存する。
        yield return new WaitForSecondsRealtime(SaveDelaySeconds);
        saveRoutine = null;
        SaveVolumes();
    }

    /// <summary>設定パネルを閉じるときや、アプリを離れるときに確定する。</summary>
    public void SaveVolumes()
    {
        if (saveRoutine != null)
        {
            StopCoroutine(saveRoutine);
            saveRoutine = null;
        }
        if (!volumesDirty)
            return;

        PlayerPrefs.SetFloat(BgmVolumeKey, bgmVolume);
        PlayerPrefs.SetFloat(SeVolumeKey, seVolume);
        PlayerPrefs.Save();
        volumesDirty = false;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveVolumes();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            SaveVolumes();
    }

    private void OnApplicationQuit() => SaveVolumes();

    private static void ConfigureSource(AudioSource source, bool loop)
    {
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
    }

    /// <summary>タイトルでは街の曲を使用し、戦闘曲の更新を止める。</summary>
    public void PlayTitleMusic()
    {
        currentScreen = null;
        RequestMusic(town);
    }

    /// <summary>表示中の画面に対応する曲を選ぶ。売買と倉庫は同じ曲を共有する。</summary>
    public void SetScreen(MenuManager.BackgroundType screen, BattleTrack battleTrack = BattleTrack.Forest,
        AudioClip stageMusic = null)
    {
        currentScreen = screen;
        RequestMusic(screen switch
        {
            MenuManager.BackgroundType.Battle => stageMusic != null ? stageMusic : GetBattleClip(battleTrack),
            MenuManager.BackgroundType.Blacksmith => blacksmith,
            MenuManager.BackgroundType.Enchantment => enchantment,
            MenuManager.BackgroundType.BuyAndSell or MenuManager.BackgroundType.Warehouse => town,
            _ => null
        });
    }

    /// <summary>別画面の表示中は、戦闘状態が変わってもBGMを上書きしない。</summary>
    public void UpdateBattleTrack(BattleTrack track, AudioClip stageMusic = null)
    {
        if (currentScreen == MenuManager.BackgroundType.Battle)
            // ステージで指定していない曲だけ従来の設定を利用する。
            RequestMusic(stageMusic != null ? stageMusic : GetBattleClip(track));
    }

    private AudioClip GetBattleClip(BattleTrack track) => track switch
    {
        BattleTrack.MidBoss => midBoss != null ? midBoss : forest,
        BattleTrack.Boss => boss != null ? boss : forest,
        _ => forest
    };

    private void RequestMusic(AudioClip clip)
    {
        if (requestedMusic == clip)
            return;
        requestedMusic = clip;
#if UNITY_WEBGL && !UNITY_EDITOR
        if (waitingForInput)
            return;
#endif
        QueueMusic(clip);
    }

    private void QueueMusic(AudioClip clip)
    {
        if (loadRoutine != null)
        {
            StopCoroutine(loadRoutine);
            loadRoutine = null;
        }

        if (clip == null || clip.loadState == AudioDataLoadState.Loaded)
        {
            StartMusic(clip);
            return;
        }

        if (clip.loadState == AudioDataLoadState.Unloaded && !clip.LoadAudioData())
            return;

        if (clip.loadState == AudioDataLoadState.Loading)
            loadRoutine = StartCoroutine(WaitForMusic(clip));
        else if (clip.loadState == AudioDataLoadState.Loaded)
            StartMusic(clip);
    }

    private IEnumerator WaitForMusic(AudioClip clip)
    {
        // 新しい曲の読み込み中は現在の曲を再生し続ける。
        yield return null;
        while (clip.loadState == AudioDataLoadState.Loading)
            yield return null;
        loadRoutine = null;
        if (clip.loadState == AudioDataLoadState.Loaded)
            StartMusic(clip);
    }

    private void StartMusic(AudioClip clip)
    {
        if (musicA == null || musicB == null)
            return;
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        // 切り替え中に戻った場合は、まだ再生中の曲をその位置から復帰させる。
        AudioSource incoming;
        if (clip != null && musicA.clip == clip && musicA.isPlaying)
            incoming = musicA;
        else if (clip != null && musicB.clip == clip && musicB.isPlaying)
            incoming = musicB;
        else
        {
            // 新しい曲を割り当てるときは、音の小さい方を再利用する。
            incoming = musicGainA <= musicGainB ? musicA : musicB;
            StopMusicSource(incoming);
            if (clip != null)
            {
                incoming.clip = clip;
                incoming.Play();
            }
        }

        AudioSource outgoing = incoming == musicA ? musicB : musicA;
        if (fadeSeconds <= 0f)
        {
            SetMusicGain(incoming, clip != null ? 1f : 0f);
            StopMusicSource(outgoing);
            fadeRoutine = null;
        }
        else
        {
            fadeRoutine = StartCoroutine(FadeMusic(incoming, outgoing));
        }
    }

    private IEnumerator FadeMusic(AudioSource incoming, AudioSource outgoing)
    {
        float fromIncoming = incoming == musicA ? musicGainA : musicGainB;
        float fromOutgoing = outgoing == musicA ? musicGainA : musicGainB;
        float target = incoming.clip != null ? 1f : 0f;
        for (float elapsed = 0f; elapsed < fadeSeconds; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / fadeSeconds;
            SetMusicGain(incoming, Mathf.Lerp(fromIncoming, target, progress));
            SetMusicGain(outgoing, Mathf.Lerp(fromOutgoing, 0f, progress));
            yield return null;
        }
        SetMusicGain(incoming, target);
        StopMusicSource(outgoing);
        fadeRoutine = null;
    }

    // フェードの割合は音量設定と別に保持し、0%から戻しても再生位置を保つ。
    private void SetMusicGain(AudioSource source, float gain)
    {
        if (source == musicA)
            musicGainA = gain;
        else
            musicGainB = gain;
        source.volume = bgmVolume * gain;
    }

    private void StopMusicSource(AudioSource source)
    {
        source.Stop();
        source.clip = null;
        SetMusicGain(source, 0f);
    }

    /// <summary>短い効果音を再生し、連続する攻撃やドロップの音量の重なりを抑える。</summary>
    public void PlayEffect(Effect effect, AudioClip overrideClip = null)
    {
        if (effectSource == null || seVolume <= 0f)
            return;

        AudioClip clip = overrideClip != null ? overrideClip : effect switch
        {
            Effect.Decision => decision,
            Effect.Cancel => cancel,
            Effect.Invalid => invalid,
            Effect.Equip => equip,
            Effect.WeaponHit => weaponHit,
            Effect.PlayerHit => playerHit,
            Effect.MagicCast => magicCast,
            Effect.MagicHit => magicHit,
            Effect.Drop => drop,
            Effect.Trade => trade,
            Effect.ForgeSuccess => forgeSuccess,
            Effect.ForgeGreat => forgeGreat,
            Effect.ForgeMiss => forgeMiss,
            Effect.ForgeComplete => forgeComplete,
            Effect.Enchant => enchant,
            _ => null
        };
        if (clip == null)
            return;

        float interval = effect switch
        {
            Effect.WeaponHit or Effect.PlayerHit => 0.10f,
            Effect.MagicCast or Effect.MagicHit or Effect.Drop => 0.18f,
            _ => 0f
        };
        if (interval > 0f)
        {
            float now = Time.unscaledTime;
            if (nextEffectTime.TryGetValue(effect, out float nextTime) && now < nextTime)
                return;
            nextEffectTime[effect] = now + interval;
        }

        float intensity = effect == Effect.WeaponHit ? 0.55f : 1f;
        effectSource.PlayOneShot(clip, intensity);
    }
}
