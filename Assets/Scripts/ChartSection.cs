using System.Collections.Generic;

[System.Serializable]
public class ChartSection
{
    public PlayMode playMode;

    public int beatCount;      // 当前段落一共多少拍

    public double bpm;         // 当前段落的 BPM

    public double startTime;   // 当前段落第一遍开始的谱面时间，0.000s 表示预备拍结束后的第一小节开端

    public List<Note> notes = new List<Note>();
}