using System.Collections.Generic;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
    private List<Note> notes = new List<Note>();         // Note 数组，用于存放谱面信息

    public void AddNote(                                 // 添加新 note 的方法
    float timestamp,                                     // 需要敲击的时刻，类型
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
        AddNote(5.000f);
        AddNote(10.000f);
        AddNote(15.000f, NoteType.Break);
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
}