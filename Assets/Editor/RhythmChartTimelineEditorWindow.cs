#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class RhythmChartTimelineEditorWindow : EditorWindow
{
    [SerializeField] private AudioClip targetClip;
    [SerializeField] private float bpm = 120f;
    [SerializeField] private float offset = 0f;
    [SerializeField] private int laneCount = 3;
    [SerializeField]
    private List<TimelineNoteEntry> notes = new List<TimelineNoteEntry>
    {
        new TimelineNoteEntry(4f, 0), new TimelineNoteEntry(5f, 1), new TimelineNoteEntry(6f, 2), new TimelineNoteEntry(7f, 1),
        new TimelineNoteEntry(8f, 0), new TimelineNoteEntry(9f, 1), new TimelineNoteEntry(10f, 2), new TimelineNoteEntry(11f, 1),
        new TimelineNoteEntry(12f, 0), new TimelineNoteEntry(12.5f, 0), new TimelineNoteEntry(13f, 2), new TimelineNoteEntry(13.5f, 2),
        new TimelineNoteEntry(14f, 1), new TimelineNoteEntry(15f, 1), new TimelineNoteEntry(16f, 0), new TimelineNoteEntry(16f, 2),
    };

    [SerializeField] private MonoBehaviour targetBehaviour;
    [SerializeField] private string targetChartFieldName = "chart";

    private float pixelsPerBeat = 80f;
    private float snapBeat = 0.5f;
    private float previewBeat = 0f;
    private Vector2 scrollPos;

    [MenuItem("Tools/Rhythm Game/Chart Timeline Editor")]
    public static void Open()
    {
        GetWindow<RhythmChartTimelineEditorWindow>("Chart Timeline");
    }

    private void OnEnable()
    {
        if (notes == null)
        {
            notes = new List<TimelineNoteEntry>();
        }
    }

    private void OnGUI()
    {
        DrawToolbar();
        DrawSettingsBar();

        float safeBpm = Mathf.Max(1f, bpm);
        int safeLanes = Mathf.Clamp(laneCount, 1, 12);

        float maxBeats = 32f;
        if (targetClip != null)
        {
            float clipBeats = Mathf.Max(0f, (targetClip.length - offset) * (safeBpm / 60f));
            maxBeats = Mathf.Max(32f, Mathf.Ceil(clipBeats) + 4f);
        }

        DrawInfoBar(safeBpm, offset, previewBeat, notes.Count);

        float timelineWidth = maxBeats * pixelsPerBeat;
        float timelineHeight = ChartTimelineRenderer.HeaderHeight + safeLanes * ChartTimelineRenderer.LaneHeight;

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        Rect fullRect = GUILayoutUtility.GetRect(
            ChartTimelineRenderer.LabelWidth + timelineWidth + 20f,
            timelineHeight + 20f
        );

        float contentStartX = fullRect.x + ChartTimelineRenderer.LabelWidth;
        float contentStartY = fullRect.y + ChartTimelineRenderer.HeaderHeight;
        Rect headerRect = new Rect(contentStartX, fullRect.y, timelineWidth, ChartTimelineRenderer.HeaderHeight);

        // 1. 描画
        ChartTimelineRenderer.DrawBackground(fullRect);
        ChartTimelineRenderer.DrawBeatHeader(headerRect, maxBeats, pixelsPerBeat);
        ChartTimelineRenderer.DrawLanes(fullRect, safeLanes, timelineWidth);
        ChartTimelineRenderer.DrawGridLines(contentStartX, contentStartY, safeLanes * ChartTimelineRenderer.LaneHeight, maxBeats, pixelsPerBeat, snapBeat);
        ChartTimelineRenderer.DrawNotes(contentStartX, contentStartY, safeLanes, pixelsPerBeat, notes);
        ChartTimelineRenderer.DrawPlayhead(contentStartX, fullRect.y, timelineHeight, previewBeat, pixelsPerBeat);

        // 2. マウス操作処理
        HandleHeaderInput(headerRect);
        HandleNotesAndLaneInput(contentStartX, contentStartY, timelineWidth, safeLanes);

        EditorGUILayout.EndScrollView();
    }

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        GUILayout.Label("Zoom", GUILayout.Width(38f));
        pixelsPerBeat = EditorGUILayout.Slider(pixelsPerBeat, 30f, 220f, GUILayout.Width(110f));

        GUILayout.Label("Snap", GUILayout.Width(34f));
        string[] snapLabels = { "1/1", "1/2", "1/4", "1/8", "Free" };
        float[] snapValues = { 1f, 0.5f, 0.25f, 0.125f, 0.01f };
        int currentSnapIndex = 1;
        for (int i = 0; i < snapValues.Length; i++)
        {
            if (Mathf.Approximately(snapBeat, snapValues[i]))
            {
                currentSnapIndex = i;
                break;
            }
        }
        int nextSnapIndex = EditorGUILayout.Popup(currentSnapIndex, snapLabels, EditorStyles.toolbarPopup, GUILayout.Width(60f));
        snapBeat = snapValues[nextSnapIndex];

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Beat順にソート", EditorStyles.toolbarButton))
        {
            Undo.RecordObject(this, "Sort Chart By Beat");
            ChartDataIO.SortByBeat(notes);
            EditorUtility.SetDirty(this);
        }

        if (GUILayout.Button("JSON保存", EditorStyles.toolbarButton))
        {
            var saveData = new RhythmChartSaveData
            {
                bpm = bpm,
                offset = offset,
                laneCount = laneCount,
                notes = new List<TimelineNoteEntry>(notes)
            };
            ChartDataIO.SaveToJson(saveData);
        }

        if (GUILayout.Button("JSON読込", EditorStyles.toolbarButton))
        {
            if (ChartDataIO.TryLoadFromJson(out RhythmChartSaveData loaded))
            {
                Undo.RecordObject(this, "Load Chart JSON");
                bpm = loaded.bpm;
                offset = loaded.offset;
                laneCount = Mathf.Clamp(loaded.laneCount, 1, 12);
                notes = loaded.notes ?? new List<TimelineNoteEntry>();
                EditorUtility.SetDirty(this);
            }
        }

        if (GUILayout.Button("全消去", EditorStyles.toolbarButton))
        {
            if (EditorUtility.DisplayDialog("確認", "タイムライン上のノーツをすべて削除しますか？", "削除", "キャンセル"))
            {
                Undo.RecordObject(this, "Clear Notes");
                notes.Clear();
                EditorUtility.SetDirty(this);
            }
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawSettingsBar()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.BeginHorizontal();
        targetClip = (AudioClip)EditorGUILayout.ObjectField("AudioClip", targetClip, typeof(AudioClip), false);
        bpm = EditorGUILayout.FloatField("BPM", bpm, GUILayout.Width(130f));
        offset = EditorGUILayout.FloatField("Offset (s)", offset, GUILayout.Width(150f));
        laneCount = EditorGUILayout.IntSlider("Lanes", laneCount, 1, 8);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        targetBehaviour = (MonoBehaviour)EditorGUILayout.ObjectField("連携先 (任意)", targetBehaviour, typeof(MonoBehaviour), true);
        targetChartFieldName = EditorGUILayout.TextField("配列/List名", targetChartFieldName, GUILayout.Width(180f));

        using (new EditorGUI.DisabledScope(targetBehaviour == null))
        {
            if (GUILayout.Button("連携先へ反映", GUILayout.Width(105f)))
            {
                ChartDataIO.ApplyToTargetBehaviour(targetBehaviour, targetChartFieldName, notes);
            }
            if (GUILayout.Button("連携先から読込", GUILayout.Width(105f)))
            {
                Undo.RecordObject(this, "Load From Target Behaviour");
                if (ChartDataIO.LoadFromTargetBehaviour(targetBehaviour, targetChartFieldName, notes))
                {
                    EditorUtility.SetDirty(this);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void DrawInfoBar(float currentBpm, float currentOffset, float beat, int noteCount)
    {
        float sec = currentOffset + beat * (60f / currentBpm);
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
        GUILayout.Label($"BPM: {currentBpm:0.##} | Offset: {currentOffset:0.###}s | Notes: {noteCount}");
        GUILayout.FlexibleSpace();
        GUILayout.Label("左クリック: 追加 / ノーツクリック: 削除");
        EditorGUILayout.Space(10f);
        previewBeat = Mathf.Max(0f, EditorGUILayout.FloatField("現在拍 (Beat)", previewBeat, GUILayout.Width(180f)));
        GUILayout.Label($"({sec:0.00}s)", GUILayout.Width(65f));
        EditorGUILayout.EndHorizontal();
    }

    private void HandleHeaderInput(Rect headerRect)
    {
        Event e = Event.current;
        if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && headerRect.Contains(e.mousePosition))
        {
            float clickedBeat = Mathf.Max(0f, (e.mousePosition.x - headerRect.x) / pixelsPerBeat);
            if (snapBeat >= 0.125f)
            {
                clickedBeat = Mathf.Round(clickedBeat / snapBeat) * snapBeat;
            }
            previewBeat = clickedBeat;
            e.Use();
            Repaint();
        }
    }

    private void HandleNotesAndLaneInput(float startX, float startY, float timelineWidth, int safeLanes)
    {
        Event e = Event.current;
        if (e.type != EventType.MouseDown || e.button != 0) return;

        // 1. 既存ノーツのクリック判定（削除優先）
        for (int i = notes.Count - 1; i >= 0; i--)
        {
            TimelineNoteEntry entry = notes[i];
            if (entry.lane < 0 || entry.lane >= safeLanes) continue;

            Rect noteRect = ChartTimelineRenderer.GetNoteRect(startX, startY, entry, pixelsPerBeat);
            if (noteRect.Contains(e.mousePosition))
            {
                Undo.RecordObject(this, "Remove Rhythm Note");
                notes.RemoveAt(i);
                EditorUtility.SetDirty(this);
                e.Use();
                Repaint();
                return;
            }
        }

        // 2. 空きレーンのクリック判定（ノーツ追加）
        for (int lane = 0; lane < safeLanes; lane++)
        {
            float y = startY + lane * ChartTimelineRenderer.LaneHeight;
            Rect laneRect = new Rect(startX, y, timelineWidth, ChartTimelineRenderer.LaneHeight);
            if (!laneRect.Contains(e.mousePosition)) continue;

            float rawBeat = Mathf.Max(0f, (e.mousePosition.x - laneRect.x) / pixelsPerBeat);
            float beat = (snapBeat >= 0.125f)
                ? Mathf.Round(rawBeat / snapBeat) * snapBeat
                : Mathf.Round(rawBeat * 100f) / 100f;

            for (int i = 0; i < notes.Count; i++)
            {
                if (notes[i].lane == lane && Mathf.Abs(notes[i].beat - beat) < 0.02f)
                {
                    return;
                }
            }

            Undo.RecordObject(this, "Add Rhythm Note");
            notes.Add(new TimelineNoteEntry(beat, lane));
            EditorUtility.SetDirty(this);
            e.Use();
            Repaint();
            return;
        }
    }
}
#endif