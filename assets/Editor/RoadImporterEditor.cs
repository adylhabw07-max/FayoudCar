#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Globalization;

public class RoadImporterEditor : EditorWindow
{
    private string csvPath = "Assets/Data/road_waypoints_example.csv";
    private string parentName = "ImportedRoad";

    [MenuItem("Tools/FayoudCar/Import Road Waypoints (CSV)")]
    public static void ShowWindow() => GetWindow<RoadImporterEditor>("Import Road");

    void OnGUI()
    {
        GUILayout.Label("Import road waypoints CSV", EditorStyles.boldLabel);
        csvPath = EditorGUILayout.TextField("CSV Path", csvPath);
        parentName = EditorGUILayout.TextField("Parent GameObject Name", parentName);

        if (GUILayout.Button("Import"))
        {
            ImportCSV();
        }
    }

    void ImportCSV()
    {
        if (!File.Exists(csvPath)) { Debug.LogError("CSV not found: " + csvPath); return; }
        var lines = File.ReadAllLines(csvPath);
        var parent = new GameObject(parentName);
        var lr = parent.AddComponent<LineRenderer>();
        lr.positionCount = 0;
        lr.widthMultiplier = 2f;
        int idx = 0;
        foreach (var l in lines)
        {
            var line = l.Trim();
            if (string.IsNullOrEmpty(line)) continue;
            // expected: x,y,z
            var parts = line.Split(',');
            if (parts.Length < 3) continue;
            if (float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
            {
                var wp = new GameObject("WP_" + idx++);
                wp.transform.position = new Vector3(x, y, z);
                wp.transform.parent = parent.transform;
                lr.positionCount++;
                lr.SetPosition(lr.positionCount - 1, wp.transform.position);
            }
        }
        Selection.activeGameObject = parent;
        Debug.Log("Imported waypoints to " + parentName);
    }
}
#endif