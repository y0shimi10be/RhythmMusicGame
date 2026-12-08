#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TimelineNoteEntry
{
    public float beat;
    public int lane;

    public TimelineNoteEntry() { }

    public TimelineNoteEntry(float beat, int lane)
    {
        this.beat = beat;
        this.lane = lane;
    }
}

[Serializable]
public class RhythmChartSaveData
{
    public float bpm = 120f;
    public float offset = 0f;
    public int laneCount = 3;
    public List<TimelineNoteEntry> notes = new List<TimelineNoteEntry>();
}
#endif