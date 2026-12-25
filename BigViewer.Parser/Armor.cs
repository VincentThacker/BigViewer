namespace BigViewer.Parser
{
    public class Armor : Node
    {
        public override string NodeType { get; } = "Armor";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Category"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            InfoObject[] meshIds = new InfoObject[2];
            InfoObject[] meshTextureIds = new InfoObject[2];
            InfoObject[] meshNode = new InfoObject[2];
            InfoObject[] textureIds = new InfoObject[2];

            pos = reader.Position;
            GameAssetRef meshIds0 = new GameAssetRef(2);
            meshIds0.Init(ref reader);
            meshIds[0] = new InfoObject(meshIds0, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef meshTextureIds0 = new GameAssetRef(0);
            meshTextureIds0.Init(ref reader);
            meshTextureIds[0] = new InfoObject(meshTextureIds0, reader.Position - pos, pos);

            pos = reader.Position;
            meshNode[0] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef meshIds1 = new GameAssetRef(2);
            meshIds1.Init(ref reader);
            meshIds[1] = new InfoObject(meshIds1, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef meshTextureIds1 = new GameAssetRef(0);
            meshTextureIds1.Init(ref reader);
            meshTextureIds[1] = new InfoObject(meshTextureIds1, reader.Position - pos, pos);

            pos = reader.Position;
            meshNode[1] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef textureIds0 = new GameAssetRef(0);
            textureIds0.Init(ref reader);
            textureIds[0] = new InfoObject(textureIds0, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef textureIds1 = new GameAssetRef(0);
            textureIds1.Init(ref reader);
            textureIds[1] = new InfoObject(textureIds1, reader.Position - pos, pos);

            children["Meshes"] = meshIds;
            children["MeshTextures"] = meshTextureIds;
            children["MeshNode"] = meshNode;
            children["Textures"] = textureIds;

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);
        }
    }
}