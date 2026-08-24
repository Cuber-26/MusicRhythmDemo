using UnityEngine;

public class TestLogger : MonoBehaviour
{
    public void LogJudgementResult(JudgementResult result)
    {
        Debug.Log(
            $"[JudgementResult] " +
            $"NoteType: {result.note.noteType}, " +
            $"NoteTime: {result.note.timestamp:F3}, " +
            $"Judgement: {result.judgementType}, " +
            $"Timing: {result.timingType}, " +
            $"Offset: {result.offset * 1000:F2} ms"
        );
    }

    public void LogScore(ScoreManager scoreManager)
    {
        Debug.Log(
            $"[ScoreManager] " +
            $"Score: {scoreManager.GetScore():F4}%, " +
            $"Combo: {scoreManager.GetCombo()}, " +
            $"MaxCombo: {scoreManager.GetMaxCombo()}"
        );
    }
}