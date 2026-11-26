namespace BigViewer.Parser
{
    public class Armor : Node
    {
        public override string NodeType { get; } = "Armor";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Category"] = reader.ReadByte();
            /*
            for (int i = 0; i < Mesh.Length; i++)
            {
                Mesh[i] = new CMesh();
            }
            */
            GameAssetRef[] meshIds = new GameAssetRef[2];
            GameAssetRef[] meshTextureIds = new GameAssetRef[2];
            byte[] meshNode = new byte[2];
            GameAssetRef[] textureIds = new GameAssetRef[2];

            meshIds[0] = new GameAssetRef(2);
            meshIds[0].Init(ref reader);
            meshTextureIds[0] = new GameAssetRef(0);
            meshTextureIds[0].Init(ref reader);
            meshNode[0] = reader.ReadByte();
            meshIds[1] = new GameAssetRef(2);
            meshIds[1].Init(ref reader);
            meshTextureIds[1] = new GameAssetRef(0);
            meshTextureIds[1].Init(ref reader);
            meshNode[1] = reader.ReadByte();
            textureIds[0] = new GameAssetRef(0);
            textureIds[0].Init(ref reader);
            textureIds[1] = new GameAssetRef(0);
            textureIds[1].Init(ref reader);
            children["Meshes"] = meshIds;
            children["MeshTextures"] = meshTextureIds;
            children["MeshNode"] = meshNode;
            children["Textures"] = textureIds;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
        }
    }
}