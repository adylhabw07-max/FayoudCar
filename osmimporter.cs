using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class OSMImporter : MonoBehaviour
{
    public TextAsset osmFile; // ملف OSM (XML)
    public GameObject roadPrefab;
    public GameObject signPrefab;

    private Dictionary<string, Vector3> nodes = new Dictionary<string, Vector3>();

    void Start()
    {
        LoadOSM();
    }

    void LoadOSM()
    {
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(osmFile.text);

        // قراءة الـ nodes
        XmlNodeList nodeList = xmlDoc.GetElementsByTagName("node");
        foreach (XmlNode node in nodeList)
        {
            string id = node.Attributes["id"].Value;
            float lat = float.Parse(node.Attributes["lat"].Value);
            float lon = float.Parse(node.Attributes["lon"].Value);

            Vector3 pos = GeoToWorld(lat, lon);
            nodes[id] = pos;
        }

        // قراءة الطرق (ways)
        XmlNodeList wayList = xmlDoc.GetElementsByTagName("way");
        foreach (XmlNode way in wayList)
        {
            List<Vector3> wayPoints = new List<Vector3>();
            foreach (XmlNode nd in way.ChildNodes)
            {
                if (nd.Name == "nd")
                {
                    string refId = nd.Attributes["ref"].Value;
                    if (nodes.ContainsKey(refId))
                        wayPoints.Add(nodes[refId]);
                }
            }

            if (wayPoints.Count > 1)
                BuildRoad(wayPoints);
        }
    }

    // تحويل إحداثيات Lat/Lon → Unity X,Z
    Vector3 GeoToWorld(float lat, float lon)
    {
        float scale = 10000f; // للتحكم في حجم الخريطة داخل Unity
        return new Vector3(lon * scale, 0, lat * scale);
    }

    void BuildRoad(List<Vector3> points)
    {
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 start = points[i];
            Vector3 end = points[i + 1];
            Vector3 mid = (start + end) / 2;

            GameObject road = Instantiate(roadPrefab, mid, Quaternion.identity);
            float length = Vector3.Distance(start, end);
            road.transform.localScale = new Vector3(10, 1, length);
            road.transform.LookAt(end);
        }
    }
}