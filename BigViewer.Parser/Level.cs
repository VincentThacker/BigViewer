namespace BigViewer.Parser
{
    public class Level : Node
    {
        public override string NodeType { get; } = "Level";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameObjectRef mapRef = new GameObjectRef(23);
            mapRef.Init(ref reader);
            children["MapRef"] = mapRef;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            children["WavePerRevolution"] = reader.ReadUInt16();
            children["WaveMaximum"] = reader.ReadUInt16();
            children["PerfectWaveBonus"] = reader.ReadUInt16();
        }
    }
}