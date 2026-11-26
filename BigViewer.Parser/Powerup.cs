namespace BigViewer.Parser
{
    public class Powerup : Node
    {
        public override string NodeType { get; } = "Powerup";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = name;
            GameSpriteGluRef powerupSgData = new GameSpriteGluRef();
            powerupSgData.Init(ref reader);
            children["PowerupSGData"] = powerupSgData;
            children["DisabledAnimation"] = reader.ReadByte();
            children["ControlStickAnimation"] = reader.ReadByte();
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            children["Maximum"] = reader.ReadByte();
            children["AfterDeath"] = reader.ReadByte() != 0;
            GameObjectRef smartilleryEffect = new GameObjectRef(11);
            smartilleryEffect.Init(ref reader);
            children["SmartilleryEffect"] = smartilleryEffect;
            children["UnusedParam"] = reader.ReadByte();
        }
    }
}