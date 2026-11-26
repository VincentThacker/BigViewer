using BigViewer.Core;

namespace BigViewer.Parser
{
    public class RequirementHash : Node
    {
        public override string NodeType { get; } = "Requirement";
        public int SectionNumber { get; protected set; } = -1;

        public RequirementHash()
        {
        }

        public RequirementHash(uint packKey, byte sectionNumber, int locationInSection)
        {
            children["PackKey"] = packKey;
            SectionNumber = sectionNumber;
            children["LocationInSection"] = locationInSection;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PackKey"] = reader.ReadUInt32();
            SectionNumber = reader.ReadByte();
            children["LocationInSection"] = (int)reader.ReadUInt32();
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                if ((int)children["LocationInSection"] >= 0 && (int)children["LocationInSection"] != 255)
                {
                    ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                    Node? data = Common.CreateReference(SectionNumber);
                    if (data != null)
                    {
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if ((int)children["LocationInSection"] < resourceCount)
                        {
                            children["Section"] = SectionNumber + 1;
                            children["Resource"] = startingRealId + (int)children["LocationInSection"];
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData((int)children["Resource"]));
                            data.Init(ref sbr);
                            data.Expand(pack);
                            children["Data"] = data;
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {(int)children["LocationInSection"]} does not exist in section {SectionNumber}";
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
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
        }
    }
}