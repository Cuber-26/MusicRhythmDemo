using Unity.VisualScripting;
using UnityEngine;

public class JudgementManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private NoteManager noteManager;
    private ScoreManager scoreManager;

    private int currentNoteIndex = 0;

    void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        noteManager = FindFirstObjectByType<NoteManager>();
        scoreManager = FindObjectOfType<ScoreManager>();

        //Debug.Log($"[JudgementManager] PlayerInput found: {playerInput != null}");
    }

    void Update()
    {
        Note currentNote = GetCurrentNote();

        if (currentNote == null)
        {
            return;
        }

        // 检查当前 Note 是否已经超时
        if (IsNoteMissed(currentNote))
        {
            scoreManager.UpdateCombo(JudgementType.Miss);
            Debug.Log($"Combo: {scoreManager.GetCombo()}");
            Debug.Log(
                $"[JudgementManager] Miss: " +
                $"Note {currentNote.timestamp}"
            );

            currentNoteIndex++;
            return;
        }

        // 检查玩家是否有输入
        if (playerInput.HasInput())
        {
            InputEvent inputEvent = playerInput.GetNextInput();

            float offset = GetOffset(inputEvent, currentNote);
            JudgementType judgement = GetJudgement(offset);
            TimingType timing = GetTimingType(offset);

            Debug.Log(
                $"Input: {inputEvent.timestamp}, " +
                $"Note: {currentNote.timestamp}, " +
                $"Offset: {offset * 1000f} ms, " +
                $"Judgement: {judgement}, " +
                $"TimingType: {timing}"
            );

            if (judgement != JudgementType.None)
            {
                scoreManager.UpdateCombo(judgement);

                Debug.Log(
                    $"Combo: {scoreManager.GetCombo()}, " +
                    $"MaxCombo: {scoreManager.GetMaxCombo()}"
                );

                currentNoteIndex++;
            }

            Debug.Log($"Combo: {scoreManager.GetCombo()}");

        }
    }

    private Note GetCurrentNote()
    {
        if (currentNoteIndex >= noteManager.GetNoteCount())
        {
            return null;
        }

        return noteManager.GetNote(currentNoteIndex);
    }

    private float GetOffset(InputEvent inputEvent, Note note)
    {
        return inputEvent.timestamp - note.timestamp;
    }

    private JudgementType GetJudgement(float offset)
    {
        float absOffset = Mathf.Abs(offset) * 1000f;

        if (absOffset <= 25f)
        {
            return JudgementType.CriticalPerfect;
        }

        if (absOffset <= 50f)
        {
            return JudgementType.Perfect;
        }

        if (absOffset <= 80f)
        {
            return JudgementType.Great;
        }

        if (absOffset <= 100f)
        {
            return JudgementType.Good;
        }

        if (absOffset <= 120f)
        {
            return JudgementType.Miss;
        }

        return JudgementType.None;
    }

    private TimingType GetTimingType(float offset)
    {
        if(offset < -0.120f)
        {
            return TimingType.None;
        }

        if (offset < -0.025f)
        {
            return TimingType.Early;
        }

        if (offset > 0.025f)
        {
            return TimingType.Late;
        }

        return TimingType.Just;
    }

    private bool IsNoteMissed(Note note)
    {
        return Time.time > note.timestamp + 0.120f;
    }
}