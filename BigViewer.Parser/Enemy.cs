namespace BigViewer.Parser
{
    public class Enemy : Node
    {
        public override string NodeType { get; } = "Enemy";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Debug"] = reader.ReadByte();
            GameAssetRef displayName = new GameAssetRef(5);
            displayName.Init(ref reader);
            children["DisplayName"] = displayName;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = moveSetMesh;
            GameObjectRef bulletRef = new GameObjectRef(3);
            bulletRef.Init(ref reader);
            children["BulletRef"] = bulletRef;
            children["XP"] = reader.ReadUInt16();
            children["Xplodium"] = reader.ReadUInt16();
            children["CanTarget"] = reader.ReadByte() != 0;
            children["Radius"] = reader.ReadByte();
            children["Scale"] = reader.ReadUInt16();
            children["ScaleUI"] = reader.ReadUInt16();
            CollisionData collisionData = new CollisionData();
            collisionData.Init(ref reader);
            children["CollisionData"] = collisionData;
        }
    }
}