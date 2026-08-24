using System.Collections.Generic;

[System.Serializable]
public class ChartSection
{
    public PlayMode playMode;

    public int measureCount;

    public List<Note> notes = new List<Note>();
}