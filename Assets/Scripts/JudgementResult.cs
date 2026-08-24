public class JudgementResult
{
    public Note note;                     // 本次判定对应的 Note
    public JudgementType judgementType;   // 判定等级
    public TimingType timingType;         // Early / Just / Late / None
    public double offset;                  // 输入与 Note 的时间偏差
}