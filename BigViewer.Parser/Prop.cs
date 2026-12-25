namespace BigViewer.Parser
{
    public class Prop : Node
    {
        public override string NodeType { get; } = "Prop";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameSpriteGluRef baseAnim = new GameSpriteGluRef();
            baseAnim.Init(ref reader);
            children["BaseAnim"] = new InfoObject(baseAnim, reader.Position - pos, pos);

            pos = reader.Position;
            children["Foreground"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Background"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            CollisionData collisionData = new CollisionData();
            collisionData.Init(ref reader);
            children["CollisionData"] = new InfoObject(collisionData, reader.Position - pos, pos);

            pos = reader.Position;
            CollisionData bulletCollisionData = new CollisionData();
            bulletCollisionData.Init(ref reader);
            children["BulletCollisionData"] = new InfoObject(bulletCollisionData, reader.Position - pos, pos);

            pos = reader.Position;
            children["Destructable"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            MoveSet moveSet = new MoveSet();
            moveSet.Init(ref reader);
            children["MoveSet"] = new InfoObject(moveSet, reader.Position - pos, pos);
        }
    }
}