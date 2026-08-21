using Unity.VisualScripting;
using UnityEngine;

public class JudgementManager : MonoBehaviour
{
    private PlayerInput playerInput;               // 调用 playerInput 模块，获取玩家输入
    private NoteManager noteManager;               // 调用 noteManager 模块，获取谱面 note 信息
    private ScoreManager scoreManager;             // 调用 scoreManager 模块，以修改分数

    private int currentNoteIndex = 0;              // 当前判定的 note 是哪一个

    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        noteManager = FindFirstObjectByType<NoteManager>();
        scoreManager = FindObjectOfType<ScoreManager>();

        //Debug.Log($"[JudgementManager] PlayerInput found: {playerInput != null}");
    }

    void Update()
    {
        Note currentNote = GetCurrentNote();         // 获取当前需要判定的 note

        if (currentNote == null)                     // 没有更多的 note 说明演奏结束
        {
            return;
        }

        if (IsNoteMissed(currentNote))               // 如果当前 Note 超过判定范围未击打
        {
            scoreManager.UpdateCombo(JudgementType.Miss);     // 判 Miss 并更新 Combo
            Debug.Log($"Combo: {scoreManager.GetCombo()}");
            Debug.Log(
                $"[JudgementManager] Miss: " +
                $"Note {currentNote.timestamp}"
            );

            currentNoteIndex++;                       // 跳到下一个 note
            return;
        }

        if (playerInput.HasInput())                   // 如果玩家有输入
        {
            InputEvent inputEvent = playerInput.GetNextInput();    // 调取第一个输入

            float offset = GetOffset(inputEvent, currentNote);     // 计算击打延迟
            JudgementType judgement = GetJudgement(offset);        // 根据延迟算判定类型
            TimingType timing = GetTimingType(offset);             // 根据延迟判断early/late

            Debug.Log(
                $"Input: {inputEvent.timestamp}, " +
                $"Note: {currentNote.timestamp}, " +
                $"Offset: {offset * 1000f} ms, " +
                $"Judgement: {judgement}, " +
                $"TimingType: {timing}"
            );

            if (judgement != JudgementType.None)                   // 如果不是无效击打
            {
                scoreManager.UpdateCombo(judgement);               // 更新 Combo 数

                Debug.Log(
                    $"Combo: {scoreManager.GetCombo()}, " +
                    $"MaxCombo: {scoreManager.GetMaxCombo()}"
                );

                currentNoteIndex++;                                // 跳到下一个 note
            }

            Debug.Log($"Combo: {scoreManager.GetCombo()}");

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

    private float GetOffset(InputEvent inputEvent, Note note)      // 计算 offset
    {
        return inputEvent.timestamp - note.timestamp;
    }

    private JudgementType GetJudgement(float offset)               // 计算判定类型
    {
        float absOffset = Mathf.Abs(offset) * 1000f;               // 用绝对值来判定

        if (absOffset <= 25f)                                      // 25ms 内: CP
        {
            return JudgementType.CriticalPerfect;
        }
        
        if (absOffset <= 50f)                                      // 25-50ms: P
        {
            return JudgementType.Perfect;
        }

        if (absOffset <= 80f)                                      // 50-80ms: GR
        {
            return JudgementType.Great;
        }

        if (absOffset <= 100f)                                     // 80-100ms: G
        {
            return JudgementType.Good;
        }

        if (absOffset <= 120f)                                     // 100-120ms: M
        {
            return JudgementType.Miss;
        }

        return JudgementType.None;                                 // 超出算无效击打
    }

    private TimingType GetTimingType(float offset)                 // 获取 early/late
    {
        if(offset < -0.120f)                                       // 无效击打不影响
        {
            return TimingType.None;
        }

        if (offset < -0.025f)                                      // 超过 25ms 才记偏移
        {
            return TimingType.Early;
        }

        if (offset > 0.025f)
        {
            return TimingType.Late;
        }

        return TimingType.Just;                                    // 否则算刚好打到
    }

    private bool IsNoteMissed(Note note)                           // 判断漏击导致的 Miss
    {
        return Time.time > note.timestamp + 0.120f;                // 超过 120ms 无输入算 Miss
    }
}