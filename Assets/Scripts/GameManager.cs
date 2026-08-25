using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    private const double GameStartDelay = 1.0;       // 固定关卡开始 1.00s 后播放预备拍

    private PlayerInput playerInput;                 // 调用玩家输入模块
    private GameState currentGameState;              // 调用游戏状态模块
    private JudgementManager judgementManager;       // 调用判定管理模块
    private AudioSource audioSource;                 // 调用音频
    private NoteManager noteManager;
    private TestLogger testLogger;

    [SerializeField]
    private SongConfig songConfig;                   // 歌曲基本信息模块

    [SerializeField]
    private AudioClip countInClick;                  // 预备拍音频

    [SerializeField]
    private TimingSettings timingSettings;           // 延迟调整模块
    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        judgementManager = FindFirstObjectByType<JudgementManager>();
        audioSource = GetComponent<AudioSource>();
        noteManager = FindFirstObjectByType<NoteManager>();
        testLogger = FindFirstObjectByType<TestLogger>();

        noteManager.SetTimingSettings(timingSettings);
        noteManager.LoadChartNotes();

        currentGameState = GameState.Waiting;         // 最开始是等待状态

        Debug.Log(
            $"[SongConfig] " +
            $"Song: {songConfig.songName}, " +
            $"Artist: {songConfig.artist}, " +
            $"BPM: {songConfig.bpm}, " +
            $"Beats: {songConfig.beatsPerMeasure}, " +
            $"FirstOffset: {songConfig.firstOffset:F3}s"
        );
    }

    // Update is called once per frame
    void Update()
    {
        if (currentGameState == GameState.Waiting)
        {
            if (Input.GetKeyDown(KeyCode.Space))        // 按下 Space 开始游戏
            {
                StartGame();
            }
        }


        if (currentGameState == GameState.Playing)      // 关卡运行完毕即进入终止状态
        {
            if (judgementManager.IsFinished())
            {
                FinishGame();
            }

            return;
        }
    }

    private void StartGame()                               // 开始游戏
    {
        currentGameState = GameState.Playing;              // 修改游戏状态

        double gameStartDspTime = AudioSettings.dspTime;   // 关卡开始的时刻

        double firstBeatDspTime =
            StartCountIn(gameStartDspTime);                // 第一个预备拍的播放时刻

        double beatDuration =
            60.0 / songConfig.bpm;                         // 预备拍间隔

        double judgementStartDspTime =
            firstBeatDspTime +
            songConfig.beatsPerMeasure * beatDuration;     // 判定开始时刻：预备拍放完的第 1 小节开头

        double musicStartDspTime =
            firstBeatDspTime +
            songConfig.firstOffset;                        // 音乐播放时刻：第一个预备拍时刻 + 对音延迟

        audioSource.PlayScheduled(musicStartDspTime);      // 播放音乐

        judgementManager.StartJudging(
            judgementStartDspTime
        );


    }

    private void FinishGame()                                       // 结束游戏方法
    {
        currentGameState = GameState.Finished;
        judgementManager.StopJudging();

        Debug.Log($"[GameManager] Game State: {currentGameState}");
    }

    public GameState GetCurrentGameState()                         // 获取当前游戏状态
    {
        return currentGameState;
    }

    private double StartCountIn(double gameStartDspTime)           // 播放预备拍方法
    {
        double beatDuration = 60.0 / songConfig.bpm;               // 计算预备拍间隔

        double firstBeatDspTime =
            gameStartDspTime + GameStartDelay;                     // 计算第一个预备拍的播放时刻

        for (int i = 0; i < songConfig.beatsPerMeasure; i++)       // 播放指定数量的预备拍
        {
            double beatDspTime =
                firstBeatDspTime + i * beatDuration;               // 计算每个预备拍播放时刻

            AudioSource clickSource =
                gameObject.AddComponent<AudioSource>();            

            clickSource.clip = countInClick;
            clickSource.playOnAwake = false;                       // 取消默认播放

            clickSource.PlayScheduled(beatDspTime);                // 在计算好的时刻播放一次预备拍
        }

        return firstBeatDspTime;                                   // 返回第一次播放预备拍的时刻
    }

}
