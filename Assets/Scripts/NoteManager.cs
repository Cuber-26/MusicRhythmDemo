using System.Collections.Generic;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
    private List<Note> notes = new List<Note>();
    [SerializeField]
    private ChartData chartData;                         // 存放谱面信息
    private TimingSettings timingSettings;

    public void SetTimingSettings(TimingSettings settings)
    {
        timingSettings = settings;
    }

    public void AddNote(                                 // 添加新 note 的方法
    double timestamp,                                    // 需要敲击的时刻，类型
    NoteType noteType = NoteType.Tap)
    {
        notes.Add(new Note
        {
            timestamp = timestamp,
            noteType = noteType,
        });
    }

    public int GetNoteCount()                            // 获取物量数
    {
        return notes.Count;
    }

    public Note GetNote(int index)                       // 获取特定的 note
    {
        return notes[index];
    }

    private void Start()
    {

    }

    public int GetTapCount()                 // 获取 Tap 数
    {
        int count = 0;

        foreach (Note note in notes)
        {
            if (note.noteType == NoteType.Tap)
            {
                count++;
            }
        }

        return count;
    }

    public int GetBreakCount()                // 获取 Break 数
    {
        int count = 0;

        foreach (Note note in notes)
        {
            if (note.noteType == NoteType.Break)
            {
                count++;
            }
        }

        return count;
    }

    public void LoadChartNotes()                  // 转换为实际判定的 note
    {
        notes.Clear();                            // 首先清空
        
        foreach (ChartSection section in chartData.sections)      // 对每个谱面段操作
        {
            double judgementStartTime = section.startTime;        // 调用这个谱面段开始的时刻

            if (section.playMode == PlayMode.Echo)                // Echo 模式
            {
                double beatDuration = 60.0 / section.bpm;         // 计算每一拍时间

                double sectionDuration =                          // 计算段落长度
                    section.beatCount * beatDuration;

                judgementStartTime += sectionDuration;            // 放完这段一遍才是真正判定的开始
            }

            foreach (Note note in section.notes)                  // 对于存在谱面段当中的每一个 note
            {
                Note judgementNote = new Note                     // 新建一个 note 对象
                {
                    timestamp =
                        judgementStartTime
                        + note.timestamp
                        + timingSettings.bOffset,                 // note 的实际判定时间

                    noteType = note.noteType                      // note 种类
                };

                notes.Add(judgementNote);                         // 在列表里添加这个 note
            }
        }

        notes.Sort(
            (a, b) => a.timestamp.CompareTo(b.timestamp)          // 对 note 进行排序
        );
    }

}