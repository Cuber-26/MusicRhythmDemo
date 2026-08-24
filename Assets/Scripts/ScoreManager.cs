using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int combo = 0;     // 记录当前 combo
    private int maxCombo = 0;  // 记录最大 combo 数
    private float score = 0f;  // 记录当前分数

    private NoteManager noteManager;  // 调用 noteManager 组件以获取谱面 note 信息

    private int equivalentNoteCount;  // 等效物量 = tap + break*3
    private float unitScore;          // 单位分数

    private void Start()              // ScoreManager 组件初始化
    {
        InitializeScore();
    }

    public void InitializeScore()     // 分数计算初始化
    {
        noteManager = FindObjectOfType<NoteManager>();

        CalculateEquivalentNoteCount();    // 获取等效物量
        CalculateUnitScore();              // 获取单位分数

        Debug.Log(
            $"[ScoreManager] N = {equivalentNoteCount}, " +
            $"U = {unitScore:F7}"
        );
    }

    public void UpdateCombo(JudgementType judgement)   // 更新 Combo 数
    {
        if (judgement == JudgementType.None)           // ±120ms 外的敲击不影响
        {
            return;
        }

        if (judgement == JudgementType.Miss)           // Miss 则断连
        {
            combo = 0;
            return;
        }

        combo++;                                       // 没有 Miss 则 Combo 增加

        if (combo > maxCombo)                          // 若超过最大 Combo 数则更新
        {
            maxCombo = combo;                          
        }
    }

    public int GetCombo()                              // 获取 Combo 数
    {
        return combo;
    }

    public int GetMaxCombo()                           // 获取最大 Combo 数
    {
        return maxCombo;
    }

    private void CalculateEquivalentNoteCount()        // 计算等效物量
    {
        int tapCount = noteManager.GetTapCount();      // tap 数
        int breakCount = noteManager.GetBreakCount();  // break 数

        equivalentNoteCount =                          // 等效物量: tap + break*3
            tapCount +
            breakCount * 3;
    }

    private void CalculateUnitScore()                   // 计算单位分数
    {
        if (equivalentNoteCount <= 0)                   // 防止物量为 0 的错误
        {
            unitScore = 0f;
            return;
        }

        unitScore = 100f / equivalentNoteCount;         // 满分 100，单位分除以等效物量即可
    }

    public int GetEquivalentNoteCount()                 // 获取等效物量
    {
        return equivalentNoteCount;
    }

    public float GetUnitScore()                         // 获取单位分数
    {
        return unitScore;
    }

    public float GetScore()                             // 获取已获得分数
    {
        return score;
    }
    private float GetScoreMultiplier(                   // 获取判定分倍率: 由 note 类型和判定决定
    NoteType noteType,
    JudgementType judgementType)
    {
        if (judgementType == JudgementType.Miss)        // Miss 不得分
        {
            return 0f;
        }

        if (noteType == NoteType.Break)                 // Break 音符倍率: 1.00, 0.99, 0.75, 0.50, 0.00
        {
            switch (judgementType)
            {
                case JudgementType.CriticalPerfect:
                    return 1.00f;

                case JudgementType.Perfect:
                    return 0.99f;

                case JudgementType.Great:
                    return 0.75f;

                case JudgementType.Good:
                    return 0.50f;

                default:
                    return 0f;
            }
        }
                                                        
        switch (judgementType)                          // Tap 音符倍率: 1.00, 1.00, 0.75, 0.50, 0.00
        {
            case JudgementType.CriticalPerfect:
            case JudgementType.Perfect:
                return 1.00f;

            case JudgementType.Great:
                return 0.75f;

            case JudgementType.Good:
                return 0.50f;

            default:
                return 0f;
        }
    }

    private float CalculateNoteScore(                      // 计算单个 note 得分
    Note note,
    JudgementType judgementType)
    {
        float multiplier = GetScoreMultiplier(             // 获取判定分倍率
            note.noteType,
            judgementType
        );

        float fullScore;                                   // 单个 note 的满分

        switch (note.noteType)                             // 计算单个 note 的满分对应单位倍率
        {
            case NoteType.Tap:
                fullScore = unitScore;
                break;

            case NoteType.Break:
                fullScore = unitScore * 3f;
                break;

            default:
                return 0f;
        }

        return fullScore * multiplier;                     // 乘以判定倍率即可
    }

    public void AddNoteScore(                              // 将 note 得分添加到总分
    Note note,
    JudgementType judgementType)
    {
        float noteScore = CalculateNoteScore(
            note,
            judgementType
        );

        score += noteScore;
    }

    public void ProcessJudgement(JudgementResult result)    // 根据判定结果产生实际判定
    {
        AddNoteScore(result.note, result.judgementType);    // 更新分数
        UpdateCombo(result.judgementType);                  // 更新 Combo
    }

}