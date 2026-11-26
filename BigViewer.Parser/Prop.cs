namespace BigViewer.Parser
{
    public class Prop : Node
    {
        public override string NodeType { get; } = "Prop";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameSpriteGluRef baseAnim = new GameSpriteGluRef();
            baseAnim.Init(ref reader);
            children["BaseAnim"] = baseAnim;
            children["Foreground"] = reader.ReadByte();
            children["Background"] = reader.ReadByte();
            CollisionData collisionData = new CollisionData();
            collisionData.Init(ref reader);
            children["CollisionData"] = collisionData;
            CollisionData bulletCollisionData = new CollisionData();
            bulletCollisionData.Init(ref reader);
            children["BulletCollisionData"] = bulletCollisionData;
            children["Destructable"] = reader.ReadByte() != 0;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            MoveSet moveSet = new MoveSet();
            moveSet.Init(ref reader);
            children["MoveSet"] = moveSet;
        }
    }
}