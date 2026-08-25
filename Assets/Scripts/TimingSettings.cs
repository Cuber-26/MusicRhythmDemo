[System.Serializable]
public class TimingSettings
{
    public double aOffset = 0.0;   // 目押延迟，Late多往"+"调，会让玩家看到的最佳位置更靠后
    public double bOffset = 0.0;   // 音押延迟，Late多往"+"调，会让note的实际判定时刻更靠后
}