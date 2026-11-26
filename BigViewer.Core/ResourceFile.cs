using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BigViewer.Core
{
    public class ResourceFile
    {
        private struct RLEEntry
        {
            public int startingVirtualId;
            public ushort count;
            public ushort startingId;
            public RLEEntry(int _startingVirtualId, ushort _count, ushort _startingId)
            {
                if (_startingVirtualId >= 0 && _count > 0)
                {
                    startingVirtualId = _startingVirtualId;
                    count = _count;
                    startingId = _startingId;
                }
                else
                {
                    throw new ArgumentException("Invalid RLE entry!");
                }
            }
        }

        private class Resource
        {
            private uint type;
            public uint Type
            {
                get => type;

                set
                {
                    type = value;
                    TypeName = Common.GetTypeName(type);
                }
            }
            public string TypeName { get; private set; }
            private uint format;
            public uint Format
            {
                get => format;

                set
                {
                    data = Common.EncodeResource(rawData, value);
                    format = value;
                    FormatName = Common.GetFormatName(format);
                }
            }
            public string FormatName { get; private set; }
            private byte[] data;
            private byte[] rawData;

            public Resource(uint _type, byte[] _data)
            {
                type = _type;
                data = _data;
                TypeName = Common.GetTypeName(type);
                (format, rawData) = Common.DecodeResource(data);
                FormatName = Common.GetFormatName(format);
            }

            public Resource(uint _type, uint _format, byte[] _rawData)
            {
                type = _type;
                format = _format;
                rawData = _rawData;
                TypeName = Common.GetTypeName(type);
                FormatName = Common.GetFormatName(format);
                data = Common.EncodeResource(rawData, format);
            }

            public int Size() => data.Length;

            public int RawSize() => rawData.Length;

            public ReadOnlySpan<byte> Data() => new ReadOnlySpan<byte>(data);

            public ReadOnlySpan<byte> RawData() => new ReadOnlySpan<byte>(rawData);

            public void ReplaceRawData(byte[] newRawData)
            {
                rawData = newRawData;
                data = Common.EncodeResource(rawData, format);
            }
        }

        private class AggResource
        {
            /// <summary>
            /// The first two bytes.
            /// </summary>
            public ushort Identifier { get; private set; }
            /// <summary>
            /// Indicates whether the virtual IDs are consecutive. If true, only the starting virtual ID is stored in the header. If false, each virtual ID is stored individually.
            /// </summary>
            public bool Flag1 { get; private set; }
            /// <summary>
            /// Indicates the number of bytes used for the offset. If true, offsets are stored as 4-byte values. If false, offsets are stored as 2-byte values.
            /// </summary>
            public bool Flag2 { get; private set; }
            /// <summary>
            /// Indicates the presence of type information. If true, the types of the resources are stored after the offsets table. If false, no type information is stored; the Type property of each resource is set to zero and has no effect.
            /// </summary>
            public bool Flag3 { get; private set; }
            public ushort ResourceCount { get; private set; }
            public int Size { get; private set; }
            private List<Resource> resources = [];
            private List<int> offsets = [];
            private List<int> virtualIds = [];

            public AggResource(ReadOnlySpan<byte> totalDataSpan)
            {
                ref byte startPos = ref MemoryMarshal.GetReference(totalDataSpan);
                if (totalDataSpan.Length >= 0x10)
                {
                    Identifier = Unsafe.ReadUnaligned<ushort>(ref startPos);
                    Flag1 = (Identifier & 0x8000) != 0;
                    Flag2 = (Identifier & 0x4000) != 0;
                    Flag3 = (Identifier & 0x2000) != 0;
                    ResourceCount = Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, 0x2));
                    if (ResourceCount == 0)
                    {
                        throw new InvalidDataException("Invalid header");
                    }
                    if (Flag1)
                    {
                        int startingVirtualId = Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, 0x4));
                        if (Flag2)
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                virtualIds.Add(startingVirtualId + i);
                                offsets.Add(Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x6 + (i * 4))));
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                virtualIds.Add(startingVirtualId + i);
                                offsets.Add(Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, 0x6 + (i * 2))));
                            }
                        }
                    }
                    else
                    {
                        if (Flag2)
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                int pos = 0x4 + (i * 6);
                                virtualIds.Add(Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, pos)));
                                offsets.Add(Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, pos + 2)));
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                int pos = 0x4 + (i * 4);
                                virtualIds.Add(Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, pos)));
                                offsets.Add(Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, pos + 2)));
                            }
                        }
                        if (virtualIds.Distinct().Count() != ResourceCount)
                        {
                            throw new InvalidDataException("Duplicate virtual IDs");
                        }
                    }
                    int offsetEnd = (ResourceCount * (Flag2 ? 0x4 : 0x2)) + (Flag1 ? 0x6 : (ResourceCount * 0x2) + 0x4);
                    Size = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, offsetEnd));
                    offsets.Add(Size);
                    if (Size != totalDataSpan.Length)
                    {
                        throw new InvalidDataException("TOC end mismatch!");
                    }
                    int typeStart = offsetEnd + 0x4;
                    if (typeStart + (Flag3 ? ResourceCount * 0x4 : 0x0) != offsets[0])
                    {
                        throw new InvalidDataException("TOC first offset and content start mismatch!");
                    }
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        if (offsets[i + 1] - offsets[i] < 4)
                        {
                            throw new InvalidDataException("TOC offsets invalid!");
                        }
                    }
                    if (Flag3)
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            resources.Add(new Resource(
                                _type: Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref startPos, typeStart + (i * 4))),
                                _data: totalDataSpan[offsets[i]..offsets[i + 1]].ToArray()
                            ));
                        }
                    }
                    else
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            resources.Add(new Resource(
                                _type: 0,
                                _data: totalDataSpan[offsets[i]..offsets[i + 1]].ToArray()
                            ));
                        }
                    }
                    offsets.RemoveAt(ResourceCount);
                }
                else
                {
                    throw new InvalidDataException("File is too short!");
                }
            }

            public AggResource(Stream input)
            {
                if (input != null && input.CanRead)
                {
                    using (BinaryReader reader = new BinaryReader(input, System.Text.Encoding.UTF8, true))
                    {
                        long start = reader.BaseStream.Position;
                        Identifier = reader.ReadUInt16();
                        Flag1 = (Identifier & 0x8000) != 0;
                        Flag2 = (Identifier & 0x4000) != 0;
                        Flag3 = (Identifier & 0x2000) != 0;
                        ResourceCount = reader.ReadUInt16();
                        if (ResourceCount == 0)
                        {
                            throw new InvalidDataException("Invalid header");
                        }
                        if (Flag1)
                        {
                            int startingVirtualId = reader.ReadUInt16();
                            if (Flag2)
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    virtualIds.Add(startingVirtualId + i);
                                    offsets.Add(reader.ReadInt32());
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    virtualIds.Add(startingVirtualId + i);
                                    offsets.Add(reader.ReadUInt16());
                                }
                            }
                        }
                        else
                        {
                            if (Flag2)
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    int pos = 0x4 + (i * 6);
                                    virtualIds.Add(reader.ReadUInt16());
                                    offsets.Add(reader.ReadInt32());
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    int pos = 0x4 + (i * 4);
                                    virtualIds.Add(reader.ReadUInt16());
                                    offsets.Add(reader.ReadUInt16());
                                }
                            }
                            if (virtualIds.Distinct().Count() != ResourceCount)
                            {
                                throw new InvalidDataException("Duplicate virtual IDs");
                            }
                        }
                        Size = reader.ReadInt32();
                        offsets.Add(Size);
                        // Check offsets
                        if ((Flag1 ? 0x6 : (ResourceCount * 0x2) + 0x4) + (ResourceCount * (Flag2 ? 0x4 : 0x2)) + (Flag3 ? ResourceCount * 0x4 : 0x0) + 0x4 != offsets[0])
                        {
                            throw new InvalidDataException("TOC first offset and content start mismatch!");
                        }
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            if (offsets[i + 1] - offsets[i] < 4)
                            {
                                throw new InvalidDataException("TOC offsets invalid!");
                            }
                        }
                        // Read type table (if present) and resources
                        if (Flag3)
                        {
                            uint[] typeList = new uint[ResourceCount];
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                typeList[i] = reader.ReadUInt32();
                            }
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                resources.Add(new Resource(
                                    _type: typeList[i],
                                    _data: reader.ReadBytes(offsets[i + 1] - offsets[i])
                                ));
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                resources.Add(new Resource(
                                    _type: 0,
                                    _data: reader.ReadBytes(offsets[i + 1] - offsets[i])
                                ));
                            }
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Input stream is null or not readable!");
                }
            }

            /// <summary>
            /// Gets the type of the resource at the specified index.
            /// </summary>
            public uint GetTypes(int index) => resources[index].Type;

            /// <summary>
            /// Gets the type name of the resource at the specified index.
            /// </summary>
            public string GetTypeName(int index) => resources[index].TypeName;

            /// <summary>
            /// Gets the format of the resource at the specified index.
            /// </summary>
            public uint GetFormat(int index) => resources[index].Format;

            /// <summary>
            /// Gets the format name of the resource at the specified index.
            /// </summary>
            public string GetFormatName(int index) => resources[index].FormatName;

            /// <summary>
            /// Gets the offset of the resource at the specified index.
            /// </summary>
            public int GetOffset(int index) => offsets[index];

            /// <summary>
            /// Gets the virtual ID of the resource at the specified index.
            /// </summary>
            public int GetVirtualId(int index) => virtualIds[index];

            /// <summary>
            /// Gets a copy of virtualIds. For performance reasons, do not call more than necessary.
            /// </summary>
            public int[] GetVirtualIds() => virtualIds.ToArray();

            /// <summary>
            /// Gets the encoded size of the resource at the specified index.
            /// </summary>
            public int GetSize(int index) => resources[index].Size();

            /// <summary>
            /// Gets the decoded data size of the resource at the specified index.
            /// </summary>
            public int GetRawSize(int index) => resources[index].RawSize();

            /// <summary>
            /// Gets the encoded data of the resource at the specified index.
            /// </summary>
            public ReadOnlySpan<byte> GetData(int index) => resources[index].Data();

            /// <summary>
            /// Gets the decoded data of the resource at the specified index.
            /// </summary>
            public ReadOnlySpan<byte> GetRawData(int index) => resources[index].RawData();

            /// <summary>
            /// Sets the virtual ID of the resource at the specified index. This operation is only supported when Flag1 is false.
            /// </summary>
            public void SetVirtualId(int index, int newVirtualId)
            {
                if (Flag1)
                {
                    throw new InvalidOperationException("Operation only supported when Flag1 is false!");
                }
                else
                {
                    if (virtualIds.Contains(newVirtualId))
                    {
                        throw new ArgumentException("Duplicate virtual ID!");
                    }
                    else
                    {
                        virtualIds[index] = newVirtualId;
                    }
                }
            }

            /// <summary>
            /// Shifts the virtual IDs of all resources whose virtual IDs lie within the lower and upper thresholds inclusive, by the specified amount. This operation is only supported when Flag1 is false.
            /// </summary>
            public void ShiftVirtualIds(int lowerThreshold, int upperThreshold, int shift)
            {
                if (Flag1)
                {
                    throw new InvalidOperationException("Operation only supported when Flag1 is false!");
                }
                else
                {
                    if (lowerThreshold >= 0 && upperThreshold > lowerThreshold)
                    {
                        // Check if this shifts at least one virtual ID and there exists at least one virtual ID greater than the upper threshold
                        if (shift > 0 && upperThreshold >= virtualIds.Min() && upperThreshold < virtualIds.Max())
                        {
                            IEnumerable<IGrouping<bool, int>> grps = virtualIds.GroupBy(x => (x <= upperThreshold));
                            if (grps.First(x => (x.Key == true)).Max() + shift >= grps.First(x => (x.Key == false)).Min())
                            {
                                throw new ArgumentException("Shift results in virtual ID overlap!");
                            }
                        }
                        else if (shift < 0)
                        {
                            // Check if this shifts at least one virtual ID and there exists at least one virtual ID smaller than the lower threshold
                            if (lowerThreshold <= virtualIds.Max() && lowerThreshold > virtualIds.Min())
                            {
                                IEnumerable<IGrouping<bool, int>> grps = virtualIds.GroupBy(x => (x >= lowerThreshold));
                                if (grps.First(x => (x.Key == true)).Min() + shift <= grps.First(x => (x.Key == false)).Max())
                                {
                                    throw new ArgumentException("Shift results in virtual ID overlap!");
                                }
                            }
                            // If the entire left tail of virtual IDs is shifted, check that the shift does not cause negative
                            else if (lowerThreshold <= virtualIds.Min())
                            {
                                if (virtualIds.Min() + shift < 0)
                                {
                                    throw new ArgumentException("Shift results in negative virtual ID!");
                                }
                            }
                        }
                        else if (shift == 0)
                        {
                            return;
                        }
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            if (virtualIds[i] >= lowerThreshold && virtualIds[i] <= upperThreshold)
                            {
                                virtualIds[i] += shift;
                            }
                        }
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException("Invalid parameters!");
                    }
                }
            }

            /// <summary>
            /// Sets the virtual IDs of all resources such that the first resource has the specified value. This operation is only supported when Flag1 is true.
            /// </summary>
            public void SetStartingVirtualId(int newStartingVirtualId)
            {
                if (Flag1)
                {
                    if (newStartingVirtualId >= 0)
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            virtualIds[i] = newStartingVirtualId + i;
                        }
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException("Starting virtual ID cannot be negative!");
                    }
                }
                else
                {
                    throw new InvalidOperationException("Operation only supported when Flag1 is true!");
                }
            }

            /// <summary>
            /// Changes the type of the resource at the specified index.
            /// </summary>
            public void ChangeResourceType(int index, uint newType)
            {
                if (index >= 0 && index < ResourceCount)
                {
                    if (Flag3)
                    {
                        if (newType == Constants.resourceTypeAgg || newType == Constants.resourceTypeKeyset)
                        {
                            throw new ArgumentException("Cannot use this type!");
                        }
                        else
                        {
                            resources[index].Type = newType;
                        }
                    }
                    else
                    {
                        throw new InvalidOperationException("No type when Flag3 is false!");
                    }
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Resource number out of range!");
                }
            }

            /// <summary>
            /// Changes the format of the resource at the specified index.
            /// </summary>
            public void ChangeResourceFormat(int index, uint newFormat)
            {
                if (index >= 0 && index < ResourceCount)
                {
                    int oldSize = resources[index].Size();
                    Resource replacement = new Resource(resources[index].Type, newFormat, resources[index].RawData().ToArray());
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    int newTotalSize = checked(Size + sizeChange);
                    if (!Flag2 && offsets[^1] + sizeChange > ushort.MaxValue)
                    {
                        throw new ArgumentException("New resource exceeds size limit!");
                    }

                    resources[index] = replacement;

                    // Update subsequent offsets
                    for (int i = index + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update Size
                    Size = newTotalSize;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Resource number out of range!");
                }
            }

            /// <summary>
            /// Replaces the decoded data of the resource at the specified index.
            /// </summary>
            public void ReplaceResourceRaw(int index, byte[] newRawData)
            {
                if (index >= 0 && index < ResourceCount)
                {
                    int oldSize = resources[index].Size();
                    Resource replacement = new Resource(resources[index].Type, resources[index].Format, newRawData);
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    int newTotalSize = checked(Size + sizeChange);
                    if (!Flag2 && offsets[^1] + sizeChange > ushort.MaxValue)
                    {
                        throw new ArgumentException("New resource exceeds size limit!");
                    }

                    resources[index] = replacement;

                    // Update subsequent offsets
                    for (int i = index + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update Size
                    Size = newTotalSize;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Resource number out of range!");
                }
            }

            /// <summary>
            /// Adds a new resource at the specified index with the specified virtual ID. If Flag1 is true, the specified virtualID has no effect and the next consecutive virtual ID is added to the end. If Flag1 is false, the specified virtualID is used.
            /// </summary>
            public void AddResourceRaw(int index, int virtualId, uint type, uint format, byte[] newRawData)
            {
                if (format != 1 && format != 2)
                {
                    throw new ArgumentException("Invalid format!");
                }
                if (type == Constants.resourceTypeAgg || type == Constants.resourceTypeKeyset)
                {
                    throw new ArgumentException("Adding the resource type is not supported");
                }
                if (index >= 0 && index < ResourceCount)
                {
                    Resource newResource = new Resource(type, format, newRawData);
                    int contentStartChange = (Flag1 ? 0 : 2) + (Flag2 ? 4 : 2) + (Flag3 ? 4 : 0);
                    int newResSize = newResource.Size();
                    int sizeChange = newResSize + contentStartChange;

                    // Check size overflow
                    int newTotalSize = checked(Size + sizeChange);
                    if (!Flag2 && offsets[^1] + sizeChange > ushort.MaxValue)
                    {
                        throw new ArgumentException("New resource exceeds size limit!");
                    }

                    // Insert virtual ID
                    if (Flag1)
                    {
                        virtualIds.Add(virtualIds[^1] + 1);
                    }
                    else
                    {
                        if (virtualIds.Contains(virtualId))
                        {
                            ShiftVirtualIds(virtualId, int.MaxValue, 1);
                        }
                        virtualIds.Insert(index, virtualId);
                    }

                    // Insert resource and adjust offsets
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] += contentStartChange;
                    }
                    offsets.Insert(index, offsets[index]);
                    resources.Insert(index, newResource);
                    ResourceCount += 1;
                    for (int i = index + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += newResSize;
                    }

                    // Update Size
                    Size = newTotalSize;
                }
                else if (index == ResourceCount)
                {
                    Resource newResource = new Resource(type, format, newRawData);
                    int contentStartChange = (Flag1 ? 0 : 2) + (Flag2 ? 4 : 2) + (Flag3 ? 4 : 0);

                    // Check size overflow
                    int newTotalSize = checked(Size + newResource.Size() + contentStartChange);
                    if (!Flag2 && Size + contentStartChange > ushort.MaxValue)
                    {
                        throw new ArgumentException("New resource exceeds size limit!");
                    }

                    // Insert virtual ID
                    if (Flag1)
                    {
                        virtualIds.Add(virtualIds[^1] + 1);
                    }
                    else
                    {
                        if (virtualIds.Contains(virtualId))
                        {
                            ShiftVirtualIds(virtualId, int.MaxValue, 1);
                        }
                        virtualIds.Add(virtualId);
                    }

                    // Insert resource and adjust offsets
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] += contentStartChange;
                    }
                    offsets.Add(offsets[^1] + resources[^1].Size());
                    resources.Add(newResource);
                    ResourceCount += 1;

                    // Update Size
                    Size = newTotalSize;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Resource number out of range!");
                }
            }

            /// <summary>
            /// Constructs the decoded resource as a byte array.
            /// </summary>
            public byte[] Construct()
            {
                byte[] result = new byte[Size];
                ref byte startPos = ref MemoryMarshal.GetArrayDataReference(result);

                // Construct header
                Unsafe.WriteUnaligned(ref startPos, Identifier);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x2), ResourceCount);

                if (Flag1)
                {
                    Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x4), (ushort)virtualIds[0]);
                    if (Flag2)
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x6 + (i * 4)), offsets[i]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x6 + (i * 2)), (ushort)offsets[i]);
                        }
                    }
                }
                else
                {
                    if (Flag2)
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            int pos = 0x4 + (i * 6);
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos), (ushort)virtualIds[i]);
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos + 2), offsets[i]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            int pos = 0x4 + (i * 4);
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos), (ushort)virtualIds[i]);
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos + 2), (ushort)offsets[i]);
                        }
                    }
                }
                int offsetEnd = (ResourceCount * (Flag2 ? 0x4 : 0x2)) + (Flag1 ? 0x6 : (ResourceCount * 0x2) + 0x4);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, offsetEnd), Size);
                int typeStart = offsetEnd + 0x4;
                if (Flag3)
                {
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, typeStart + (i * 4)), resources[i].Type);
                    }
                }
                // Construct data
                for (int i = 0; i < ResourceCount; i++)
                {
                    resources[i].Data().CopyTo(result.AsSpan(offsets[i], resources[i].Size()));
                }
                return result;
            }

            /// <summary>
            /// Writes the decoded resource to a stream.
            /// </summary>
            public void ConstructAndWrite(Stream target)
            {
                if (target != null && target.CanWrite)
                {
                    using (BinaryWriter writer = new BinaryWriter(target, System.Text.Encoding.UTF8, true))
                    {
                        // Construct header
                        writer.Write(Identifier);
                        writer.Write(ResourceCount);

                        if (Flag1)
                        {
                            writer.Write((ushort)virtualIds[0]);
                            if (Flag2)
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    writer.Write(offsets[i]);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    writer.Write((ushort)offsets[i]);
                                }
                            }
                        }
                        else
                        {
                            if (Flag2)
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    writer.Write((ushort)virtualIds[i]);
                                    writer.Write(offsets[i]);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ResourceCount; i++)
                                {
                                    writer.Write((ushort)virtualIds[i]);
                                    writer.Write((ushort)offsets[i]);
                                }
                            }
                        }
                        writer.Write(Size);
                        if (Flag3)
                        {
                            for (int i = 0; i < ResourceCount; i++)
                            {
                                writer.Write(resources[i].Type);
                            }
                        }
                        // Construct data
                        foreach (Resource res in resources)
                        {
                            writer.Write(res.Data());
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Target stream is null or not writable!");
                }
            }
        }

        private class DictResource
        {
            private OrderedDictionary<uint, int> dict = [];

            public DictResource(ReadOnlySpan<byte> totalDataSpan)
            {
                if (totalDataSpan.Length >= 0x1C)
                {
                    ref byte startPos = ref MemoryMarshal.GetReference(totalDataSpan);
                    uint count = Unsafe.ReadUnaligned<uint>(ref startPos);
                    if (totalDataSpan.Length == (count * 8) + 4)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            int entryPos = (i * 8) + 4;
                            dict.Add(Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref startPos, entryPos)), Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, entryPos + 4)));
                        }
                        if (!(dict.ContainsKey(Constants.dictKeyInitData) && dict.ContainsKey(Constants.dictKeyGameTocKeyset) && dict.ContainsKey(Constants.dictKeyObjectScriptCounts) && dict.ContainsKey(Constants.dictKeySpriteGluPackCount) && dict.ContainsKey(Constants.dictKeySpriteGluSpriteCount) && dict.ContainsKey(Constants.dictKeySpriteGluSpriteMapCount) && dict.ContainsKey(Constants.dictKeySpriteGluArchetypeCount) && dict.ContainsKey(Constants.dictKeySpriteGluBinaryGlobal) && dict.ContainsKey(Constants.dictKeySpriteGluBinaryArchetype000)))
                        {
                            throw new InvalidDataException("Dictionary does not contain required keys!");
                        }
                    }
                    else
                    {
                        throw new InvalidDataException("Invalid length!");
                    }
                }
                else
                {
                    throw new InvalidDataException("Data is too short!");
                }
            }

            public DictResource(Stream input)
            {
                if (input != null && input.CanRead)
                {
                    using (BinaryReader reader = new BinaryReader(input, System.Text.Encoding.UTF8, true))
                    {
                        uint count = reader.ReadUInt32();
                        if (count > 0)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                dict.Add(reader.ReadUInt32(), reader.ReadInt32());
                            }
                            if (!(dict.ContainsKey(Constants.dictKeyInitData) && dict.ContainsKey(Constants.dictKeyGameTocKeyset) && dict.ContainsKey(Constants.dictKeyObjectScriptCounts) && dict.ContainsKey(Constants.dictKeySpriteGluPackCount) && dict.ContainsKey(Constants.dictKeySpriteGluSpriteCount) && dict.ContainsKey(Constants.dictKeySpriteGluSpriteMapCount) && dict.ContainsKey(Constants.dictKeySpriteGluArchetypeCount) && dict.ContainsKey(Constants.dictKeySpriteGluBinaryGlobal) && dict.ContainsKey(Constants.dictKeySpriteGluBinaryArchetype000)))
                            {
                                throw new InvalidDataException("Dictionary does not contain required keys!");
                            }
                        }
                        else
                        {
                            throw new InvalidDataException("Invalid count!");
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Input stream is null or not readable!");
                }
            }

            /// <summary>
            /// Gets whether the specified key exists.
            /// </summary>
            public bool ContainsKey(uint key) => dict.ContainsKey(key);

            /// <summary>
            /// Gets the value corresponding to the specified key.
            /// </summary>
            public int GetValueByKey(uint key) => dict[key];

            /// <summary>
            /// Gets the key-value pair at the specified index.
            /// </summary>
            public KeyValuePair<uint, int> GetPairByIndex(int index) => dict.GetAt(index);

            /// <summary>
            /// Gets the collection of keys.
            /// </summary>
            public OrderedDictionary<uint, int>.KeyCollection GetKeys() => dict.Keys;

            /// <summary>
            /// Gets the collection of values.
            /// </summary>
            public OrderedDictionary<uint, int>.ValueCollection GetValues() => dict.Values;

            /// <summary>
            /// Gets the total number of dictionary entries.
            /// </summary>
            public int GetCount() => dict.Count;

            /// <summary>
            /// Gets the total decoded size of the resource.
            /// </summary>
            public int GetTotalSize() => (dict.Count * (sizeof(uint) + sizeof(int))) + sizeof(uint);

            /// <summary>
            /// Sets the value of the dictionary entry at the specified index.
            /// </summary>
            public void SetValue(int index, int value)
            {
                dict.SetAt(index, value);
            }

            /// <summary>
            /// Sets the value corresponding to the specified key.
            /// </summary>
            public void SetValueByKey(uint key, int value)
            {
                dict[key] = value;
            }

            /// <summary>
            /// Constructs the decoded resource as a byte array.
            /// </summary>
            public byte[] Construct()
            {
                byte[] result = new byte[GetTotalSize()];
                ref byte startPos = ref MemoryMarshal.GetArrayDataReference(result);
                Unsafe.WriteUnaligned(ref startPos, dict.Count);
                for (int i = 0; i < dict.Count; i++)
                {
                    int entryPos = (i * 8) + 4;
                    KeyValuePair<uint, int> pair = dict.GetAt(i);
                    Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, entryPos), pair.Key);
                    Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, entryPos + 4), pair.Value);
                }
                return result;
            }

            /// <summary>
            /// Writes the decoded resource to a stream.
            /// </summary>
            public void ConstructAndWrite(Stream target)
            {
                if (target != null && target.CanWrite)
                {
                    using (BinaryWriter writer = new BinaryWriter(target, System.Text.Encoding.UTF8, true))
                    {
                        writer.Write(dict.Count);
                        for (int i = 0; i < dict.Count; i++)
                        {
                            KeyValuePair<uint, int> pair = dict.GetAt(i);
                            writer.Write(pair.Key);
                            writer.Write(pair.Value);
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Target stream is null or not writable!");
                }
            }
        }

        private class KeysetResource
        {
            private List<uint> values = [];

            public KeysetResource(ReadOnlySpan<byte> totalDataSpan)
            {
                if (totalDataSpan.Length >= 0x6)
                {
                    ref byte startPos = ref MemoryMarshal.GetReference(totalDataSpan);
                    int count = Unsafe.ReadUnaligned<ushort>(ref startPos);
                    if (totalDataSpan.Length == (count * 4) + 2)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            values.Add(Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref startPos, (i * 4) + 2)));
                        }
                    }
                    else
                    {
                        throw new InvalidDataException("Invalid length!");
                    }
                }
                else
                {
                    throw new InvalidDataException("Data is too short!");
                }
            }

            public KeysetResource(Stream input)
            {
                if (input != null && input.CanRead)
                {
                    using (BinaryReader reader = new BinaryReader(input, System.Text.Encoding.UTF8, true))
                    {
                        int count = reader.ReadUInt16();
                        if (count > 0)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                values.Add(reader.ReadUInt32());
                            }
                        }
                        else
                        {
                            throw new InvalidDataException("Invalid count");
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Input stream is null or not readable!");
                }
            }

            /// <summary>
            /// Gets the item at the specified index.
            /// </summary>
            public uint GetValue(int index) => values[index];

            /// <summary>
            /// Gets a copy of the items. For performance reasons, do not call more than necessary.
            /// </summary>
            public uint[] GetAllValues() => values.ToArray();

            /// <summary>
            /// Gets the total number of items.
            /// </summary>
            public int GetCount() => values.Count;

            /// <summary>
            /// Gets the total decoded size of the resource.
            /// </summary>
            public int GetTotalSize() => (values.Count * sizeof(uint)) + sizeof(ushort);

            /// <summary>
            /// Sets the value at the specified index.
            /// </summary>
            public void SetValue(int index, uint value)
            {
                values[index] = value;
            }

            /// <summary>
            /// Constructs the decoded resource as a byte array.
            /// </summary>
            public byte[] Construct()
            {
                byte[] result = new byte[GetTotalSize()];
                ref byte startPos = ref MemoryMarshal.GetArrayDataReference(result);
                Unsafe.WriteUnaligned(ref startPos, (ushort)values.Count);
                for (int i = 0; i < values.Count; i++)
                {
                    Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, (i * 4) + 2), values[i]);
                }
                return result;
            }

            /// <summary>
            /// Writes the decoded resource to a stream.
            /// </summary>
            public void ConstructAndWrite(Stream target)
            {
                if (target != null && target.CanWrite)
                {
                    using (BinaryWriter writer = new BinaryWriter(target, System.Text.Encoding.UTF8, true))
                    {
                        writer.Write((ushort)values.Count);
                        for (int i = 0; i < values.Count; i++)
                        {
                            writer.Write(values[i]);
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Target stream is null or not writable!");
                }
            }
        }

        private class ObjectScriptCountsResource
        {
            private List<byte> counts = [];

            public ObjectScriptCountsResource(ReadOnlySpan<byte> totalDataSpan)
            {
                if (totalDataSpan.Length >= 0x2)
                {
                    ref byte startPos = ref MemoryMarshal.GetReference(totalDataSpan);
                    int count = Unsafe.ReadUnaligned<byte>(ref startPos);
                    if (totalDataSpan.Length == count + 1)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            counts.Add(Unsafe.ReadUnaligned<byte>(ref Unsafe.Add(ref startPos, i + 1)));
                        }
                    }
                    else
                    {
                        throw new InvalidDataException("Invalid length!");
                    }
                }
                else
                {
                    throw new InvalidDataException("Data is too short!");
                }
            }

            public ObjectScriptCountsResource(Stream input)
            {
                if (input != null && input.CanRead)
                {
                    using (BinaryReader reader = new BinaryReader(input, System.Text.Encoding.UTF8, true))
                    {
                        int count = reader.ReadByte();
                        if (count > 0)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                counts.Add(reader.ReadByte());
                            }
                        }
                        else
                        {
                            throw new InvalidDataException("Invalid count");
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Input stream is null or not readable!");
                }
            }

            /// <summary>
            /// Gets the count at the specified index.
            /// </summary>
            public byte GetCount(int index) => counts[index];

            /// <summary>
            /// Gets a copy of the counts. For performance reasons, do not call more than necessary.
            /// </summary>
            public byte[] GetAllCounts() => counts.ToArray();

            /// <summary>
            /// Gets the total number of counts.
            /// </summary>
            public int GetCountNumber() => counts.Count;

            /// <summary>
            /// Gets the total decoded size of the resource.
            /// </summary>
            public int GetTotalSize() => counts.Count + sizeof(byte);

            /// <summary>
            /// Sets the count at the specified index.
            /// </summary>
            public void SetCount(int index, byte count)
            {
                counts[index] = count;
            }

            /// <summary>
            /// Constructs the decoded resource as a byte array.
            /// </summary>
            public byte[] Construct()
            {
                byte[] result = new byte[GetTotalSize()];
                ref byte startPos = ref MemoryMarshal.GetArrayDataReference(result);
                Unsafe.WriteUnaligned(ref startPos, (byte)counts.Count);
                for (int i = 0; i < counts.Count; i++)
                {
                    Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, i + 1), counts[i]);
                }
                return result;
            }

            /// <summary>
            /// Writes the decoded resource to a stream.
            /// </summary>
            public void ConstructAndWrite(Stream target)
            {
                if (target != null && target.CanWrite)
                {
                    using (BinaryWriter writer = new BinaryWriter(target, System.Text.Encoding.UTF8, true))
                    {
                        writer.Write((byte)counts.Count);
                        for (int i = 0; i < counts.Count; i++)
                        {
                            writer.Write(counts[i]);
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Target stream is null or not writable!");
                }
            }
        }

        private byte byteFive = 0;
        private byte byteSix = 0;
        private byte byteSeven = 0;
        public int HeaderSize { get; private set; } = 0;
        public int RleCount { get; private set; } = 0;
        public int ResourceCount { get; private set; } = 0;
        public int TableStart { get; private set; } = 0;
        public int ContentStart { get; private set; } = 0;
        public int ContentSize { get; private set; } = 0;

        private byte[] addHeaderBytes = [];
        private List<RLEEntry> rleEntries = [];
        private List<Resource> resources = [];
        private List<int> offsets = [];

        private int dictResId = -1;
        public int DictResId
        {
            get
            {
                return dictResId;
            }
            set
            {
                // If set value is different, attempt to reinitialize dictRes, which checks for validity
                if (value != dictResId)
                {
                    dictRes = new DictResource(resources[value].RawData());
                    RemoveEnhanced(false);
                    dictResId = value;
                }
            }
        }
        private DictResource? dictRes = null;
        public bool IsEnhanced { get; private set; } = false;
        public int GameTocKeysetIndexInList { get; private set; } = -1;
        private AggResource? aggResource = null;
        private List<int> keysetResourceIds = [];
        private List<KeysetResource> keysetResources = [];
        public int NamedSectionsRleIndex { get; private set; } = -1;
        public int ObjectScriptCountsResId { get; private set; } = -1;
        private ObjectScriptCountsResource? objectScriptCountsResource = null;

        public ResourceFile(byte[] totalData)
        {
            ReadOnlySpan<byte> totalDataSpan = new ReadOnlySpan<byte>(totalData);
            ref byte startPos = ref MemoryMarshal.GetReference(totalDataSpan);
            if (totalDataSpan.Length >= 0x3C)
            {
                if (!totalDataSpan[0x0..0x5].SequenceEqual(new byte[] { 0x46, 0x47, 0x49, 0x42, 0x01 }) || (totalDataSpan[0x6] & 0x80) == 0)
                {
                    throw new InvalidDataException("Incorrect starting bytes!");
                }
                byteFive = totalDataSpan[0x5];
                byteSix = totalDataSpan[0x6];
                byteSeven = totalDataSpan[0x7];

                HeaderSize = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x8));
                RleCount = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0xC));
                TableStart = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x10));
                ResourceCount = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x14));
                ContentStart = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x18));
                ContentSize = Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, 0x1C));
                if (HeaderSize < 0x20 || RleCount <= 0 || TableStart < 0x28 || ResourceCount <= 0 || ContentStart < 0x38 || ContentSize < 4)
                {
                    throw new InvalidDataException("Invalid header!");
                }
                addHeaderBytes = totalDataSpan[0x20..HeaderSize].ToArray();

                // Check for inconsistencies
                if (ContentStart - TableStart < 0x10)
                {
                    throw new InvalidDataException("TOC must have at least one entry!");
                }
                if (ResourceCount * 8 != (ContentStart - TableStart - 8))
                {
                    throw new InvalidDataException("TOC length and resource count mismatch!");
                }
                if (TableStart - HeaderSize != RleCount * 8)
                {
                    throw new InvalidDataException("Additional header items mismatch!");
                }
                if ((ContentSize + ContentStart) != totalDataSpan.Length)
                {
                    throw new InvalidDataException("Content Size + TOC and file size mismatch!");
                }
                if (Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, ContentStart - 0x8)) != 0)
                {
                    throw new InvalidDataException("TOC end invalid!");
                }
                if (Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, ContentStart - 0x4)) != totalDataSpan.Length)
                {
                    throw new InvalidDataException("TOC end mismatch!");
                }

                // Read and check RLE entries
                for (int i = 0; i < RleCount; i++)
                {
                    int pos = HeaderSize + (i * 8);
                    rleEntries.Add(new RLEEntry(Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, pos)), Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, pos + 0x4)), Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref startPos, pos + 0x6))));
                }
                if (rleEntries[0].startingId != 0 || rleEntries[^1].startingId + rleEntries[^1].count != ResourceCount)
                {
                    throw new InvalidDataException("Invalid RLE entries!");
                }
                for (int i = 0; i < RleCount - 1; i++)
                {
                    if (rleEntries[i + 1].startingId - rleEntries[i].startingId != rleEntries[i].count)
                    {
                        throw new InvalidDataException("Invalid RLE entries!");
                    }
                }
                for (int i = 0; i < RleCount; i++)
                {
                    if (rleEntries[i].count <= 0)
                    {
                        throw new InvalidDataException("Invalid RLE entries!");
                    }
                    int vid = rleEntries[i].startingVirtualId;
                    int minVid = vid + rleEntries[i].count;
                    if (rleEntries.Exists(x => (x.startingVirtualId > vid && x.startingVirtualId < minVid)) || rleEntries.Count(x => (x.startingVirtualId == vid)) != 1)
                    {
                        throw new InvalidDataException("Invalid RLE entries!");
                    }
                }

                // Read offsets from TOC
                for (int i = 0; i <= ResourceCount; i++)
                {
                    int num = TableStart + (i * 8);
                    offsets.Add(Unsafe.ReadUnaligned<int>(ref Unsafe.Add(ref startPos, num + 0x4)));
                }
                if (offsets[0] != ContentStart)
                {
                    throw new InvalidDataException("TOC first offset and content start mismatch!");
                }
                for (int i = 0; i < ResourceCount; i++)
                {
                    // Ensure offsets in TOC increase by at least 4
                    if (offsets[i + 1] - offsets[i] < 4)
                    {
                        throw new InvalidDataException("TOC offsets invalid!");
                    }
                    resources.Add(new Resource(
                        _type: Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref startPos, TableStart + (i * 8))),
                        _data: totalDataSpan[offsets[i]..offsets[i + 1]].ToArray()
                    ));
                }
                offsets.RemoveAt(ResourceCount);
            }
            else
            {
                throw new InvalidDataException("File is too short!");
            }
        }

        public ResourceFile(Stream input)
        {
            if (input != null && input.CanRead)
            {
                using (BinaryReader reader = new BinaryReader(input, System.Text.Encoding.UTF8, true))
                {
                    if (!reader.ReadBytes(5).SequenceEqual(new byte[] { 0x46, 0x47, 0x49, 0x42, 0x01 }))
                    {
                        throw new InvalidDataException("Incorrect starting bytes!");
                    }
                    byteFive = reader.ReadByte();
                    byteSix = reader.ReadByte();
                    byteSeven = reader.ReadByte();
                    if ((byteSix & 0x80) == 0)
                    {
                        throw new InvalidDataException("Incorrect starting bytes!");
                    }
                    HeaderSize = reader.ReadInt32();
                    RleCount = reader.ReadInt32();
                    TableStart = reader.ReadInt32();
                    ResourceCount = reader.ReadInt32();
                    ContentStart = reader.ReadInt32();
                    ContentSize = reader.ReadInt32();
                    if (HeaderSize < 0x20 || RleCount <= 0 || TableStart < 0x28 || ResourceCount <= 0 || ContentStart < 0x38 || ContentSize < 4)
                    {
                        throw new InvalidDataException("Invalid header!");
                    }
                    addHeaderBytes = reader.ReadBytes(HeaderSize - 0x20);

                    // Check for inconsistencies (first 3 of 6)
                    if (ContentStart - TableStart < 0x10)
                    {
                        throw new InvalidDataException("TOC must have at least one entry!");
                    }
                    if (ResourceCount * 8 != (ContentStart - TableStart - 8))
                    {
                        throw new InvalidDataException("TOC length and resource count mismatch!");
                    }
                    if (TableStart - HeaderSize != RleCount * 8)
                    {
                        throw new InvalidDataException("Additional header items mismatch!");
                    }

                    // Read and check RLE entries
                    for (int i = 0; i < RleCount; i++)
                    {
                        int pos = HeaderSize + (i * 8);
                        rleEntries.Add(new RLEEntry(reader.ReadInt32(), reader.ReadUInt16(), reader.ReadUInt16()));
                    }
                    if (rleEntries[0].startingId != 0 || rleEntries[^1].startingId + rleEntries[^1].count != ResourceCount)
                    {
                        throw new InvalidDataException("Invalid RLE entries!");
                    }
                    for (int i = 0; i < RleCount - 1; i++)
                    {
                        if (rleEntries[i + 1].startingId - rleEntries[i].startingId != rleEntries[i].count)
                        {
                            throw new InvalidDataException("Invalid RLE entries!");
                        }
                    }
                    for (int i = 0; i < RleCount; i++)
                    {
                        if (rleEntries[i].count <= 0)
                        {
                            throw new InvalidDataException("Invalid RLE entries!");
                        }
                        int vid = rleEntries[i].startingVirtualId;
                        int minVid = vid + rleEntries[i].count;
                        if (rleEntries.Exists(x => (x.startingVirtualId > vid && x.startingVirtualId < minVid)) || rleEntries.Count(x => (x.startingVirtualId == vid)) != 1)
                        {
                            throw new InvalidDataException("Invalid RLE entries!");
                        }
                    }

                    // Read TOC
                    uint[] typeList = new uint[ResourceCount + 1];
                    for (int i = 0; i <= ResourceCount; i++)
                    {
                        typeList[i] = reader.ReadUInt32();
                        offsets.Add(reader.ReadInt32());
                    }
                    // Check for inconsistencies (4 and 5)
                    if (offsets[0] != ContentStart)
                    {
                        throw new InvalidDataException("TOC first offset and content start mismatch!");
                    }
                    if (typeList[^1] != 0)
                    {
                        throw new InvalidDataException("TOC end invalid!");
                    }
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        // Ensure offsets in TOC increase by at least 4
                        if (offsets[i + 1] - offsets[i] < 4)
                        {
                            throw new InvalidDataException("TOC offsets invalid!");
                        }
                        resources.Add(new Resource(
                            _type: typeList[i],
                            _data: reader.ReadBytes(offsets[i + 1] - offsets[i])
                        ));
                    }
                    // Check for inconsistencies (6)
                    // The previous checks already guarantee that offsets[0] = ContentStart = HeaderSize + (RleCount * 8) + (ResourceCount * 8) + 8.
                    // Therefore, by definition, the number of bytes read is (HeaderSize + (RleCount * 8) + (ResourceCount * 8) + 8 + (offsets[^1] - offsets[0])) = offsets[^1].
                    // Therefore, unlike the constructor with the total array, there is no independent size value to check; the only variable left to check is ContentSize.
                    if ((ContentSize + ContentStart) != offsets[^1])
                    {
                        throw new InvalidDataException("Content Size + TOC and file size mismatch!");
                    }
                    offsets.RemoveAt(ResourceCount);
                }
            }
            else
            {
                throw new ArgumentException("Input stream is null or not readable!");
            }
        }

        /// <summary>
        /// Gets the starting virtual ID of the RLE block at the specified index.
        /// </summary>
        public int GetRleEntryStartingVirtualId(int index) => rleEntries[index].startingVirtualId;

        /// <summary>
        /// Gets the resource count of the RLE block at the specified index.
        /// </summary>
        public ushort GetRleEntryCount(int index) => rleEntries[index].count;

        /// <summary>
        /// Gets the starting resource index of the RLE block at the specified index.
        /// </summary>
        public ushort GetRleEntryStartingId(int index) => rleEntries[index].startingId;

        /// <summary>
        /// Gets the type of the resource at the specified index.
        /// </summary>
        public uint GetTypes(int index) => resources[index].Type;

        /// <summary>
        /// Gets the type name of the resource at the specified index.
        /// </summary>
        public string GetTypeName(int index) => resources[index].TypeName;

        /// <summary>
        /// Gets the format of the resource at the specified index.
        /// </summary>
        public uint GetFormat(int index) => resources[index].Format;

        /// <summary>
        /// Gets the format name of the resource at the specified index.
        /// </summary>
        public string GetFormatName(int index) => resources[index].FormatName;

        /// <summary>
        /// Gets the offset of the resource at the specified index.
        /// </summary>
        public int GetOffset(int index) => offsets[index];

        /// <summary>
        /// Gets the encoded size of the resource at the specified index.
        /// </summary>
        public int GetSize(int index) => resources[index].Size();

        /// <summary>
        /// Gets the decoded data size of the resource at the specified index.
        /// </summary>
        public int GetRawSize(int index) => resources[index].RawSize();

        /// <summary>
        /// Gets the encoded data of the resource at the specified index.
        /// </summary>
        public ReadOnlySpan<byte> GetData(int index) => resources[index].Data();

        /// <summary>
        /// Gets the decoded data of the resource at the specified index.
        /// </summary>
        public ReadOnlySpan<byte> GetRawData(int index) => resources[index].RawData();

        /// <summary>
        /// Gets the total size of the file.
        /// </summary>
        public int GetTotalSize() => ContentStart + ContentSize;

        /// <summary>
        /// Calculates the virtual ID of the resource at the specified index.
        /// </summary>
        public int RealToVirtualId(int index)
        {
            RLEEntry ent = rleEntries.Where(x => (x.startingId <= index)).MaxBy(x => x.startingId);
            int displacement = index - ent.startingId;
            return ent.startingVirtualId + displacement;
        }

        /// <summary>
        /// Calculates the resource index from the specified virtual ID. If the specified virtual ID does not correspond to any resource, -1 is returned.
        /// </summary>
        public int VirtualToRealId(int input)
        {
            // int virtualId = Common.GetRealId(input);
            RLEEntry ent = rleEntries.Where(x => (x.startingVirtualId <= input)).MaxBy(x => x.startingVirtualId);
            int displacement = input - ent.startingVirtualId;
            if (displacement < ent.count)
            {
                return ent.startingId + displacement;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// Gets all virtual IDs used and returns them as an array. If IsEnhanced is true, the virtual IDs of aggResource are also included. For performance reasons, do not call more than necessary.
        /// </summary>
        public int[] GetAllVirtualIds(bool includeAgg)
        {
            if (IsEnhanced && includeAgg)
            {
                List<int> result = new List<int>(ResourceCount + aggResource.ResourceCount);
                for (int i = 0; i < RleCount; i++)
                {
                    result.AddRange(Enumerable.Range(rleEntries[i].startingVirtualId, rleEntries[i].count));
                }
                result.AddRange(aggResource.GetVirtualIds());
                return result.ToArray();
            }
            else
            {
                List<int> result = new List<int>(ResourceCount);
                for (int i = 0; i < RleCount; i++)
                {
                    result.AddRange(Enumerable.Range(rleEntries[i].startingVirtualId, rleEntries[i].count));
                }
                return result.ToArray();
            }
        }

        /// <summary>
        /// Gets the starting real ID, virtual ID and number of resources in the specified named section, accounting for empty sections. Since an empty section still comprises one empty placeholder resource, for empty sections, the number of resources is not equal to the starting virtual ID of the next section minus the starting virtual ID of the current section.
        /// </summary>
        public (int, int, int) GetSectionInfo(int namedSection)
        {
            int lastNamedSection = objectScriptCountsResource.GetCountNumber() + 4;
            if (namedSection == lastNamedSection)
            {
                return (ObjectScriptCountsResId, Common.GetSmallestFifteenBits(dictRes.GetValueByKey(Constants.dictKeyObjectScriptCounts)), 1);
            }
            else if (namedSection >= 0 && namedSection < lastNamedSection)
            {
                int sectionStartingVirtualId = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection));
                int sectionStartingRealId = VirtualToRealId(sectionStartingVirtualId);
                int virtualIdJump = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection + 1)) - sectionStartingVirtualId;
                if (virtualIdJump == 1 && resources[sectionStartingRealId].Type == Constants.resourceTypeData && resources[sectionStartingRealId].Format == 2 && resources[sectionStartingRealId].RawSize() == 0)
                {
                    return (sectionStartingRealId, sectionStartingVirtualId, 0);
                }
                else
                {
                    return (sectionStartingRealId, sectionStartingVirtualId, virtualIdJump);
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException($"Invalid named section: {namedSection}!");
            }
        }

        /// <summary>
        /// Gets the number of resources in aggResource.
        /// </summary>
        public int GetAggResourceCount() => aggResource.ResourceCount;

        /// <summary>
        /// Gets the specified Flag of aggResource.
        /// </summary>
        public bool GetAggFlag(int flagIndex)
        {
            return flagIndex switch
            {
                1 => aggResource.Flag1,
                2 => aggResource.Flag2,
                3 => aggResource.Flag3,
                _ => throw new ArgumentOutOfRangeException($"Invalid flag: {flagIndex}! Must be 1, 2 or 3."),
            };
        }

        /// <summary>
        /// Gets the type of the resource in aggResource at the specified index.
        /// </summary>
        public uint GetTypesInAgg(int index) => aggResource.GetTypes(index);

        /// <summary>
        /// Gets the type name of the resource in aggResource at the specified index.
        /// </summary>
        public string GetTypeNameInAgg(int index) => aggResource.GetTypeName(index);

        /// <summary>
        /// Gets the format of the resource in aggResource at the specified index.
        /// </summary>
        public uint GetFormatInAgg(int index) => aggResource.GetFormat(index);

        /// <summary>
        /// Gets the format name of the resource in aggResource at the specified index.
        /// </summary>
        public string GetFormatNameInAgg(int index) => aggResource.GetFormatName(index);

        /// <summary>
        /// Gets the offset of the resource in aggResource at the specified index.
        /// </summary>
        public int GetOffsetInAgg(int index) => aggResource.GetOffset(index);

        /// <summary>
        /// Gets the encoded size of the resource in aggResource at the specified index.
        /// </summary>
        public int GetSizeInAgg(int index) => aggResource.GetSize(index);

        /// <summary>
        /// Gets the decoded data size of the resource in aggResource at the specified index.
        /// </summary>
        public int GetRawSizeInAgg(int index) => aggResource.GetRawSize(index);

        /// <summary>
        /// Gets the encoded data of the resource in aggResource at the specified index.
        /// </summary>
        public ReadOnlySpan<byte> GetDataInAgg(int index) => aggResource.GetData(index);

        /// <summary>
        /// Gets the decoded data of the resource in aggResource at the specified index.
        /// </summary>
        public ReadOnlySpan<byte> GetRawDataInAgg(int index) => aggResource.GetRawData(index);

        /// <summary>
        /// Gets a copy of virtualIds in aggResource. For performance reasons, do not call more than necessary.
        /// </summary>
        public int[] GetAggVirtualIds() => aggResource.GetVirtualIds();

        /// <summary>
        /// Gets whether dictRes contains the specified key.
        /// </summary>
        public bool GetDictContainsKey(uint key) => dictRes.ContainsKey(key);

        /// <summary>
        /// Gets the number of entries in dictRes.
        /// </summary>
        public int GetDictItemCount() => dictRes.GetCount();

        /// <summary>
        /// Gets the key-value pair of dictRes at the specified index.
        /// </summary>
        public KeyValuePair<uint, int> GetPairByIndex(int index) => dictRes.GetPairByIndex(index);

        /// <summary>
        /// Gets the value of dictRes by the specified key.
        /// </summary>
        public int GetDictValueByKey(uint key) => dictRes.GetValueByKey(key);

        /// <summary>
        /// Gets the total number of keyset resources.
        /// </summary>
        public int GetNumberOfKeysets() => keysetResourceIds.Count;

        /// <summary>
        /// Gets a copy of the keyset resource IDs. For performance reasons, do not call more than necessary.
        /// </summary>
        public int[] GetKeysetResourceIds() => keysetResourceIds.ToArray();

        /// <summary>
        /// Gets the total number of items in the specified keyset resource.
        /// </summary>
        public int GetKeysetItemCount(int keysetNumber) => keysetResources[keysetNumber].GetCount();

        /// <summary>
        /// Gets the item at the specified index in the specified keyset resource.
        /// </summary>
        public uint GetKeysetItem(int keysetNumber, int index) => keysetResources[keysetNumber].GetValue(index);

        /// <summary>
        /// Gets the total number of items in objectScriptCountsResource.
        /// </summary>
        public int GetObjectScriptCountsItemCount() => objectScriptCountsResource.GetCountNumber();

        /// <summary>
        /// Gets the count at the specified index in objectScriptCountsResource.
        /// </summary>
        public int GetObjectScriptCount(int index) => objectScriptCountsResource.GetCount(index);

        /// <summary>
        /// Sets the params in dictRes.
        /// </summary>
        public void SetDictSpriteGluParams(int packCount, int spriteCount, int spriteMapCount, int archetypeCount)
        {
            if (packCount < 0 || spriteCount < 0 || spriteMapCount < 0 || archetypeCount < 0)
            {
                throw new ArgumentOutOfRangeException("Params cannot be negative!");
            }
            dictRes.SetValueByKey(Constants.dictKeySpriteGluPackCount, packCount);
            dictRes.SetValueByKey(Constants.dictKeySpriteGluSpriteCount, spriteCount);
            dictRes.SetValueByKey(Constants.dictKeySpriteGluSpriteMapCount, spriteMapCount);
            dictRes.SetValueByKey(Constants.dictKeySpriteGluArchetypeCount, archetypeCount);
            resources[dictResId].ReplaceRawData(dictRes.Construct());
        }

        /// <summary>
        /// Changes the type of the resource at the specified index.
        /// </summary>
        public void ChangeResourceType(int index, uint newType)
        {
            if (index >= 0 && index < ResourceCount)
            {
                if (IsEnhanced)
                {
                    if (index == 0 || index == dictResId || keysetResourceIds.Contains(index) || index == ObjectScriptCountsResId)
                    {
                        throw new InvalidOperationException("This modification is not supported in self-consistent mode!");
                    }
                    else if (newType == Constants.resourceTypeAgg || newType == Constants.resourceTypeKeyset)
                    {
                        throw new ArgumentException("This type cannot be used in self-consistent mode!");
                    }
                    else
                    {
                        int shiftVtoR = rleEntries[NamedSectionsRleIndex].startingId - rleEntries[NamedSectionsRleIndex].startingVirtualId;
                        for (int i = 0; i < objectScriptCountsResource.GetCountNumber(); i++)
                        {
                            if (index == Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(i)) + shiftVtoR && objectScriptCountsResource.GetCount(i) == 0)
                            {
                                throw new ArgumentException("This modification is not supported in self-consistent mode!");
                            }
                        }
                        resources[index].Type = newType;
                    }
                }
                else
                {
                    resources[index].Type = newType;
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Resource number out of range!");
            }
        }

        /// <summary>
        /// Changes the format of the resource at the specified index.
        /// </summary>
        public void ChangeResourceFormat(int index, uint newFormat)
        {
            if (index >= 0 && index < ResourceCount)
            {
                if (IsEnhanced)
                {
                    if (index == 0 || index == dictResId || keysetResourceIds.Contains(index) || index == ObjectScriptCountsResId)
                    {
                        throw new ArgumentException("This modification is not supported in self-consistent mode!");
                    }
                    else
                    {
                        int shiftVtoR = rleEntries[NamedSectionsRleIndex].startingId - rleEntries[NamedSectionsRleIndex].startingVirtualId;
                        for (int i = 0; i < objectScriptCountsResource.GetCountNumber(); i++)
                        {
                            if (index == Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(i)) + shiftVtoR && objectScriptCountsResource.GetCount(i) == 0)
                            {
                                throw new ArgumentException("This modification is not supported in self-consistent mode!");
                            }
                        }
                        int oldSize = resources[index].Size();
                        Resource replacement = new Resource(resources[index].Type, newFormat, resources[index].RawData().ToArray());
                        int sizeChange = replacement.Size() - oldSize;

                        // Check size overflow
                        _ = checked(ContentStart + ContentSize + sizeChange);

                        resources[index] = replacement;

                        // Update subsequent offsets
                        for (int i = index + 1; i < ResourceCount; i++)
                        {
                            offsets[i] += sizeChange;
                        }
                        // Update contentSize
                        ContentSize += sizeChange;
                    }
                }
                else
                {
                    int oldSize = resources[index].Size();
                    Resource replacement = new Resource(resources[index].Type, newFormat, resources[index].RawData().ToArray());
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    _ = checked(ContentStart + ContentSize + sizeChange);

                    resources[index] = replacement;

                    // Update subsequent offsets
                    for (int i = index + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update contentSize
                    ContentSize += sizeChange;
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Resource number out of range!");
            }
        }

        /// <summary>
        /// Replaces the decoded data of the resource at the specified index.
        /// </summary>
        public void ReplaceResourceRaw(int index, byte[] newRawData)
        {
            if (index >= 0 && index < ResourceCount)
            {
                if (IsEnhanced)
                {
                    if (index == 0 || index == dictResId || keysetResourceIds.Contains(index) || index == ObjectScriptCountsResId)
                    {
                        throw new ArgumentException("This modification is not supported in self-consistent mode!");
                    }
                    else
                    {
                        int shiftVtoR = rleEntries[NamedSectionsRleIndex].startingId - rleEntries[NamedSectionsRleIndex].startingVirtualId;
                        for (int i = 0; i < objectScriptCountsResource.GetCountNumber(); i++)
                        {
                            if (index == Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(i)) + shiftVtoR && objectScriptCountsResource.GetCount(i) == 0)
                            {
                                throw new ArgumentException("This modification is not supported in self-consistent mode!");
                            }
                        }
                        int oldSize = resources[index].Size();
                        Resource replacement = new Resource(resources[index].Type, resources[index].Format, newRawData);
                        int sizeChange = replacement.Size() - oldSize;

                        // Check size overflow
                        _ = checked(ContentStart + ContentSize + sizeChange);

                        resources[index] = replacement;

                        // Update subsequent offsets
                        for (int i = index + 1; i < ResourceCount; i++)
                        {
                            offsets[i] += sizeChange;
                        }
                        // Update contentSize
                        ContentSize += sizeChange;
                    }
                }
                else
                {
                    int oldSize = resources[index].Size();
                    Resource replacement = new Resource(resources[index].Type, resources[index].Format, newRawData);
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    _ = checked(ContentStart + ContentSize + sizeChange);

                    resources[index] = replacement;

                    // Update subsequent offsets
                    for (int i = index + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update contentSize
                    ContentSize += sizeChange;
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Resource number out of range!");
            }
        }

        /// <summary>
        /// Adds a resource of the specified parameters to the specified named section at the specified position.
        /// </summary>
        public void AddResourceToNamedSection(int namedSection, int posWithinSection, uint type, uint format, byte[] newRawData)
        {
            if (IsEnhanced)
            {
                // Determine the position to insert the new resource based on the specified named section and position within that section
                int numObjSections = objectScriptCountsResource.GetCountNumber();
                //int numNamedSections = numObjSections + 5; // N + 5
                if (namedSection < 0 || namedSection >= numObjSections + 4 || posWithinSection < 0)
                {
                    throw new ArgumentOutOfRangeException("Invalid section number or position within section!");
                }
                if (format != 1 && format != 2)
                {
                    throw new ArgumentOutOfRangeException("Invalid format!");
                }
                if (type == Constants.resourceTypeAgg || type == Constants.resourceTypeKeyset)
                {
                    throw new ArgumentException("Adding the resource type is not supported");
                }
                int sectionStartingVirtualId = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection));
                int virtualIdJump = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection + 1)) - sectionStartingVirtualId;
                int sectionStartingRealId = VirtualToRealId(sectionStartingVirtualId);

                if (virtualIdJump == 1 && resources[sectionStartingRealId].Type == Constants.resourceTypeData && resources[sectionStartingRealId].Format == 2 && resources[sectionStartingRealId].RawSize() == 0 && ((namedSection < numObjSections && objectScriptCountsResource.GetCount(namedSection) == 0) || namedSection >= numObjSections))
                {
                    // Empty section, replace the existing empty resource instead of inserting a new one
                    if (namedSection >= 0 && namedSection < numObjSections)
                    {
                        objectScriptCountsResource.SetCount(namedSection, 1);
                    }
                    int oldSize = resources[sectionStartingRealId].Size();
                    Resource replacement = new Resource(type, format, newRawData);
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    _ = checked(ContentStart + ContentSize + sizeChange);

                    resources[sectionStartingRealId] = replacement;

                    // Update subsequent offsets
                    for (int i = sectionStartingRealId + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update contentSize
                    ContentSize += sizeChange;
                }
                else
                {
                    // Insert new resource and update all values
                    int realPosWithinSection = Math.Min(posWithinSection, virtualIdJump);
                    int insertionVirtualId = sectionStartingVirtualId + realPosWithinSection;
                    int insertionRealId = sectionStartingRealId + realPosWithinSection;
                    // Update dict
                    foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                    {
                        int value = dictRes.GetValueByKey(key);
                        if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                        {
                            dictRes.SetValueByKey(key, value + 1);
                        }
                    }
                    resources[dictResId].ReplaceRawData(dictRes.Construct());

                    // Update AggResource
                    if (aggResource.Flag1)
                    {
                        int aggStartingVirtualId = aggResource.GetVirtualId(0);
                        if (aggStartingVirtualId >= insertionVirtualId)
                        {
                            aggResource.SetStartingVirtualId(aggStartingVirtualId + 1);
                        }
                    }
                    else
                    {
                        aggResource.ShiftVirtualIds(insertionVirtualId, int.MaxValue, 1);
                    }
                    resources[0].ReplaceRawData(aggResource.Construct());

                    // Update keyset resources
                    for (int i = 0; i < keysetResources.Count; i++)
                    {
                        int count = keysetResources[i].GetCount();
                        for (int j = 0; j < count; j++)
                        {
                            uint value = keysetResources[i].GetValue(j);
                            if (Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                            {
                                keysetResources[i].SetValue(j, value + 1);
                            }
                        }
                        resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                    }

                    // Update object script counts
                    if (namedSection < numObjSections)
                    {
                        objectScriptCountsResource.SetCount(namedSection, (byte)(objectScriptCountsResource.GetCount(namedSection) + 1));
                        resources[ObjectScriptCountsResId].ReplaceRawData(objectScriptCountsResource.Construct());
                    }

                    // Update RLE
                    for (int i = 0; i < RleCount; i++)
                    {
                        RLEEntry entry = rleEntries[i];
                        if (i == NamedSectionsRleIndex)
                        {
                            entry.count += 1;
                        }
                        else
                        {
                            if (entry.startingVirtualId > insertionVirtualId)
                            {
                                entry.startingVirtualId += 1;
                            }
                            if (entry.startingId > insertionRealId)
                            {
                                entry.startingId += 1;
                            }
                        }
                        rleEntries[i] = entry;
                    }

                    if (dictResId >= insertionRealId)
                    {
                        dictResId += 1;
                    }
                    for (int i = 0; i < keysetResourceIds.Count; i++)
                    {
                        if (keysetResourceIds[i] >= insertionRealId)
                        {
                            keysetResourceIds[i] += 1;
                        }
                    }
                    ObjectScriptCountsResId += 1;

                    resources.Insert(insertionRealId, new Resource(type, format, newRawData));

                    ResourceCount += 1;
                    ContentStart += 8;

                    offsets.Add(0);
                    int cSiz = ContentStart;
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] = cSiz;
                        cSiz += resources[i].Size();
                    }
                    ContentSize = cSiz - ContentStart;
                }
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }

        /// <summary>
        /// Removes a resource of the specified parameters from the specified named section at the specified position.
        /// </summary>
        public void RemoveResourceFromNamedSection(int namedSection, int posWithinSection)
        {
            if (IsEnhanced)
            {
                int numObjSections = objectScriptCountsResource.GetCountNumber();
                if (namedSection < 0 || namedSection >= numObjSections + 4 || posWithinSection < 0)
                {
                    throw new ArgumentOutOfRangeException("Invalid section number or position within section!");
                }
                
                int sectionStartingVirtualId = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection));
                int virtualIdJump = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(namedSection + 1)) - sectionStartingVirtualId;
                int sectionStartingRealId = VirtualToRealId(sectionStartingVirtualId);

                if (virtualIdJump == 1)
                {
                    if (resources[sectionStartingRealId].Type == Constants.resourceTypeData && resources[sectionStartingRealId].Format == 2 && resources[sectionStartingRealId].RawSize() == 0 && ((namedSection < numObjSections && objectScriptCountsResource.GetCount(namedSection) == 0) || namedSection >= numObjSections))
                    {
                        // Already empty, nothing to remove
                        return;
                    }
                    // Section with just one resource, replace it with an empty resource marker instead of removing it
                    if (namedSection >= 0 && namedSection < numObjSections)
                    {
                        objectScriptCountsResource.SetCount(namedSection, 0);
                    }
                    int oldSize = resources[sectionStartingRealId].Size();
                    Resource replacement = new Resource(Constants.resourceTypeData, 2, []);
                    int sizeChange = replacement.Size() - oldSize;

                    // Check size overflow
                    _ = checked(ContentStart + ContentSize + sizeChange);

                    resources[sectionStartingRealId] = replacement;

                    // Update subsequent offsets
                    for (int i = sectionStartingRealId + 1; i < ResourceCount; i++)
                    {
                        offsets[i] += sizeChange;
                    }
                    // Update contentSize
                    ContentSize += sizeChange;
                }
                else
                {
                    // Remove resource and update all values
                    int realPosWithinSection = Math.Min(posWithinSection, virtualIdJump - 1);
                    int removalVirtualId = sectionStartingVirtualId + realPosWithinSection;
                    int removalRealId = sectionStartingRealId + realPosWithinSection;
                    // Ensure that dict resource does not contain removalVirtualId
                    foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                    {
                        int value = dictRes.GetValueByKey(key);
                        if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) == removalVirtualId)
                        {
                            throw new InvalidOperationException("Cannot remove a resource that is referenced in dictRes!");
                        }
                    }
                    // Ensure that keyset resources do not contain removalVirtualId
                    for (int i = 0; i < keysetResources.Count; i++)
                    {
                        int count = keysetResources[i].GetCount();
                        for (int j = 0; j < count; j++)
                        {
                            if (Common.GetSmallestFifteenBits(keysetResources[i].GetValue(j)) == removalVirtualId)
                            {
                                throw new InvalidOperationException("Cannot remove a resource that is referenced by keysetResources!");
                            }
                        }
                    }
                    // Update dict
                    foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                    {
                        int value = dictRes.GetValueByKey(key);
                        if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) > removalVirtualId)
                        {
                            dictRes.SetValueByKey(key, value - 1);
                        }
                    }
                    resources[dictResId].ReplaceRawData(dictRes.Construct());

                    // Update AggResource
                    if (aggResource.Flag1)
                    {
                        int aggStartingVirtualId = aggResource.GetVirtualId(0);
                        if (aggStartingVirtualId > removalVirtualId)
                        {
                            aggResource.SetStartingVirtualId(aggStartingVirtualId - 1);
                        }
                    }
                    else
                    {
                        aggResource.ShiftVirtualIds(removalVirtualId + 1, int.MaxValue, -1);
                    }
                    resources[0].ReplaceRawData(aggResource.Construct());

                    // Update keyset resources
                    for (int i = 0; i < keysetResources.Count; i++)
                    {
                        int count = keysetResources[i].GetCount();
                        for (int j = 0; j < count; j++)
                        {
                            uint value = keysetResources[i].GetValue(j);
                            if (Common.GetSmallestFifteenBits(value) > removalVirtualId)
                            {
                                keysetResources[i].SetValue(j, value - 1);
                            }
                        }
                        resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                    }

                    // Update object script counts
                    if (namedSection < numObjSections)
                    {
                        objectScriptCountsResource.SetCount(namedSection, (byte)(objectScriptCountsResource.GetCount(namedSection) - 1));
                        resources[ObjectScriptCountsResId].ReplaceRawData(objectScriptCountsResource.Construct());
                    }

                    // Update RLE
                    for (int i = 0; i < RleCount; i++)
                    {
                        RLEEntry entry = rleEntries[i];
                        if (i == NamedSectionsRleIndex)
                        {
                            entry.count -= 1;
                        }
                        else
                        {
                            if (entry.startingVirtualId > removalVirtualId)
                            {
                                entry.startingVirtualId -= 1;
                            }
                            if (entry.startingId > removalRealId)
                            {
                                entry.startingId -= 1;
                            }
                        }
                        rleEntries[i] = entry;
                    }

                    if (dictResId > removalRealId)
                    {
                        dictResId -= 1;
                    }
                    for (int i = 0; i < keysetResourceIds.Count; i++)
                    {
                        if (keysetResourceIds[i] > removalRealId)
                        {
                            keysetResourceIds[i] -= 1;
                        }
                    }
                    ObjectScriptCountsResId -= 1;

                    resources.RemoveAt(removalRealId);

                    ResourceCount -= 1;
                    ContentStart -= 8;

                    offsets.RemoveAt(0);
                    int cSiz = ContentStart;
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] = cSiz;
                        cSiz += resources[i].Size();
                    }
                    ContentSize = cSiz - ContentStart;
                }
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }

        /// <summary>
        /// Adds a resource of the specified parameters at the specified position. If in self-consistent mode, this is only supported outside of the named section; for named sections, use AddResourceToNamedSection instead. If not in self-consistent mode, this is supported at any position.
        /// </summary>
        public void AddResourceOutsideNamedSection(int pos, uint type, uint format, byte[] newRawData, bool precedingRle)
        {
            if (format != 1 && format != 2)
            {
                throw new ArgumentOutOfRangeException("Invalid format!");
            }
            int insertionVirtualId = -1;
            int rleIndex = -1;
            if (pos == 0)
            {
                precedingRle = false;
                rleIndex = 0;
                insertionVirtualId = rleEntries[0].startingVirtualId;
            }
            else if (pos == ResourceCount)
            {
                precedingRle = true;
                rleIndex = RleCount - 1;
                insertionVirtualId = rleEntries[rleIndex].startingVirtualId + rleEntries[rleIndex].count;
            }
            else
            {
                rleIndex = rleEntries.FindIndex(entry => pos >= entry.startingId && pos < entry.startingId + entry.count);
                if (rleIndex < 0)
                {
                    throw new ArgumentOutOfRangeException("Resource number out of range!");
                }
                else if (rleEntries[rleIndex].startingId == pos)
                {
                    if (precedingRle)
                    {
                        rleIndex -= 1;
                        insertionVirtualId = rleEntries[rleIndex].startingVirtualId + rleEntries[rleIndex].count;
                    }
                    else
                    {
                        insertionVirtualId = rleEntries[rleIndex].startingVirtualId;
                    }
                }
                else
                {
                    insertionVirtualId = rleEntries[rleIndex].startingVirtualId + (pos - rleEntries[rleIndex].startingId);
                }
            }
            if (IsEnhanced)
            {
                (int firstNamedSectionStartingRealId, _, _) = GetSectionInfo(0);
                if (pos > firstNamedSectionStartingRealId && pos <= ObjectScriptCountsResId)
                {
                    throw new ArgumentOutOfRangeException("This cannot add resources to named sections in self-consistent mode. Use AddResourceToNamedSection instead.");
                }
                if (pos == 0 || type == Constants.resourceTypeAgg || type == Constants.resourceTypeKeyset)
                {
                    throw new ArgumentException("This modification is not supported in self-consistent mode!");
                }

                // Update dict
                foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                {
                    int value = dictRes.GetValueByKey(key);
                    if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                    {
                        dictRes.SetValueByKey(key, value + 1);
                    }
                }
                resources[dictResId].ReplaceRawData(dictRes.Construct());

                // Update AggResource
                if (aggResource.Flag1)
                {
                    int aggStartingVirtualId = aggResource.GetVirtualId(0);
                    if (aggStartingVirtualId >= insertionVirtualId)
                    {
                        aggResource.SetStartingVirtualId(aggStartingVirtualId + 1);
                    }
                }
                else
                {
                    aggResource.ShiftVirtualIds(insertionVirtualId, int.MaxValue, 1);
                }
                resources[0].ReplaceRawData(aggResource.Construct());

                // Update keyset resources
                for (int i = 0; i < keysetResources.Count; i++)
                {
                    int count = keysetResources[i].GetCount();
                    for (int j = 0; j < count; j++)
                    {
                        uint value = keysetResources[i].GetValue(j);
                        if (Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                        {
                            keysetResources[i].SetValue(j, value + 1);
                        }
                    }
                    resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                }

                // Update RLE
                for (int i = 0; i < RleCount; i++)
                {
                    RLEEntry entry = rleEntries[i];
                    if (i == rleIndex)
                    {
                        entry.count += 1;
                    }
                    else
                    {
                        if (entry.startingVirtualId >= insertionVirtualId)
                        {
                            entry.startingVirtualId += 1;
                        }
                        if (entry.startingId >= pos)
                        {
                            entry.startingId += 1;
                        }
                    }
                    rleEntries[i] = entry;
                }

                if (dictResId >= pos)
                {
                    dictResId += 1;
                }
                for (int i = 0; i < keysetResourceIds.Count; i++)
                {
                    if (keysetResourceIds[i] >= pos)
                    {
                        keysetResourceIds[i] += 1;
                    }
                }
                if (ObjectScriptCountsResId >= pos)
                {
                    ObjectScriptCountsResId += 1;
                }

                resources.Insert(pos, new Resource(type, format, newRawData));

                ResourceCount += 1;
                ContentStart += 8;

                offsets.Add(0);
                int cSiz = ContentStart;
                for (int i = 0; i < ResourceCount; i++)
                {
                    offsets[i] = cSiz;
                    cSiz += resources[i].Size();
                }
                ContentSize = cSiz - ContentStart;
            }
            else
            {
                Resource newRes = new Resource(type, format, newRawData);
                int addSize = newRes.Size();
                // Check size overflow
                _ = checked(ContentStart + ContentSize + addSize + 8);
                resources.Insert(pos, newRes);
                offsets.Insert(pos, pos == ResourceCount ? GetTotalSize() : offsets[pos]);
                // Update subsequent offsets
                if (pos < ResourceCount)
                {
                    for (int i = pos + 1; i < ResourceCount + 1; i++)
                    {
                        offsets[i] += addSize;
                    }
                }
                // Update parameters
                ResourceCount += 1;
                ContentStart += 8;
                ContentSize += addSize;
                for (int i = 0; i < ResourceCount; i++)
                {
                    offsets[i] += 8;
                }
                // Update RLE
                // int insertionVirtualId = RealToVirtualId(pos);
                for (int i = 0; i < RleCount; i++)
                {
                    RLEEntry entry = rleEntries[i];
                    if (i == rleIndex)
                    {
                        entry.count += 1;
                    }
                    else
                    {
                        if (entry.startingVirtualId >= insertionVirtualId)
                        {
                            entry.startingVirtualId += 1;
                        }
                        if (entry.startingId >= pos)
                        {
                            entry.startingId += 1;
                        }
                    }
                    rleEntries[i] = entry;
                }
                if (dictResId >= pos)
                {
                    dictResId += 1;
                }
            }
        }

        /// <summary>
        /// Removes a resource of the specified parameters at the specified position. If in self-consistent mode, this is only supported outside of the named section; for named sections, use RemoveResourceFromNamedSection instead. If not in self-consistent mode, this is supported at any position.
        /// </summary>
        public void RemoveResourceOutsideNamedSection(int pos)
        {
            int rleIndex = rleEntries.FindIndex(entry => pos >= entry.startingId && pos < entry.startingId + entry.count);
            if (rleIndex < 0)
            {
                throw new ArgumentOutOfRangeException("Resource number out of range!");
            }
            else if (rleEntries[rleIndex].count == 1)
            {
                throw new ArgumentException("RLE block cannot be left empty!");
            }
            if (IsEnhanced)
            {
                (int firstNamedSectionStartingRealId, _, _) = GetSectionInfo(0);
                if ( pos >= firstNamedSectionStartingRealId && pos <= ObjectScriptCountsResId)
                {
                    throw new ArgumentOutOfRangeException("This cannot remove resources from named sections in self-consistent mode. Use RemoveResourceFromNamedSection instead.");
                }
                if (pos == 0 || pos == dictResId || keysetResourceIds.Contains(pos))
                {
                    throw new ArgumentException("This modification is not supported in self-consistent mode!");
                }
                int removalVirtualId = RealToVirtualId(pos);
                // Ensure that dict resource does not contain removalVirtualId
                foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                {
                    int value = dictRes.GetValueByKey(key);
                    if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) == removalVirtualId)
                    {
                        throw new InvalidOperationException("Cannot remove a resource that is referenced by dictRes!");
                    }
                }
                // Ensure that keyset resources do not contain removalVirtualId
                for (int i = 0; i < keysetResources.Count; i++)
                {
                    int count = keysetResources[i].GetCount();
                    for (int j = 0; j < count; j++)
                    {
                        if (Common.GetSmallestFifteenBits(keysetResources[i].GetValue(j)) == removalVirtualId)
                        {
                            throw new InvalidOperationException("Cannot remove a resource that is referenced by keysetResources!");
                        }
                    }
                }

                // Update dict
                foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                {
                    int value = dictRes.GetValueByKey(key);
                    if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) > removalVirtualId)
                    {
                        dictRes.SetValueByKey(key, value - 1);
                    }
                }
                resources[dictResId].ReplaceRawData(dictRes.Construct());

                // Update AggResource
                if (aggResource.Flag1)
                {
                    int aggStartingVirtualId = aggResource.GetVirtualId(0);
                    if (aggStartingVirtualId > removalVirtualId)
                    {
                        aggResource.SetStartingVirtualId(aggStartingVirtualId - 1);
                    }
                }
                else
                {
                    aggResource.ShiftVirtualIds(removalVirtualId + 1, int.MaxValue, -1);
                }
                resources[0].ReplaceRawData(aggResource.Construct());

                // Update keyset resources
                for (int i = 0; i < keysetResources.Count; i++)
                {
                    int count = keysetResources[i].GetCount();
                    for (int j = 0; j < count; j++)
                    {
                        uint value = keysetResources[i].GetValue(j);
                        if (Common.GetSmallestFifteenBits(value) > removalVirtualId)
                        {
                            keysetResources[i].SetValue(j, value - 1);
                        }
                    }
                    resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                }

                // Update RLE
                for (int i = 0; i < RleCount; i++)
                {
                    RLEEntry entry = rleEntries[i];
                    if (i == rleIndex)
                    {
                        entry.count -= 1;
                    }
                    else
                    {
                        if (entry.startingVirtualId > removalVirtualId)
                        {
                            entry.startingVirtualId -= 1;
                        }
                        if (entry.startingId > pos)
                        {
                            entry.startingId -= 1;
                        }
                    }
                    rleEntries[i] = entry;
                }

                if (dictResId > pos)
                {
                    dictResId -= 1;
                }
                for (int i = 0; i < keysetResourceIds.Count; i++)
                {
                    if (keysetResourceIds[i] > pos)
                    {
                        keysetResourceIds[i] -= 1;
                    }
                }
                if (ObjectScriptCountsResId > pos)
                {
                    ObjectScriptCountsResId -= 1;
                }

                resources.RemoveAt(pos);

                ResourceCount -= 1;
                ContentStart -= 8;

                offsets.RemoveAt(0);
                int cSiz = ContentStart;
                for (int i = 0; i < ResourceCount; i++)
                {
                    offsets[i] = cSiz;
                    cSiz += resources[i].Size();
                }
                ContentSize = cSiz - ContentStart;
            }
            else
            {
                if (pos >= 0 && pos < ResourceCount && pos != dictResId)
                {
                    int removedSize = resources[pos].Size();
                    resources.RemoveAt(pos);
                    offsets.RemoveAt(pos);
                    // Update subsequent ids and offsets
                    if (pos < ResourceCount - 1)
                    {
                        for (int i = pos; i < ResourceCount - 1; i++)
                        {
                            offsets[i] -= removedSize;
                        }
                    }
                    // Update parameters
                    ResourceCount -= 1;
                    ContentStart -= 8;
                    ContentSize -= removedSize;
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] -= 8;
                    }
                    if (dictResId > pos)
                    {
                        dictResId -= 1;
                    }
                    int removalVirtualId = RealToVirtualId(pos);
                    // Update RLE
                    for (int i = 0; i < RleCount; i++)
                    {
                        RLEEntry entry = rleEntries[i];
                        if (i == rleIndex)
                        {
                            entry.count -= 1;
                        }
                        else
                        {
                            if (entry.startingVirtualId > removalVirtualId)
                            {
                                entry.startingVirtualId -= 1;
                            }
                            if (entry.startingId > pos)
                            {
                                entry.startingId -= 1;
                            }
                        }
                        rleEntries[i] = entry;
                    }
                }
                else
                {
                    throw new ArgumentException("Resource number is either the dictionary resource or out of range!");
                }
            }
        }

