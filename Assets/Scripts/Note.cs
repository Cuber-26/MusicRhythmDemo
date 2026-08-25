[System.Serializable]
public class Note               // Note 类声明
{
    public double timestamp;    // 敲击时间，0.000s 代表预备拍结束后的第一小节开端
    public NoteType noteType;   // note 种类
}