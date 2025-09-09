using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class OSMParser
{
    public class Node
    {
        public string id;
        public float lat;
        public float lon;
    }

    public class Way
    {
        public string id;
        public List<string> nodeRefs = new List<string>();
    }

    public Dictionary<string, Node> nodes = new Dictionary<string, Node>();
    public List<Way> ways = new List<Way>();

    public void Parse(string xmlText)
    {
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(xmlText);

        // Parse Nodes
        foreach (XmlNode node in xmlDoc.SelectNodes("//node"))
        {
            Node n = new Node
            {
                id = node.Attributes["id"].Value,
                lat = float.Parse(node.Attributes["lat"].Value),
                lon = float.Parse(node.Attributes["lon"].Value)
            };
            nodes[n.id] = n;
        }

        // Parse Ways
        foreach (XmlNode way in xmlDoc.SelectNodes("//way"))
        {
            Way w = new Way { id = way.Attributes["id"].Value };
            foreach (XmlNode nd in way.SelectNodes("nd"))
            {
                w.nodeRefs.Add(nd.Attributes["ref"].Value);
            }
            ways.Add(w);
        }
    }
}