#if DEBUG
        /// <summary>
        /// Changes the type of the resource in aggResource at the specified index. This operation is only supported when IsEnhanced is true.
        /// </summary>
        public void ChangeResourceTypeInAgg(int index, uint newType)
        {
            if (IsEnhanced)
            {
                int oldAggSize = resources[0].Size();
                AggResource replacementAgg = new AggResource(resources[0].RawData());
                replacementAgg.ChangeResourceType(index, newType);
                Resource replacementAggResource = new Resource(Constants.resourceTypeAgg, resources[0].Format, replacementAgg.Construct());
                int aggSizeChange = replacementAggResource.Size() - oldAggSize;

                _ = checked(ContentStart + ContentSize + aggSizeChange);

                aggResource = replacementAgg;
                resources[0] = replacementAggResource;

                // Update subsequent offsets
                for (int i = 1; i < ResourceCount; i++)
                {
                    offsets[i] += aggSizeChange;
                }
                // Update contentSize
                ContentSize += aggSizeChange;
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }

        /// <summary>
        /// Changes the format of the resource in aggResource at the specified index. This operation is only supported when IsEnhanced is true.
        /// </summary>
        public void ChangeResourceFormatInAgg(int index, uint newFormat)
        {
            if (IsEnhanced)
            {
                int oldAggSize = resources[0].Size();
                AggResource replacementAgg = new AggResource(resources[0].RawData());
                replacementAgg.ChangeResourceFormat(index, newFormat);
                Resource replacementAggResource = new Resource(Constants.resourceTypeAgg, resources[0].Format, replacementAgg.Construct());
                int aggSizeChange = replacementAggResource.Size() - oldAggSize;

                _ = checked(ContentStart + ContentSize + aggSizeChange);

                aggResource = replacementAgg;
                resources[0] = replacementAggResource;

                // Update subsequent offsets
                for (int i = 1; i < ResourceCount; i++)
                {
                    offsets[i] += aggSizeChange;
                }
                // Update contentSize
                ContentSize += aggSizeChange;
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }
#endif

        /// <summary>
        /// Replaces the decoded data of the resource in aggResource at the specified index. This operation is only supported when IsEnhanced is true.
        /// </summary>
        public void ReplaceResourceRawInAgg(int index, byte[] newRawData)
        {
            if (IsEnhanced)
            {
                int oldAggSize = resources[0].Size();
                AggResource replacementAgg = new AggResource(resources[0].RawData());
                replacementAgg.ReplaceResourceRaw(index, newRawData);
                Resource replacementAggResource = new Resource(Constants.resourceTypeAgg, resources[0].Format, replacementAgg.Construct());
                int aggSizeChange = replacementAggResource.Size() - oldAggSize;

                _ = checked(ContentStart + ContentSize + aggSizeChange);

                aggResource = replacementAgg;
                resources[0] = replacementAggResource;
                
                // Update subsequent offsets
                for (int i = 1; i < ResourceCount; i++)
                {
                    offsets[i] += aggSizeChange;
                }
                // Update contentSize
                ContentSize += aggSizeChange;
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }

        public void AddStringToAgg(int posInAgg, int virtualId, byte[] newRawData)
        {
            if (IsEnhanced)
            {
                // posInAgg, type and format validations are already handled in AggResource.AddResourceRaw
                // If Flag1 false, virtual ID clash in agg is already handled in AggResource.AddResourceRaw, so we only need to check clash with main resources

                if (aggResource.Flag1)
                {
                    int insertionVirtualId = aggResource.GetVirtualId(0) + aggResource.ResourceCount;

                    int oldAggSize = resources[0].Size();
                    AggResource replacementAgg = new AggResource(resources[0].RawData());
                    replacementAgg.AddResourceRaw(posInAgg, virtualId, Constants.resourceTypeString, 1u, newRawData);
                    Resource replacementAggResource = new Resource(Constants.resourceTypeAgg, resources[0].Format, replacementAgg.Construct());
                    int aggSizeChange = replacementAggResource.Size() - oldAggSize;

                    _ = checked(ContentStart + ContentSize + aggSizeChange);

                    aggResource = replacementAgg;
                    resources[0] = replacementAggResource;

                    // Update dict
                    foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                    {
                        int value = dictRes.GetValueByKey(key);
                        if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                        {
                            dictRes.SetValueByKey(key, value + 1);
                        }
                    }
                    resources[dictResId].ReplaceRawData(dictRes.Construct());

                    // Update keyset resources
                    for (int i = 0; i < keysetResources.Count; i++)
                    {
                        for (int j = 0; j < keysetResources[i].GetCount(); j++)
                        {
                            uint value = keysetResources[i].GetValue(j);
                            if (Common.GetSmallestFifteenBits(value) >= insertionVirtualId)
                            {
                                keysetResources[i].SetValue(j, value + 1);
                            }
                        }
                        resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                    }

                    // Update RLE
                    for (int i = 0; i < RleCount; i++)
                    {
                        RLEEntry entry = rleEntries[i];
                        if (entry.startingVirtualId >= insertionVirtualId)
                        {
                            entry.startingVirtualId += 1;
                        }
                        rleEntries[i] = entry;
                    }

                    // Update offsets
                    int cSiz = ContentStart;
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        offsets[i] = cSiz;
                        cSiz += resources[i].Size();
                    }
                    ContentSize = cSiz - ContentStart;
                }
                else
                {
                    for (int i = 0; i < RleCount; i++)
                    {
                        if (virtualId >= rleEntries[i].startingVirtualId && virtualId < rleEntries[i].startingVirtualId + rleEntries[i].count)
                        {
                            throw new ArgumentException("Virtual ID already in use by resources");
                        }
                    }
                    int oldAggMaxVirtualId = aggResource.GetVirtualIds().Max();

                    int oldAggSize = resources[0].Size();
                    AggResource replacementAgg = new AggResource(resources[0].RawData());
                    replacementAgg.AddResourceRaw(posInAgg, virtualId, Constants.resourceTypeString, 1u, newRawData);
                    Resource replacementAggResource = new Resource(Constants.resourceTypeAgg, resources[0].Format, replacementAgg.Construct());
                    int aggSizeChange = replacementAggResource.Size() - oldAggSize;

                    _ = checked(ContentStart + ContentSize + aggSizeChange);

                    aggResource = replacementAgg;
                    resources[0] = replacementAggResource;

                    int newAggMaxVirtualId = aggResource.GetVirtualIds().Except([virtualId]).Max();

                    // Shift everything at and after virtualId by 1 since insertionVirtualId is virtualId
                    if (newAggMaxVirtualId - oldAggMaxVirtualId == 1)
                    {
                        // Update dict
                        foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                        {
                            int value = dictRes.GetValueByKey(key);
                            if (value != Constants.dictValueDummy && Common.GetSmallestFifteenBits(value) >= virtualId)
                            {
                                dictRes.SetValueByKey(key, value + 1);
                            }
                        }
                        resources[dictResId].ReplaceRawData(dictRes.Construct());

                        // Update keyset resources
                        for (int i = 0; i < keysetResources.Count; i++)
                        {
                            for (int j = 0; j < keysetResources[i].GetCount(); j++)
                            {
                                uint value = keysetResources[i].GetValue(j);
                                if (Common.GetSmallestFifteenBits(value) >= virtualId)
                                {
                                    keysetResources[i].SetValue(j, value + 1);
                                }
                            }
                            resources[keysetResourceIds[i]].ReplaceRawData(keysetResources[i].Construct());
                        }

                        // Update RLE
                        for (int i = 0; i < RleCount; i++)
                        {
                            RLEEntry entry = rleEntries[i];
                            if (entry.startingVirtualId >= virtualId)
                            {
                                entry.startingVirtualId += 1;
                            }
                            rleEntries[i] = entry;
                        }

                        // Update offsets
                        int cSiz = ContentStart;
                        for (int i = 0; i < ResourceCount; i++)
                        {
                            offsets[i] = cSiz;
                            cSiz += resources[i].Size();
                        }
                        ContentSize = cSiz - ContentStart;
                    }
                    // No need to shift anything since insertion virtual ID in aggResource was free to begin with.
                    else if (newAggMaxVirtualId == oldAggMaxVirtualId)
                    {
                        // Update subsequent offsets
                        for (int i = 1; i < ResourceCount; i++)
                        {
                            offsets[i] += aggSizeChange;
                        }
                        // Update contentSize
                        ContentSize += aggSizeChange;
                    }
                    else
                    {
                        Environment.FailFast("Invalid state: The old maximum virtual ID in aggResource must shift by either 0 or 1! We cannot be here!");
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("This operation is only supported in self-consistent mode!");
            }
        }

        public byte[] ConstructFile()
        {
            int tSize = GetTotalSize();
            byte[] result = new byte[tSize];
            ref byte startPos = ref MemoryMarshal.GetArrayDataReference(result);

            // Construct header
            result[0] = 0x46;
            result[1] = 0x47;
            result[2] = 0x49;
            result[3] = 0x42;
            result[4] = 0x01;
            result[5] = byteFive;
            result[6] = byteSix;
            result[7] = byteSeven;
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x8), HeaderSize);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0xC), RleCount);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x10), TableStart);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x14), ResourceCount);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x18), ContentStart);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, 0x1C), ContentSize);
            for (int i = 0; i < addHeaderBytes.Length; i++)
            {
                result[0x20 + i] = addHeaderBytes[i];
            }
            // Construct additional header
            for (int i = 0; i < RleCount; i++)
            {
                int pos = HeaderSize + (i * 8);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos), rleEntries[i].startingVirtualId);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos + 4), rleEntries[i].count);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos + 6), rleEntries[i].startingId);
            }
            // Construct TOC
            for (int i = 0; i < ResourceCount; i++)
            {
                int pos = TableStart + (i * 8);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos), resources[i].Type);
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, pos + 4), offsets[i]);
            }
            // Construct TOC ending
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, ContentStart - 0x8), 0);
            Unsafe.WriteUnaligned(ref Unsafe.Add(ref startPos, ContentStart - 0x4), tSize);
            // Construct data
            for (int i = 0; i < ResourceCount; i++)
            {
                resources[i].Data().CopyTo(result.AsSpan(offsets[i], resources[i].Size()));
            }
            return result;
        }

        public void ConstructFileAndWrite(Stream target)
        {
            if (target != null && target.CanWrite)
            {
                using (BinaryWriter writer = new BinaryWriter(target, System.Text.Encoding.UTF8, true))
                {
                    // Construct header
                    writer.Write([0x46, 0x47, 0x49, 0x42, 0x01, byteFive, byteSix, byteSeven]);
                    writer.Write(HeaderSize);
                    writer.Write(RleCount);
                    writer.Write(TableStart);
                    writer.Write(ResourceCount);
                    writer.Write(ContentStart);
                    writer.Write(ContentSize);
                    writer.Write(addHeaderBytes);
                    // Construct additional header
                    foreach (RLEEntry addHeader in rleEntries)
                    {
                        writer.Write(addHeader.startingVirtualId);
                        writer.Write(addHeader.count);
                        writer.Write(addHeader.startingId);
                    }
                    // Construct TOC
                    for (int i = 0; i < ResourceCount; i++)
                    {
                        writer.Write(resources[i].Type);
                        writer.Write(offsets[i]);
                    }
                    // Construct TOC ending
                    writer.Write([0x00, 0x00, 0x00, 0x00]);
                    writer.Write(GetTotalSize());
                    // Construct data
                    foreach (Resource res in resources)
                    {
                        writer.Write(res.Data());
                    }
                }
            }
            else
            {
                throw new ArgumentException("Target stream is null or not writable!");
            }
        }

