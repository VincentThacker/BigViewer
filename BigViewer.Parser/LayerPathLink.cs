using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerPathLink : Node
    {
        public override string NodeType { get; } = "LayerPathLink";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] nodes = new InfoObject[reader.ReadByte()];
            InfoObject[] links = new InfoObject[reader.ReadByte()];
            InfoObject[] regions = new InfoObject[reader.ReadByte()];
            // m_SortedNodes = new byte[num];
            pos = reader.Position;
            for (int i = 0; i < nodes.Length; i++)
            {
                int pos2 = reader.Position;
                LayerPathLinkNode node = new LayerPathLinkNode();
                node.Init(ref reader);
                nodes[i] = new InfoObject(node, reader.Position - pos2, pos2);
            }
            children["LayerPathLinkNodes"] = new InfoObject(nodes, reader.Position - pos, pos);

            pos = reader.Position;
            for (int i = 0; i < links.Length; i++)
            {
                int pos2 = reader.Position;
                LayerPathLinkLink link = new LayerPathLinkLink();
                link.Init(ref reader);
                links[i] = new InfoObject(link, reader.Position - pos2, pos2);
                /*
                LayerPathLinkNode node2 = nodes[links[i].a];
                LayerPathLinkNode node3 = nodes[links[i].b];
                float num4 = (node2.location - node3.location).Length();
                links[i].distance = num4;
                links[i].realDistance = num4 - (node2.radius + node3.radius);
                if (links[i].realDistance < 0f)
                {
                    links[i].realDistance = 1f;
                }
                */
            }
            children["LayerPathLinkLinks"] = new InfoObject(links, reader.Position - pos, pos);

            pos = reader.Position;
            for (int i = 0; i < regions.Length; i++)
            {
                int pos2 = reader.Position;
                LayerPathLinkRegion region = new LayerPathLinkRegion();
                region.Init(ref reader);
                regions[i] = new InfoObject(region, reader.Position - pos2, pos2);
            }
            children["LayerPathLinkRegions"] = new InfoObject(regions, reader.Position - pos, pos);
            /*
            LayerPathLinkNode.Connection[] array = Array.BuildAndInitArray<LayerPathLinkNode.Connection>((int)num);
            array.Initialize();
            for (int m = 0; m < num; m++)
            {
                int num5 = 0;
                for (int n = 0; n < num2; n++)
                {
                    if (links[n].a == m)
                    {
                        array[num5].node = links[n].b;
                        array[num5].distance = links[n].distance;
                        num5++;
                    }
                    else if (links[n].b == m)
                    {
                        array[num5].node = links[n].a;
                        array[num5].distance = links[n].distance;
                        num5++;
                    }
                }
                nodes[m].connections = new LayerPathLinkNode.Connection[num5];
                for (int num6 = 0; num6 < num5; num6++)
                {
                    nodes[m].connections[num6] = array[num6];
                }
            }
            */
        }
    }
}