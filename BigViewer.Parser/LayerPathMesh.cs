using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerPathMesh : Node
    {
        public override string NodeType { get; } = "LayerPathMesh";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] nodes = new InfoObject[reader.ReadUInt16()];
            InfoObject[] quads = new InfoObject[reader.ReadUInt16()];
            pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            // m_SortedNodes = new byte[num];
            
            pos = reader.Position;
            for (int i = 0; i < nodes.Length; i++)
            {
                int pos2 = reader.Position;
                LayerPathMeshNode node = new LayerPathMeshNode();
                node.Init(ref reader);
                nodes[i] = new InfoObject(node, reader.Position - pos2, pos2);
            }
            children["LayerPathMeshNodes"] = new InfoObject(nodes, reader.Position - pos, pos);

            pos = reader.Position;
            for (int i = 0; i < quads.Length; i++)
            {
                int pos2 = reader.Position;
                LayerPathMeshQuad quad = new LayerPathMeshQuad();
                quad.Init(ref reader);
                quads[i] = new InfoObject(quad, reader.Position - pos2, pos2);
            }
            children["LayerPathMeshQuads"] = new InfoObject(quads, reader.Position - pos, pos);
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