#if DEBUG
        public int[] ScanForEligibleDict(bool autoSet)
        {
            List<int> valid = [];
            for (int i = 0; i < ResourceCount; i++)
            {
                if (Common.IsEligibleForDict(resources[i].RawData()))
                {
                    valid.Add(i);
                }
            }
            if (autoSet && valid.Count == 1)
            {
                // Use DictResId instead of dictResId in order to initialize the file
                DictResId = valid[0];
            }
            return valid.ToArray();
        }
#endif

#if RELEASE
        public int[] ScanForEligibleDict(bool autoSet)
        {
            List<int> valid = [];
            List<DictResource> validDictRes = [];
            for (int i = 0; i < ResourceCount; i++)
            {
                try
                {
                    DictResource testDictRes = new DictResource(resources[i].RawData());
                    valid.Add(i);
                    validDictRes.Add(testDictRes);
                }
                catch
                {
                    continue;
                }
            }
            if (autoSet && valid.Count == 1 && validDictRes.Count == 1)
            {
                // Use dictResId and the already-passed testDictRes to avoid initializing the dictRes twice
                dictResId = valid[0];
                dictRes = validDictRes[0];
            }
            return valid.ToArray();
        }
#endif

        /*
         * The following lists the criteria that must be satisfied for Enhanced mode to work:
         * (1a) The only resource of type agg is resource 0.
         * (1b) All virtual IDs must be equal to or greater than 1.
         * (1c) The virtual IDs of the resources within aggResource must not overlap any virtual IDs in the main file (as specified by the RLE entries).
         * (1d) All resources in AggResource must be of type string and format none.
         * (2) The GAME_TOC_KEYSET resource as claimed in dictRes must be of type keyset.
         * (3) The OBJECT_SCRIPT_COUNTS resource as claimed in dictRes must be of type data.
         * (4a) The dictRes must contain the following keys: "INIT_DATA", "___GAME_TOC_KEYSET", "OBJECT_SCRIPT__COUNTS_", "SPRITEGLU__PACK_COUNT", "SPRITEGLU__SPRITE_COUNT", "SPRITEGLU__SPRITEMAP_COUNT", "SPRITEGLU__ARCHETYPE_COUNT", "SPRITEGLU__BINARY_GLOBAL", "SPRITEGLU__BINARY_ARCHETYPE_000".
         * (4b) All values in dictRes, except for those corresponding to the keys SPRITEGLU__SPRITEMAP_COUNT, SPRITEGLU__PACK_COUNT, SPRITEGLU__ARCHETYPE_COUNT and SPRITEGLU__SPRITE_COUNT, must be either valid virtual IDs (i.e. of a resource or subresource of aggResource) or equal to 0x05000000.
         * (4c) All keys in all keyset resources must have valid virtual IDs (i.e. of a resource or subresource of aggResource).
         * (6a) The GAME_TOC_KEYSET resource must have at least (N + 5) keys, where N is the number of object script counts. (N = 28 for versions with Deathmatch and should be 27 otherwise.)
         * (6b) The virtual IDs of the first (N + 5) keys in GAME_TOC_KEYSET must be in strictly ascending order.
         * (6c) The virtual ID of the last of these (N + 5) keys must point to the OBJECT_SCRIPT_COUNTS resource located previously.
         * (6d) The virtual IDs of these (N + 5) keys must lie within a single RLE virtual ID block in the main file. (Together with (5b), this implies that their real and virtual IDs differ by a single constant.)
         * (6e) dictRes and keyset resources must not lie within these (N + 5) sections.
         * (7a) The consecutive differences of the real/virtual IDs of the first (N + 1) of these keys, which is an array of length N, must equal (element-wise) the array formed by applying max(element, 1) to each element of the OBJECT_SCRIPT_COUNTS array.
         * (7b) For the firt N sections, having zero count as specified by the OBJECT_SCRIPT_COUNTS must be equivalent to having a single resource whose type is data, format is zlib, and whose decoded data is the empty array.
        */
        public void TryEnableEnhanced()
        {
            // Check if dictResId is properly set and dictRes is initialized (4a)
            if (dictResId <= 0 || dictResId >= ResourceCount || dictRes == null)
            {
                RemoveEnhanced(false);
                return;
            }
            // Check if resource 0 is of type agg (1a)
            if (resources[0].Type != Constants.resourceTypeAgg)
            {
                RemoveEnhanced(false);
                return;
            }
            // Check that no other resource is of type agg, and try to initialize all keyset resources (1a)
            for (int i = 1; i < ResourceCount; i++)
            {
                if (resources[i].Type == Constants.resourceTypeAgg)
                {
                    RemoveEnhanced(false);
                    return;
                }
                else if (resources[i].Type == Constants.resourceTypeKeyset)
                {
                    try
                    {
                        keysetResources.Add(new KeysetResource(resources[i].RawData()));
                        keysetResourceIds.Add(i);
                    }
                    catch (Exception)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                }
            }
            int claimedGameTocKeySetResId = VirtualToRealId(Common.GetSmallestFifteenBits(dictRes.GetValueByKey(Constants.dictKeyGameTocKeyset)));
            // Check if GAME_TOC_KEYSET indeed points to a keyset type resource (2)
            if (resources[claimedGameTocKeySetResId].Type != Constants.resourceTypeKeyset)
            {
                RemoveEnhanced(false);
                return;
            }
            else
            {
                GameTocKeysetIndexInList = keysetResourceIds.IndexOf(claimedGameTocKeySetResId);
            }
            // Try to parse resource 0 (agg)
            try
            {
                aggResource = new AggResource(resources[0].RawData());
            }
            catch (Exception)
            {
                RemoveEnhanced(false);
                return;
            }
            // Check that virtual IDs of AggResource are greater than or equal to 1 (1b)
            // Check that virtual IDs of AggResource do not overlap with those of the main file. (1c)
            // If AggResource's Flag1 is true, then its virtual IDs are contiguous so a simple interval overlap check will do; otherwise, they need to be checked individually.
            // Check that all resources in AggResource are of type string and format none. (1d)
            if (aggResource.Flag1)
            {
                // (1b)
                int aggStartingVirtualId = aggResource.GetVirtualId(0);
                if (aggStartingVirtualId < 1)
                {
                    RemoveEnhanced(false);
                    return;
                }
                // (1c)
                for (int i = 0; i < RleCount; i++)
                {
                    if (rleEntries[i].startingVirtualId < 1 || (aggStartingVirtualId < rleEntries[i].startingVirtualId + rleEntries[i].count && aggStartingVirtualId + aggResource.ResourceCount > rleEntries[i].startingVirtualId))
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                }
                // (1d)
                for (int i = 0; i < aggResource.ResourceCount; i++)
                {
                    if (aggResource.GetTypes(i) != Constants.resourceTypeString || aggResource.GetFormat(i) != 1u)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                }
            }
            else
            {
                for (int i = 0; i < aggResource.ResourceCount; i++)
                {
                    // (1d)
                    if (aggResource.GetTypes(i) != Constants.resourceTypeString || aggResource.GetFormat(i) != 1u)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                    // (1b)
                    int virtualId = aggResource.GetVirtualId(i);
                    if (virtualId < 1)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                    // (1c)
                    for (int j = 0; j < RleCount; j++)
                    {
                        if (rleEntries[j].startingVirtualId < 1 || (virtualId >= rleEntries[j].startingVirtualId && virtualId < rleEntries[j].startingVirtualId + rleEntries[j].count))
                        {
                            RemoveEnhanced(false);
                            return;
                        }
                    }
                }
            }
            // Check ObjectScriptCounts Resource and try to initialize it (3)
            int claimedObjectScriptCountsResId = VirtualToRealId(Common.GetSmallestFifteenBits(dictRes.GetValueByKey(Constants.dictKeyObjectScriptCounts)));
            if (resources[claimedObjectScriptCountsResId].Type != Constants.resourceTypeData)
            {
                RemoveEnhanced(false);
                return;
            }
            else
            {
                
                try
                {
                    objectScriptCountsResource = new ObjectScriptCountsResource(resources[claimedObjectScriptCountsResId].RawData());
                    ObjectScriptCountsResId = claimedObjectScriptCountsResId;
                }
                catch (Exception)
                {
                    RemoveEnhanced(false);
                    return;
                }
            }
            // Checks (4b) and (4c)
            if (aggResource.Flag1)
            {
                int aggStartingVirtualId = aggResource.GetVirtualId(0);
                foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                {
                    int value = dictRes.GetValueByKey(key);
                    int virtualId = Common.GetSmallestFifteenBits(value);
                    if (!rleEntries.Any(x => (virtualId >= x.startingVirtualId && virtualId < x.startingVirtualId + x.count)) && !(virtualId >= aggStartingVirtualId && virtualId < aggStartingVirtualId + aggResource.ResourceCount) && value != Constants.dictValueDummy)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                }
                foreach (KeysetResource keysetResource in keysetResources)
                {
                    for (int i = 0; i < keysetResource.GetCount(); i++)
                    {
                        int virtualId = Common.GetSmallestFifteenBits(keysetResource.GetValue(i));
                        if (!rleEntries.Any(x => (virtualId >= x.startingVirtualId && virtualId < x.startingVirtualId + x.count)) && !(virtualId >= aggStartingVirtualId && virtualId < aggStartingVirtualId + aggResource.ResourceCount))
                        {
                            RemoveEnhanced(false);
                            return;
                        }
                    }
                }
            }
            else
            {
                int[] aggVirtualIds = aggResource.GetVirtualIds();
                foreach (uint key in dictRes.GetKeys().Except([Constants.dictKeySpriteGluSpriteMapCount, Constants.dictKeySpriteGluArchetypeCount, Constants.dictKeySpriteGluSpriteCount, Constants.dictKeySpriteGluPackCount]))
                {
                    int value = dictRes.GetValueByKey(key);
                    int virtualId = Common.GetSmallestFifteenBits(value);
                    if (!rleEntries.Any(x => (virtualId >= x.startingVirtualId && virtualId < x.startingVirtualId + x.count)) && !aggVirtualIds.Contains(virtualId) && value != Constants.dictValueDummy)
                    {
                        RemoveEnhanced(false);
                        return;
                    }
                }
                foreach (KeysetResource keysetResource in keysetResources)
                {
                    for (int i = 0; i < keysetResource.GetCount(); i++)
                    {
                        int virtualId = Common.GetSmallestFifteenBits(keysetResource.GetValue(i));
                        if (!rleEntries.Any(x => (virtualId >= x.startingVirtualId && virtualId < x.startingVirtualId + x.count)) && !aggVirtualIds.Contains(virtualId))
                        {
                            RemoveEnhanced(false);
                            return;
                        }
                    }
                }
            }
            // Check whether GAME_TOC_KEYSET offsets has at least as many keys as number of named sections (N + 5, where N = 27/28) (6a)
            int numObjectScriptCounts = objectScriptCountsResource.GetCountNumber(); // N
            int numNamedSections = numObjectScriptCounts + 5; // N + 5
            if (keysetResources[GameTocKeysetIndexInList].GetCount() < numNamedSections)
            {
                RemoveEnhanced(false);
                return;
            }
            // Create array of virtual indices of the (N + 5) keys
            int[] keysetVirtualIds = new int[numNamedSections];
            for (int i = 0; i < numNamedSections; i++)
            {
                keysetVirtualIds[i] = Common.GetSmallestFifteenBits(keysetResources[GameTocKeysetIndexInList].GetValue(i));
            }
            // Check if they are strictly ascending (6b)
            for (int i = 0; i < numNamedSections - 1; i++)
            {
                if (keysetVirtualIds[i + 1] <= keysetVirtualIds[i])
                {
                    RemoveEnhanced(false);
                    return;
                }
            }
            // Check if last of the (N + 5) keys points to the object script count resource (6c)
            if (VirtualToRealId(keysetVirtualIds[^1]) != ObjectScriptCountsResId)
            {
                RemoveEnhanced(false);
                return;
            }
            // Check if the virtual indices of the (N + 5) keys lie within a single RLE block (6d)
            if (rleEntries.Count(x => (keysetVirtualIds[0] >= x.startingVirtualId && keysetVirtualIds[^1] < x.startingVirtualId + x.count)) != 1)
            {
                RemoveEnhanced(false);
                return;
            }
            NamedSectionsRleIndex = rleEntries.FindIndex(x => (keysetVirtualIds[0] >= x.startingVirtualId && keysetVirtualIds[^1] < x.startingVirtualId + x.count));
            int shiftVToR = rleEntries[NamedSectionsRleIndex].startingId - rleEntries[NamedSectionsRleIndex].startingVirtualId;
            // Check if dictRes and keyset resources do not lie within these (N + 5) sections (6e)
            int namedSectionsStartingRealId = keysetVirtualIds[0] + shiftVToR;
            if (dictResId >= namedSectionsStartingRealId && dictResId <= ObjectScriptCountsResId)
            {
                RemoveEnhanced(false);
                return;
            }
            for (int i = 0; i < keysetResourceIds.Count; i++)
            {
                if (keysetResourceIds[i] >= namedSectionsStartingRealId && keysetResourceIds[i] <= ObjectScriptCountsResId)
                {
                    RemoveEnhanced(false);
                    return;
                }
            }
            // Checks (7a) and (7b)
            for (int i = 0; i < numObjectScriptCounts; i++)
            {
                int objScriptCount = objectScriptCountsResource.GetCount(i);
                int virtualIdJump = keysetVirtualIds[i + 1] - keysetVirtualIds[i];
                if (Math.Max(objScriptCount, 1) != virtualIdJump)
                {
                    RemoveEnhanced(false);
                    return;
                }
                int sectionStartRealId = keysetVirtualIds[i] + shiftVToR;
                if (objScriptCount == 0 ^ (virtualIdJump == 1 && resources[sectionStartRealId].Type == Constants.resourceTypeData && resources[sectionStartRealId].Format == 2 && resources[sectionStartRealId].RawSize() == 0))
                {
                    RemoveEnhanced(false);
                    return;
                }
            }
            IsEnhanced = true;
        }

        private void RemoveEnhanced(bool removeDict)
        {
            NamedSectionsRleIndex = -1;
            aggResource = null;
            keysetResourceIds.Clear();
            keysetResources.Clear();
            GameTocKeysetIndexInList = -1;
            ObjectScriptCountsResId = -1;
            objectScriptCountsResource = null;
            IsEnhanced = false;
            if (removeDict)
            {
                dictRes = null;
                dictResId = -1;
            }
        }
    }
}