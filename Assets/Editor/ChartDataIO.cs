#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ChartDataIO
{
    public static void SortByBeat(List<TimelineNoteEntry> notes)
    {
        if (notes == null) return;

        notes.Sort((a, b) =>
        {
            int cmp = a.beat.CompareTo(b.beat);
            return cmp != 0 ? cmp : a.lane.CompareTo(b.lane);
        });
    }

    public static void SaveToJson(RhythmChartSaveData data)
    {
        string path = EditorUtility.SaveFilePanel(
            "譜面データをJSONで保存",
            Application.dataPath,
            "rhythm_chart",
            "json"
        );

        if (string.IsNullOrEmpty(path)) return;

        SortByBeat(data.notes);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        AssetDatabase.Refresh();
    }

    public static bool TryLoadFromJson(out RhythmChartSaveData loadedData)
    {
        loadedData = null;
        string path = EditorUtility.OpenFilePanel(
            "譜面JSONを読み込む",
            Application.dataPath,
            "json"
        );

        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;

        string json = File.ReadAllText(path);
        loadedData = JsonUtility.FromJson<RhythmChartSaveData>(json);
        return loadedData != null;
    }

    public static bool ApplyToTargetBehaviour(
        MonoBehaviour targetBehaviour,
        string fieldName,
        List<TimelineNoteEntry> notes)
    {
        if (targetBehaviour == null) return false;

        SerializedObject so = new SerializedObject(targetBehaviour);
        so.Update();

        SerializedProperty chartProp = so.FindProperty(fieldName);
        if (chartProp == null || !chartProp.isArray)
        {
            EditorUtility.DisplayDialog(
                "反映エラー",
                $"'{targetBehaviour.GetType().Name}' に配列/List プロパティ '{fieldName}' が見つかりません。",
                "OK"
            );
            return false;
        }

        Undo.RecordObject(targetBehaviour, "Apply Timeline Notes");
        chartProp.ClearArray();

        for (int i = 0; i < notes.Count; i++)
        {
            chartProp.InsertArrayElementAtIndex(i);
            SerializedProperty elem = chartProp.GetArrayElementAtIndex(i);

            SerializedProperty beatProp = elem.FindPropertyRelative("beat");
            SerializedProperty laneProp = elem.FindPropertyRelative("lane");

            if (beatProp != null) beatProp.floatValue = notes[i].beat;
            if (laneProp != null) laneProp.intValue = notes[i].lane;
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(targetBehaviour);
        return true;
    }

    public static bool LoadFromTargetBehaviour(
        MonoBehaviour targetBehaviour,
        string fieldName,
        List<TimelineNoteEntry> destinationNotes)
    {
        if (targetBehaviour == null) return false;

        SerializedObject so = new SerializedObject(targetBehaviour);
        SerializedProperty chartProp = so.FindProperty(fieldName);
        if (chartProp == null || !chartProp.isArray)
        {
            EditorUtility.DisplayDialog(
                "読込エラー",
                $"'{targetBehaviour.GetType().Name}' に配列/List プロパティ '{fieldName}' が見つかりません。",
                "OK"
            );
            return false;
        }

        destinationNotes.Clear();
        for (int i = 0; i < chartProp.arraySize; i++)
        {
            SerializedProperty elem = chartProp.GetArrayElementAtIndex(i);
            float beatVal = elem.FindPropertyRelative("beat")?.floatValue ?? 0f;
            int laneVal = elem.FindPropertyRelative("lane")?.intValue ?? 0;
            destinationNotes.Add(new TimelineNoteEntry(beatVal, laneVal));
        }

        return true;
    }
}
#endif