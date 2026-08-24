using System.Collections.Generic;

[System.Serializable]
public class ChartData
{
    public int chartLevel;

    public DifficultyType difficultyType;

    public List<ChartSection> sections =
        new List<ChartSection>();

    public string GetDisplayLevel()
    {
        int level = chartLevel / 10;
        int decimalPart = chartLevel % 10;

        if (decimalPart >= 7)
        {
            return $"{level}+";
        }

        return level.ToString();
    }
}