using UnityEngine;

public class MapManager : MonoBehaviour
{
    public TextAsset osmFile;
    public RoadBuilder roadBuilder;
    public SignBuilder signBuilder;
    public GasStationBuilder gasStationBuilder;

    void Start()
    {
        OSMParser parser = new OSMParser();
        parser.Parse(osmFile.text);

        foreach (var way in parser.ways)
        {
            var points = new System.Collections.Generic.List<Vector3>();
            foreach (var nodeRef in way.nodeRefs)
            {
                if (parser.nodes.ContainsKey(nodeRef))
                {
                    var n = parser.nodes[nodeRef];
                    // تحويل lat/lon لإحداثيات Unity
                    Vector3 pos = new Vector3(n.lon * 1000, 0, n.lat * 1000);
                    points.Add(pos);
                }
            }

            if (points.Count > 1)
                roadBuilder.BuildRoad(points);
        }

        // مثال: لافتة عند بداية الطريق
        signBuilder.CreateSign(new Vector3(0, 0, 0), "بداية طريق القاهرة - الإسكندرية");

        // مثال: محطة بنزين
        gasStationBuilder.CreateGasStation(new Vector3(500, 0, 1000));
    }
}