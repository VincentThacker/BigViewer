namespace BigViewer.Parser
{
    public class Enemy : Node
    {
        public override string NodeType { get; } = "Enemy";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Debug"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef displayName = new GameAssetRef(5);
            displayName.Init(ref reader);
            children["DisplayName"] = new InfoObject(displayName, reader.Position - pos, pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = new InfoObject(moveSetMesh, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef bulletRef = new GameObjectRef(3);
            bulletRef.Init(ref reader);
            children["BulletRef"] = new InfoObject(bulletRef, reader.Position - pos, pos);

            pos = reader.Position;
            children["XP"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Xplodium"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["CanTarget"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);
            pos = reader.Position;
            children["Radius"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Scale"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["ScaleUI"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            pos = reader.Position;
            CollisionData collisionData = new CollisionData();
            collisionData.Init(ref reader);
            children["CollisionData"] = new InfoObject(collisionData, reader.Position - pos, pos);
        }
    }
}