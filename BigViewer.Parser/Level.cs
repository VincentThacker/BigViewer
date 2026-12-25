namespace BigViewer.Parser
{
    public class Level : Node
    {
        public override string NodeType { get; } = "Level";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameObjectRef mapRef = new GameObjectRef(23);
            mapRef.Init(ref reader);
            children["MapRef"] = new InfoObject(mapRef, reader.Position - pos, pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            children["WavePerRevolution"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["WaveMaximum"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["PerfectWaveBonus"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}