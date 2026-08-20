using System.Collections.Generic;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
    private List<Note> notes = new List<Note>();

    public void AddNote(float timestamp)
    {
        Note note = new Note
        {
            timestamp = timestamp
        };

        notes.Add(note);
    }

    public int GetNoteCount()
    {
        return notes.Count;
    }

    public Note GetNote(int index)
    {
        return notes[index];
    }

    void Start()
    {
        AddNote(5.000f);
        AddNote(7.000f);
        AddNote(9.000f);
        AddNote(11.000f);
        AddNote(13.000f);
    }
}