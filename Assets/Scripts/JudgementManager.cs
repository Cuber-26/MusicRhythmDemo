using Unity.VisualScripting;
using UnityEngine;

public class JudgementManager : MonoBehaviour
{
    private PlayerInput playerInput;               // 调用 playerInput 模块，获取玩家输入
    private NoteManager noteManager;               // 调用 noteManager 模块，获取谱面 note 信息
    private ScoreManager scoreManager;             // 调用 scoreManager 模块，以修改分数
    private TestLogger testLogger;                 // 调用 testLogger 模块，输出调试信息

    private int currentNoteIndex = 0;              // 当前判定的 note 是哪一个
    private bool isJudging = false;                // 当前判定功能是否工作
    private double judgingStartTime;               // 判定开始的时刻（对应后续关卡开始的时刻）

    public void StartJudging(                      // 判定功能开启，需要传入开始时刻
    double startTime)
    {
        judgingStartTime = startTime;
        isJudging = true;
    }

    public void StopJudging()                       // 判定功能关闭
    {
        isJudging = false;
    }

    public bool IsFinished()
    {
        return GetCurrentNote() == null;
    }

    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        noteManager = FindFirstObjectByType<NoteManager>();
        scoreManager = FindObjectOfType<ScoreManager>();
        testLogger = FindFirstObjectByType<TestLogger>();

        //Debug.Log($"[JudgementManager] PlayerInput found: {playerInput != null}");
    }

    void LateUpdate()
    {
        if (!isJudging)
        {
            return;
        }

        Note currentNote = GetCurrentNote();         // 获取当前需要判定的 note

        if (currentNote == null)                     // 没有更多的 note 说明演奏结束
        {
            return;
        }

        if (IsNoteMissed(currentNote))               // 如果当前 Note 超过判定范围未击打
        {
            JudgementResult result = CreateJudgementResult(
                currentNote,
                JudgementType.Miss,
                TimingType.None,
                0.12
            );

            scoreManager.ProcessJudgement(result);     // 判 Miss 并更新判定状态

            testLogger.LogJudgementResult(result);     // 调试判定结果
            testLogger.LogScore(scoreManager);         // 调试分数显示

            currentNoteIndex++;                       // 跳到下一个 note
            return;
        }

        if (playerInput.HasInput())                   // 如果玩家有输入
        {
            InputEvent inputEvent = playerInput.GetNextInput();    // 调取第一个输入
            Debug.Log(
                $"[Input Test] Relative Time: " +
                $"{inputEvent.timestamp - judgingStartTime:F3}s"
            );

            double offset = GetOffset(inputEvent, currentNote);     // 计算击打延迟
            JudgementType judgement = GetJudgement(offset);        // 根据延迟算判定类型
            TimingType timing = GetTimingType(offset);             // 根据延迟判断early/late

            if (judgement != JudgementType.None)                   // 如果不是无效击打
            {

                JudgementResult result = CreateJudgementResult(
                    currentNote,
                    judgement,
                    timing,
                    offset
                );

                scoreManager.ProcessJudgement(result);               // 更新判定状态
                testLogger.LogJudgementResult(result);               // 调试判定结果
                testLogger.LogScore(scoreManager);                   // 调试分数显示

                currentNoteIndex++;                                // 跳到下一个 note
            }
        }
    }

    private Note GetCurrentNote()                                  // 获取当前判定的 note
    {
        if (currentNoteIndex >= noteManager.GetNoteCount())        // 若越界说明已经击打完
        {
            return null;
        }

        return noteManager.GetNote(currentNoteIndex);              // 返回现在判定 note 的编号
    }

    private double GetOffset(InputEvent inputEvent, Note note)       // 计算 offset
    {
        double inputTime = inputEvent.timestamp - judgingStartTime;  // 输入时刻 = 游戏运行时刻 - 判定开始时刻
        return inputTime - note.timestamp;                         // 延迟 = 输入时刻 - note 在游戏中对应时刻
    }

    private JudgementType GetJudgement(double offset)               // 计算判定类型
    {
        double absOffset = System.Math.Abs(offset) * 1000.0;        // 用绝对值来判定

        if (absOffset <= 25.0)                                      // 25ms 内: CP
        {
            return JudgementType.CriticalPerfect;
        }
        
        if (absOffset <= 50.0)                                      // 25-50ms: P
        {
            return JudgementType.Perfect;
        }

        if (absOffset <= 80.0)                                      // 50-80ms: GR
        {
            return JudgementType.Great;
        }

        if (absOffset <= 100.0)                                     // 80-100ms: G
        {
            return JudgementType.Good;
        }

        if (absOffset <= 120.0)                                     // 100-120ms: M
        {
            return JudgementType.Miss;
        }

        return JudgementType.None;                                 // 超出算无效击打
    }

    private TimingType GetTimingType(double offset)                 // 获取 early/late
    {
        if(offset < -0.120)                                       // 无效击打不影响
        {
            return TimingType.None;
        }

        if (offset < -0.025)                                      // 超过 25ms 才记偏移
        {
            return TimingType.Early;
        }

        if (offset > 0.025)
        {
            return TimingType.Late;
        }

        return TimingType.Just;                                    // 否则算刚好打到
    }

    private bool IsNoteMissed(Note note)                           // 判断是否有漏按产生的 miss
    {
        double currentGameTime =
        AudioSettings.dspTime - judgingStartTime;                  // 对齐实际关卡时间
        return currentGameTime > note.timestamp + 0.120;           // 超过 120ms 没有输入则判定 miss
    }

    private JudgementResult CreateJudgementResult(                 // 创建判定信息
    Note note,                                                     // 特定的 note
    JudgementType judgementType,                                   // 判定种类
    TimingType timingType,                                         // early/late
    double offset)                                                 // 偏移量
    {
        JudgementResult result = new JudgementResult();

        result.note = note;
        result.judgementType = judgementType;
        result.timingType = timingType;
        result.offset = offset;

        return result;
    }

}