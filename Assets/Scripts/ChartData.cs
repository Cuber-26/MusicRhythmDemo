using System.Collections.Generic;

[System.Serializable]
public class ChartData
{
    public int chartLevel;                          // 谱面定数，存储的是 10 倍定数

    public DifficultyType difficultyType;           // 难度：Basic/Advanced...

    public List<ChartSection> sections =
        new List<ChartSection>();                   // 把谱面分段存储

    public string GetDisplayLevel()                 // 将存储的定数转化为显示的等级
    {
        int level = chartLevel / 10;
        int decimalPart = chartLevel % 10;

        if (decimalPart >= 7)                       // 小数部分 ≥7 算 +
        {
            return $"{level}+";
        }

        return level.ToString();
    }
}