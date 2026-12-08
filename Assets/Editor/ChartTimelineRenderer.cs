#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ChartTimelineRenderer
{
    public const float LabelWidth = 96f;
    public const float LaneHeight = 44f;
    public const float HeaderHeight = 28f;

    private static readonly Color[] LaneColors =
    {
        new Color(0.25f, 0.72f, 1.0f),
        new Color(0.35f, 0.92f, 0.55f),
        new Color(1.0f, 0.52f, 0.35f),
        new Color(0.85f, 0.45f, 0.95f)
    };

    public static void DrawBackground(Rect fullRect)
    {
        EditorGUI.DrawRect(fullRect, new Color(0.14f, 0.14f, 0.16f));
    }

    public static void DrawBeatHeader(Rect headerRect, float maxBeats, float pixelsPerBeat)
    {
        EditorGUI.DrawRect(headerRect, new Color(0.2f, 0.2f, 0.24f));

        int totalBeats = Mathf.CeilToInt(maxBeats);
        for (int b = 0; b <= totalBeats; b++)
        {
            float x = headerRect.x + b * pixelsPerBeat;
            EditorGUI.DrawRect(new Rect(x, headerRect.y, 1f, headerRect.height), new Color(0.45f, 0.45f, 0.5f));
            GUI.Label(new Rect(x + 3f, headerRect.y + 4f, 44f, 18f), b.ToString(), EditorStyles.miniLabel);
        }
    }

    public static void DrawLanes(Rect fullRect, int laneCount, float timelineWidth)
    {
        for (int lane = 0; lane < laneCount; lane++)
        {
            float y = fullRect.y + HeaderHeight + lane * LaneHeight;
            Rect labelRect = new Rect(fullRect.x, y, LabelWidth, LaneHeight);
            Rect laneRect = new Rect(fullRect.x + LabelWidth, y, timelineWidth, LaneHeight);

            Color rowBg = (lane % 2 == 0)
                ? new Color(0.18f, 0.18f, 0.21f)
                : new Color(0.16f, 0.16f, 0.19f);
            EditorGUI.DrawRect(laneRect, rowBg);

            EditorGUI.DrawRect(labelRect, new Color(0.22f, 0.22f, 0.26f));
            string laneName = lane == 0 ? "Lane 0 (上)"
                : lane == 1 ? "Lane 1 (中)"
                : lane == 2 ? "Lane 2 (下)"
                : $"Lane {lane}";
            GUI.Label(labelRect, $" {laneName}", EditorStyles.boldLabel);

            EditorGUI.DrawRect(
                new Rect(fullRect.x, y + LaneHeight - 1f, LabelWidth + timelineWidth, 1f),
                new Color(0.1f, 0.1f, 0.12f)
            );
        }
    }

    public static void DrawGridLines(float startX, float startY, float height, float maxBeats, float pixelsPerBeat, float snapBeat)
    {
        float step = (snapBeat >= 0.125f) ? snapBeat : 1f;
        for (float b = 0f; b <= maxBeats; b += step)
        {
            bool isMajorBeat = Mathf.Abs(b - Mathf.Round(b)) < 0.001f;
            float x = startX + b * pixelsPerBeat;
            Color lineColor = isMajorBeat
                ? new Color(0.35f, 0.35f, 0.4f, 0.85f)
                : new Color(0.25f, 0.25f, 0.29f, 0.5f);
            EditorGUI.DrawRect(new Rect(x, startY, 1f, height), lineColor);
        }
    }

    public static Rect GetNoteRect(float startX, float startY, TimelineNoteEntry entry, float pixelsPerBeat)
    {
        float centerX = startX + entry.beat * pixelsPerBeat;
        float centerY = startY + entry.lane * LaneHeight + LaneHeight * 0.5f;
        float noteW = 18f;
        float noteH = LaneHeight - 12f;

        return new Rect(centerX - noteW * 0.5f, centerY - noteH * 0.5f, noteW, noteH);
    }

    public static void DrawNotes(float startX, float startY, int laneCount, float pixelsPerBeat, List<TimelineNoteEntry> notes)
    {
        for (int i = 0; i < notes.Count; i++)
        {
            TimelineNoteEntry entry = notes[i];
            if (entry.lane < 0 || entry.lane >= laneCount) continue;

            Rect noteRect = GetNoteRect(startX, startY, entry, pixelsPerBeat);
            Color c = LaneColors[entry.lane % LaneColors.Length];

            EditorGUI.DrawRect(noteRect, c);
            EditorGUI.DrawRect(new Rect(noteRect.x, noteRect.y, noteRect.width, 2f), Color.white * 0.7f);

            GUI.Label(
                new Rect(noteRect.xMax + 2f, noteRect.center.y - 9f, 44f, 18f),
                entry.beat.ToString("0.##"),
                EditorStyles.miniLabel
            );
        }
    }

    public static void DrawPlayhead(float startX, float topY, float totalHeight, float previewBeat, float pixelsPerBeat)
    {
        float playheadX = startX + previewBeat * pixelsPerBeat;
        EditorGUI.DrawRect(
            new Rect(playheadX, topY, 2f, totalHeight),
            new Color(1f, 0.82f, 0.2f, 0.95f)
        );
    }
}
#endif