using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerPathLink : Node
    {
        public override string NodeType { get; } = "LayerPathLink";

        public override void Init(ref SpanBinaryReader reader)
        {
            LayerPathLinkNode[] nodes = new LayerPathLinkNode[reader.ReadByte()];
            LayerPathLinkLink[] links = new LayerPathLinkLink[reader.ReadByte()];
            LayerPathLinkRegion[] regions = new LayerPathLinkRegion[reader.ReadByte()];
            // m_SortedNodes = new byte[num];
            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = new LayerPathLinkNode();
                nodes[i].Init(ref reader);
            }
            children["LayerPathLinkNodes"] = nodes;
            for (int i = 0; i < links.Length; i++)
            {
                links[i] = new LayerPathLinkLink();
                links[i].Init(ref reader);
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
            children["LayerPathLinkLinks"] = links;
            for (int i = 0; i < regions.Length; i++)
            {
                regions[i] = new LayerPathLinkRegion();
                regions[i].Init(ref reader);
            }
            children["LayerPathLinkRegions"] = regions;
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