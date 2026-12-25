using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameObjectRef : Node
    {
        public override string NodeType { get; } = "GameObjectRef";
        public int SectionNumber { get; protected set; } = -1;
        protected uint packKey = 0;
        protected byte locationInSection = byte.MaxValue;

        public GameObjectRef(int sectionNumber)
        {
            SectionNumber = sectionNumber;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            packKey = reader.ReadUInt32();
            children["PackKey"] = new InfoObject(packKey, sizeof(uint), pos);
            if (packKey != 0)
            {
                pos = reader.Position;
                locationInSection = reader.ReadByte();
                children["LocationInSection"] = new InfoObject(locationInSection, sizeof(byte), pos);
            }
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey(packKey))
            {
                children["PackName"] = pack.GetPackNameByKey(packKey);
                if (locationInSection >= 0 && locationInSection < byte.MaxValue)
                {
                    ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                    Node? data = Common.CreateReference(SectionNumber);
                    if (data != null)
                    {
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if (locationInSection < resourceCount)
                        {
                            children["Section"] = SectionNumber + 1;
                            children["Resource"] = startingRealId + locationInSection;
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData((int)children["Resource"]));
                            data.Init(ref sbr);
                            data.Expand(pack);
                            children["Data"] = data;
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {locationInSection} does not exist in section {SectionNumber}";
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
                children["Data"] = $"[invalid] pack {packKey} does not exist";
            }
        }
    }
}