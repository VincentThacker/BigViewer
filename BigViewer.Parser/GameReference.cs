namespace BigViewer.Parser
{
    public abstract class GameReference : Node, IPackKey
    {
        public override string NodeType { get; } = "GameReference";
        public uint PackKey { get; protected set; } = 0;

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            PackKey = reader.ReadUInt32();
            children["PackKey"] = new InfoObject(PackKey, sizeof(uint), pos);
        }
    }
}