using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerPathMesh : Node
    {
        public override string NodeType { get; } = "LayerPathMesh";

        public override void Init(ref SpanBinaryReader reader)
        {
            LayerPathMeshNode[] nodes = new LayerPathMeshNode[reader.ReadUInt16()];
            LayerPathMeshQuad[] quads = new LayerPathMeshQuad[reader.ReadUInt16()];
            children["UnusedParam"] = reader.ReadUInt16();
            // m_SortedNodes = new byte[num];
            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = new LayerPathMeshNode();
                nodes[i].Init(ref reader);
            }
            children["LayerPathMeshNodes"] = nodes;
            for (int i = 0; i < quads.Length; i++)
            {
                quads[i] = new LayerPathMeshQuad();
                quads[i].Init(ref reader);
            }
            children["LayerPathMeshQuads"] = quads;
            /*
            for (int i = 0; i < quads.Length; i++)
            {
                LayerPathMeshQuad quad2 = quads[i];
                for (int n = 0; n < quad2.connectionCount; n++)
                {
                    quad2.connections[n].distance = (quad2.center - quads[quad2.connections[n].quad].center).Length();
                }
            }
            */
        }
    }
}