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

    [SerializeField]
    private SongConfig songConfig;                   // 歌曲基本信息模块

    [SerializeField]
    private AudioClip countInClick;                  // 预备拍音频

    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        judgementManager = FindFirstObjectByType<JudgementManager>();
        audioSource = GetComponent<AudioSource>();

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

    private void StartGame()
    {
        currentGameState = GameState.Playing;

        double gameStartDspTime = AudioSettings.dspTime;

        double firstBeatDspTime =
            StartCountIn(gameStartDspTime);

        double beatDuration =
            60.0 / songConfig.bpm;

        double judgementStartDspTime =
            firstBeatDspTime +
            songConfig.beatsPerMeasure * beatDuration;

        double musicStartDspTime =
            firstBeatDspTime +
            songConfig.firstOffset;

        audioSource.PlayScheduled(musicStartDspTime);

        judgementManager.StartJudging(
            judgementStartDspTime
        );

        Debug.Log(
            $"[GameManager] " +
            $"FirstBeat: {firstBeatDspTime:F3}, " +
            $"JudgementStart: {judgementStartDspTime:F3}, " +
            $"MusicStart: {musicStartDspTime:F3}"
        );
    }

    private void FinishGame()
    {
        currentGameState = GameState.Finished;
        judgementManager.StopJudging();

        Debug.Log($"[GameManager] Game State: {currentGameState}");
    }

    public GameState GetCurrentGameState()
    {
        return currentGameState;
    }

    private double StartCountIn(double gameStartDspTime)
    {
        double beatDuration = 60.0 / songConfig.bpm;

        double firstBeatDspTime =
            gameStartDspTime + GameStartDelay;

        for (int i = 0; i < songConfig.beatsPerMeasure; i++)
        {
            double beatDspTime =
                firstBeatDspTime + i * beatDuration;

            AudioSource clickSource =
                gameObject.AddComponent<AudioSource>();

            clickSource.clip = countInClick;
            clickSource.playOnAwake = false;

            clickSource.PlayScheduled(beatDspTime);
        }

        return firstBeatDspTime;
    }

}
