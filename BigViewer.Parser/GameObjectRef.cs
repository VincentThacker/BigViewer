using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameObjectRef : Node, IPackKey
    {
        public override string NodeType { get; } = "GameObjectRef";
        public int SectionNumber { get; protected set; } = -1;
        public uint PackKey { get; protected set; } = 0;
        public byte LocationInSection { get; protected set; } = byte.MaxValue;

        public GameObjectRef(int sectionNumber)
        {
            SectionNumber = sectionNumber;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            PackKey = reader.ReadUInt32();
            children["PackKey"] = new InfoObject(PackKey, sizeof(uint), pos);
            if (PackKey != 0)
            {
                pos = reader.Position;
                LocationInSection = reader.ReadByte();
                children["LocationInSection"] = new InfoObject(LocationInSection, sizeof(byte), pos);
            }
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey(PackKey))
            {
                children["PackName"] = pack.GetPackNameByKey(PackKey);
                if (LocationInSection >= 0 && LocationInSection < byte.MaxValue)
                {
                    ResourceFile targetFile = pack.GetResourceFileByKey(PackKey);
                    Node? data = Common.CreateReference(SectionNumber);
                    if (data != null)
                    {
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if (LocationInSection < resourceCount)
                        {
                            children["Section"] = SectionNumber + 1;
                            children["Resource"] = startingRealId + LocationInSection;
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData((int)children["Resource"]));
                            data.Init(ref sbr);
                            data.Expand(pack);
                            children["Data"] = data;
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {LocationInSection} does not exist in section {SectionNumber}";
                        }
                    }
                    else
                    {
                        children["Data"] = $"[invalid] section {SectionNumber} does not exist";
                    }
                }
                else
                {
                    children["Data"] = "[unused]";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {PackKey} does not exist";
            }
        }
    }
}