using System.Text;

namespace BigViewer.Parser
{
    public class GraphicFont : Node
    {
        public override string NodeType { get; } = "GraphicFont";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            byte versionGeneration = reader.ReadByte();
            children["VersionGeneration"] = new InfoObject(versionGeneration, sizeof(byte), pos);
            pos = reader.Position;
            children["VersionMajor"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["VersionMinor"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Flags"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Ascent"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Height"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["MinCharSpacing"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["MinLineSpacing"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            short numChars = reader.ReadInt16();
            children["NumChars"] = new InfoObject(numChars, sizeof(short), pos);
            pos = reader.Position;
            short numControlChars = reader.ReadInt16();
            children["NumControlChars"] = new InfoObject(numControlChars, sizeof(short), pos);
            uint num = (uint)(Math.Max(numChars, numControlChars) + 1);
            char[] charArray = new char[num];
            if (numChars > 0)
            {
                pos = reader.Position;
                InfoObject[] charData = new InfoObject[numChars];
                if (versionGeneration == 2)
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
                for (int i = 0; i < numChars; i++)
                {
                    int pos2 = reader.Position;
                    CharDesc charDesc;
                    if (versionGeneration == 2)
                    {
                        charDesc = new CharDesc(charArray[i]);
                    }
                    else
                    {
                        charDesc = new CharDesc();
                    }
                    charDesc.Init(ref reader);
                    charData[i] = new InfoObject(charDesc, reader.Position - pos2, pos2);
                }
                children["CharData"] = new InfoObject(charData, reader.Position - pos, pos);
            }

            if (numControlChars > 0)
            {
                pos = reader.Position;
                InfoObject[] controlCharData = new InfoObject[numControlChars];
                if (versionGeneration == 2)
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
                for (int i = 0; i < numControlChars; i++)
                {
                    int pos2 = reader.Position;
                    ControlCharDesc controlCharDesc;
                    if (versionGeneration == 2)
                    {
                        controlCharDesc = new ControlCharDesc(charArray[i]);
                    }
                    else
                    {
                        controlCharDesc = new ControlCharDesc();
                    }
                    controlCharDesc.Init(ref reader);
                    controlCharData[i] = new InfoObject(controlCharDesc, reader.Position - pos2, pos2);
                }
                children["ControlCharData"] = new InfoObject(controlCharData, reader.Position - pos, pos);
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
                int pos = reader.Position;
                if (!children.ContainsKey("CharCode"))
                {
                    children["CharCode"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                }
                pos = reader.Position;
                children["ImageOffsetX"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["ImageOffsetY"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["DrawWidth"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["DrawHeight"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["DrawOffsetX"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["DrawOffsetY"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["Width"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["Reserved"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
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
                int pos = reader.Position;
                if (!children.ContainsKey("CharCode"))
                {
                    children["CharCode"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                }
                pos = reader.Position;
                children["Reserved"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
                pos = reader.Position;
                children["Width"] = new InfoObject(reader.ReadSByte(), sizeof(sbyte), pos);
            }
        }
    }
}