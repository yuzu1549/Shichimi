using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// シーンをまたいでBGMとSEの再生を管理し、音量設定をAudioMixerに反映する。
/// </summary>
public class AudioManager : MonoBehaviour
{
    /// <summary>最初にAwakeを実行したインスタンス。初期化前と破棄後はnull。</summary>
    public static AudioManager Instance { get; private set; }

    [Header("オーディオミキサー")]
    [SerializeField] private AudioMixer audioMixer;
    [Header("オーディオソース")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    // AudioMixerの公開パラメーター名をPlayerPrefsの保存キーにも使う。
    private const string MasterVolumeKey = "MasterVolume";
    private const string BGMVolumeKey = "BGMVolume";
    private const string SEVolumeKey = "SEVolume";
    private const float MinLinearVolume = 0.0001f;

    private float masterVolume = 1f;
    private float bgmVolume = 1f;
    private float seVolume = 1f;
    private bool hasStarted;
    private bool hasUnsavedSettings;
    // AudioSource.isPlayingは停止中も一時停止中もfalseになるため、再開できる状態を別に記録する。
    private bool isBGMPaused;

    /// <summary>全体の音量設定（0〜1）。</summary>
    public float MasterVolume => masterVolume;

    /// <summary>マスター音量を掛ける前のBGMの音量設定（0〜1）。</summary>
    public float BGMVolume => bgmVolume;

    /// <summary>マスター音量や個々の効果音の倍率を掛ける前のSEの音量設定（0〜1）。</summary>
    public float SEVolume => seVolume;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ValidateReferences();
        LoadVolumeSettings();
    }

