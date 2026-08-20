using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int combo = 0;
    private int maxCombo = 0;

    public void UpdateCombo(JudgementType judgement)
    {
        if (judgement == JudgementType.None)
        {
            return;
        }

        if (judgement == JudgementType.Miss)
        {
            combo = 0;
            return;
        }

        combo++;

        if (combo > maxCombo)
        {
            maxCombo = combo;
        }
    }

    public int GetCombo()
    {
        return combo;
    }

    public int GetMaxCombo()
    {
        return maxCombo;
    }
}