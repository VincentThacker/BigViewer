using System.Text;

namespace BigViewer.Parser
{
    public class GraphicFont : Node
    {
        public override string NodeType { get; } = "GraphicFont";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["VersionGeneration"] = reader.ReadByte();
            children["VersionMajor"] = reader.ReadByte();
            children["VersionMinor"] = reader.ReadByte();
            children["Flags"] = reader.ReadByte();
            children["Ascent"] = reader.ReadByte();
            children["Height"] = reader.ReadByte();
            children["MinCharSpacing"] = reader.ReadByte();
            children["MinLineSpacing"] = reader.ReadByte();
            children["NumChars"] = reader.ReadInt16();
            children["NumControlChars"] = reader.ReadInt16();
            uint num = (uint)(Math.Max((short)children["NumChars"], (short)children["NumControlChars"]) + 1);
            char[] charArray = new char[num];

            if ((short)children["NumChars"] > 0)
            {
                CharDesc[] charData = new CharDesc[(short)children["NumChars"]];
                if ((byte)children["VersionGeneration"] == 2)
                {
                    int length = reader.ReadUInt16();
                    length = ((length << 8) & 0x0000FF00) | (length >> 8);
                    if (num > 0)
                    {
                        byte[] arr = reader.ReadBytes(length);
                        char[] charArray2 = Encoding.UTF8.GetString(arr, 0, length).ToCharArray();
                        Array.Copy(charArray2, charArray, Math.Min(charArray2.Length, num));
                    }
                }
                for (int i = 0; i < (short)children["NumChars"]; i++)
                {
                    // charData[i] = new CharDesc();
                    if ((byte)children["VersionGeneration"] == 2)
                    {
                        charData[i] = new CharDesc(charArray[i]);
                    }
                    else
                    {
                        charData[i] = new CharDesc();
                    }
                    charData[i].Init(ref reader);
                }
                children["CharData"] = charData;
            }

            if ((short)children["NumControlChars"] > 0)
            {
                ControlCharDesc[] controlCharData = new ControlCharDesc[(short)children["NumControlChars"]];
                if ((byte)children["VersionGeneration"] == 2)
                {
                    int length = reader.ReadUInt16();
                    length = ((length << 8) & 0x0000FF00) | (length >> 8);
                    if (num > 0)
                    {
                        byte[] arr = reader.ReadBytes(length);
                        char[] charArray2 = Encoding.UTF8.GetString(arr, 0, length).ToCharArray();
                        Array.Copy(charArray2, charArray, Math.Min(charArray2.Length, num));
                    }
                }
                for (int i = 0; i < (short)children["NumControlChars"]; i++)
                {
                    if ((byte)children["VersionGeneration"] == 2)
                    {
                        controlCharData[i] = new ControlCharDesc(charArray[i]);
                    }
                    else
                    {
                        controlCharData[i] = new ControlCharDesc();
                    }
                    controlCharData[i].Init(ref reader);
                }
                children["ControlCharData"] = controlCharData;
            }
        }

        public class CharDesc : Node
        {
            public override string NodeType { get; } = "GraphicFont.CharDesc";

            public CharDesc()
            {
            }

            public CharDesc(char charCode)
            {
                children["CharCode"] = charCode;
            }

            public override void Init(ref SpanBinaryReader reader)
            {
                if (!children.ContainsKey("CharCode"))
                {
                    children["CharCode"] = reader.ReadUInt16();
                }
                children["ImageOffsetX"] = reader.ReadInt16();
                children["ImageOffsetY"] = reader.ReadInt16();
                children["DrawWidth"] = reader.ReadSByte();
                children["DrawHeight"] = reader.ReadSByte();
                children["DrawOffsetX"] = reader.ReadSByte();
                children["DrawOffsetY"] = reader.ReadSByte();
                children["Width"] = reader.ReadSByte();
                children["Reserved"] = reader.ReadSByte();
            }
        }

        public class ControlCharDesc : Node
        {
            public override string NodeType { get; } = "GraphicFont.ControlCharDesc";

            public ControlCharDesc()
            {
            }

            public ControlCharDesc(char charCode)
            {
                children["CharCode"] = charCode;
            }

            public override void Init(ref SpanBinaryReader reader)
            {
                if (!children.ContainsKey("CharCode"))
                {
                    children["CharCode"] = reader.ReadUInt16();
                }
                children["Reserved"] = reader.ReadSByte();
                children["Width"] = reader.ReadSByte();
            }
        }
    }
}