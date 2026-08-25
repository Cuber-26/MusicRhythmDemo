[System.Serializable]
public class SongConfig
{
    public string songName;            // 歌曲名称
    public string artist;              // 歌曲作者

    public double bpm;                 // 歌曲初始 BPM
    public int beatsPerMeasure;        // 预备拍数量

    public double firstOffset;         // 用于对齐延迟
}