    private void Start()
    {
        if (Instance != this) return;

        // AwakeではMixerの初期化が完了していない場合がある。
        // Startまでに他のコンポーネントが変更した音量も含め、ここで初めて反映する。
        hasStarted = true;
        ApplyVolume(MasterVolumeKey, masterVolume);
        ApplyVolume(BGMVolumeKey, bgmVolume);
        ApplyVolume(SEVolumeKey, seVolume);

        ValidateMixerOutput(bgmSource, nameof(bgmSource));
        ValidateMixerOutput(seSource, nameof(seSource));
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && Instance == this)
        {
            SaveVolumeSettings();
        }
    }

    private void OnDestroy()
    {
        // 重複して生成されたオブジェクトの破棄時に、使用中のInstanceを解除しない。
        if (Instance != this) return;

        SaveVolumeSettings();
        Instance = null;
    }

    private void ValidateReferences()
    {
        if (audioMixer == null)
            Debug.LogError("AudioManager: audioMixerが未設定です。", this);
        if (bgmSource == null)
            Debug.LogError("AudioManager: bgmSourceが未設定です。", this);
        if (seSource == null)
            Debug.LogError("AudioManager: seSourceが未設定です。", this);
    }

    // 指定したMixerを経由しない音には、音量設定が反映されない。
    private void ValidateMixerOutput(AudioSource source, string sourceName)
    {
        if (source == null || audioMixer == null) return;

        if (source.outputAudioMixerGroup == null ||
            source.outputAudioMixerGroup.audioMixer != audioMixer)
        {
            Debug.LogWarning(
                $"AudioManager: {sourceName}のOutputを指定のAudioMixerのグループに接続してください。", this);
        }
    }

    /// <summary>
    /// BGMをループ再生する。同じ曲が再生中または一時停止中なら、その状態を維持する。
    /// 一時停止した曲を続きから再生するには<see cref="ResumeBGM"/>を呼ぶ。
    /// </summary>
    /// <param name="clip">再生する曲。nullを渡しても現在の曲は停止しない。</param>
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;
        if (bgmSource.clip == clip && (bgmSource.isPlaying || isBGMPaused)) return;

        isBGMPaused = false;
        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    /// <summary>
    /// 再生中の効果音を止めずに、指定した効果音を1回再生する。
    /// </summary>
    /// <param name="clip">再生する効果音。</param>
    /// <param name="volumeScale">今回の再生にだけ適用する音量倍率。0〜1の範囲に補正する。</param>
    public void PlaySE(AudioClip clip, float volumeScale = 1.0f)
    {
        if (clip == null || seSource == null) return;

        seSource.PlayOneShot(clip, NormalizeVolume(volumeScale));
    }

    /// <summary>BGMを停止する。次回の再生は先頭から開始する。</summary>
    public void StopBGM()
    {
        isBGMPaused = false;
        if (bgmSource != null) bgmSource.Stop();
    }

    /// <summary>再生中のBGMを一時停止する。</summary>
    public void PauseBGM()
    {
        if (bgmSource == null || !bgmSource.isPlaying) return;

        bgmSource.Pause();
        isBGMPaused = true;
    }

    /// <summary>一時停止したBGMを続きから再開する。</summary>
    public void ResumeBGM()
    {
        if (bgmSource == null || !isBGMPaused) return;

        bgmSource.UnPause();
        isBGMPaused = false;
    }

    /// <summary>
    /// BGMとSEに共通のマスター音量を設定する。
    /// </summary>
    /// <param name="value">0〜1の音量。範囲外の値は補正する。</param>
    public void SetMasterVolume(float value)
    {
        SetVolume(MasterVolumeKey, ref masterVolume, value);
    }

    /// <summary>
    /// BGMの音量を設定する。
    /// </summary>
    /// <param name="value">0〜1の音量。範囲外の値は補正する。</param>
    public void SetBGMVolume(float value)
    {
        SetVolume(BGMVolumeKey, ref bgmVolume, value);
    }

    /// <summary>
    /// SEの音量を設定する。
    /// </summary>
    /// <param name="value">0〜1の音量。範囲外の値は補正する。</param>
    public void SetSEVolume(float value)
    {
        SetVolume(SEVolumeKey, ref seVolume, value);
    }

    /// <summary>
    /// 音量に変更があれば、PlayerPrefsの未保存の変更をまとめてディスクに書き込む。
    /// </summary>
    /// <remarks>
    /// 設定画面を閉じるときなど、音量調整が終わった時点で呼ぶ。
    /// アプリの中断時とインスタンスの破棄時にも自動で呼ばれる。
    /// </remarks>
    public void SaveVolumeSettings()
    {
        if (!hasUnsavedSettings) return;

        PlayerPrefs.Save();
        hasUnsavedSettings = false;
    }

    /// <summary>
    /// 保存済みの音量を読み込む。未設定の項目は最大音量（1）を使う。
    /// </summary>
    private void LoadVolumeSettings()
    {
        masterVolume = NormalizeVolume(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        bgmVolume = NormalizeVolume(PlayerPrefs.GetFloat(BGMVolumeKey, 1f));
        seVolume = NormalizeVolume(PlayerPrefs.GetFloat(SEVolumeKey, 1f));
    }

    /// <summary>
    /// 音量を0〜1に補正してPlayerPrefsを更新し、Start以降はMixerにも即時反映する。
    /// </summary>
    /// <param name="parameterName">Mixerの公開パラメーター名と保存キー</param>
    /// <param name="currentVolume">現在の音量</param>
    /// <param name="value">0〜1の音量</param>
    private void SetVolume(string parameterName, ref float currentVolume, float value)
    {
        currentVolume = NormalizeVolume(value);
        PlayerPrefs.SetFloat(parameterName, currentVolume);
        hasUnsavedSettings = true;

        if (hasStarted)
        {
            ApplyVolume(parameterName, currentVolume);
        }
    }

    private void ApplyVolume(string parameterName, float value)
    {
        if (audioMixer == null) return;

        // log10(0)を避けるため、dB変換時だけ下限を0.0001（-80 dB）にする。
        // 設定値には0を残し、スライダーを最小位置に戻せるようにする。
        float volumeDb = Mathf.Log10(Mathf.Max(value, MinLinearVolume)) * 20f;
        if (!audioMixer.SetFloat(parameterName, volumeDb))
        {
            Debug.LogError(
                $"AudioManager: 音量を設定できませんでした。AudioMixerの公開パラメーター'{parameterName}'を確認してください。", this);
        }
    }

    private static float NormalizeVolume(float value)
    {
        return float.IsNaN(value) ? 0f : Mathf.Clamp01(value);
    }
}
