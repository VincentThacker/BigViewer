using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace BigViewer.Utilities
{
    public ref struct SpanBinaryReader
    {
        private int position;
        public int Position
        {
            get => position;
            set
            {
                if (value >= 0 && value <= Length)
                {
                    position = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException();
                }
            }
        }
        private readonly ref byte startRef;
        public int Length { get; }
        private readonly Encoding charEncoding;
        private Decoder? decoder;
        private readonly bool twoBytesPerChar;

        public SpanBinaryReader(ReadOnlySpan<byte> span) : this(span, Encoding.UTF8)
        {
        }

        public SpanBinaryReader(ReadOnlySpan<byte> span, Encoding encoding)
        {
            if (span.Length > 0)
            {
                startRef = ref MemoryMarshal.GetReference(span);
                Length = span.Length;
                position = 0;

                charEncoding = encoding;
                // decoder ??= charEncoding.GetDecoder();
                twoBytesPerChar = charEncoding is UnicodeEncoding;
                //_charBytes = new byte[MaxCharBytesSize];
                //_singleChar = new char[1];
                //_decimalBits = new int[4];
            }
            else
            {
                throw new ArgumentException("Input length cannot be zero!");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public sbyte ReadSByte() => (sbyte)ReadByte();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte ReadByte()
        {
            if (position + sizeof(byte) <= Length)
            {
                byte result = Unsafe.ReadUnaligned<byte>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(byte);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }

        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] ReadBytes(int count)
        {
            if (position + count <= Length)
            {
                byte[] result = new byte[count];
                Unsafe.CopyBlockUnaligned(ref MemoryMarshal.GetArrayDataReference(result), ref Unsafe.AddByteOffset(ref startRef, position), (uint)count);
                position += count;
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ReadBoolean() => ReadByte() != 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public short ReadInt16()
        {
            if (position + sizeof(short) <= Length)
            {
                short result = Unsafe.ReadUnaligned<short>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(short);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ReadUInt16()
        {
            if (position + sizeof(ushort) <= Length)
            {
                ushort result = Unsafe.ReadUnaligned<ushort>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(ushort);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadInt32()
        {
            if (position + sizeof(int) <= Length)
            {
                int result = Unsafe.ReadUnaligned<int>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(int);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint ReadUInt32()
        {
            if (position + sizeof(uint) <= Length)
            {
                uint result = Unsafe.ReadUnaligned<uint>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(uint);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long ReadInt64()
        {
            if (position + sizeof(long) <= Length)
            {
                long result = Unsafe.ReadUnaligned<long>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(long);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong ReadUInt64()
        {
            if (position + sizeof(ulong) <= Length)
            {
                ulong result = Unsafe.ReadUnaligned<ulong>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(ulong);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float ReadSingle()
        {
            if (position + sizeof(float) <= Length)
            {
                float result = Unsafe.ReadUnaligned<float>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(float);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double ReadDouble()
        {
            if (position + sizeof(double) <= Length)
            {
                double result = Unsafe.ReadUnaligned<double>(ref Unsafe.AddByteOffset(ref startRef, position));
                position += sizeof(double);
                return result;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        public void Skip(int count)
        {
            if (position + count <= Length)
            {
                position += count;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        public int Read7BitEncodedInt()
        {
            // Unlike writing, we can't delegate to the 64-bit read on 64-bit platforms. The reason for this is that we want to stop consuming bytes if we encounter an integer overflow.
            uint result = 0;
            byte byteReadJustNow;

            // Read the integer 7 bits at a time. The high bit of the byte when on means to continue reading more bytes.
            // There are two failure cases: we've read more than 5 bytes, or the fifth byte is about to cause integer overflow.
            // This means that we can read the first 4 bytes without worrying about integer overflow.
            const int MaxBytesWithoutOverflow = 4;
            for (int shift = 0; shift < MaxBytesWithoutOverflow * 7; shift += 7)
            {
                // ReadByte handles end of stream cases for us.
                byteReadJustNow = ReadByte();
                result |= (byteReadJustNow & 0x7Fu) << shift;
                if (byteReadJustNow <= 0x7Fu)
                {
                    // early exit
                    return (int)result;
                }
            }

            // Read the 5th byte. Since we already read 28 bits, the value of this byte must fit within 4 bits (32 - 28), and it must not have the high bit set.
            byteReadJustNow = ReadByte();
            if (byteReadJustNow > 0b_1111u)
            {
                throw new InvalidDataException("Invalid 7-bit int!");
            }
            result |= (uint)byteReadJustNow << (MaxBytesWithoutOverflow * 7);
            return (int)result;
        }

        public long Read7BitEncodedInt64()
        {
            ulong result = 0;
            byte byteReadJustNow;

            // Read the integer 7 bits at a time. The high bit of the byte when on means to continue reading more bytes.
            // There are two failure cases: we've read more than 10 bytes, or the tenth byte is about to cause integer overflow.
            // This means that we can read the first 9 bytes without worrying about integer overflow.
            const int MaxBytesWithoutOverflow = 9;
            for (int shift = 0; shift < MaxBytesWithoutOverflow * 7; shift += 7)
            {
                // ReadByte handles end of stream cases for us.
                byteReadJustNow = ReadByte();
                result |= (byteReadJustNow & 0x7Ful) << shift;
                if (byteReadJustNow <= 0x7Fu)
                {
                    // early exit
                    return (long)result;
                }
            }

            // Read the 10th byte. Since we already read 63 bits, the value of this byte must fit within 1 bit (64 - 63), and it must not have the high bit set.
            byteReadJustNow = ReadByte();
            if (byteReadJustNow > 0b_1u)
            {
                throw new FormatException("Invalid 7-bit int!");
            }
            result |= (ulong)byteReadJustNow << (MaxBytesWithoutOverflow * 7);
            return (long)result;
        }

        public string ReadString()
        {
            int stringLength = Read7BitEncodedInt();
            if (stringLength < 0)
            {
                throw new InvalidDataException($"Invalid string length: {stringLength}");
            }
            else if (stringLength == 0)
            {
                return string.Empty;
            }
            decoder ??= charEncoding.GetDecoder();
            return charEncoding.GetString(ReadBytes(stringLength));
        }

        // BinaryReader assumes this reads one or two bytes only, and that this only gets 0 or 1 char, not 2!
        public int Read()
        {
            int charsRead = 0;
            int numBytes;
            decoder ??= charEncoding.GetDecoder();
            Span<byte> charBytes = stackalloc byte[128];
            char singleChar = '\0';

            while (charsRead == 0)
            {
                // We really want to know what the minimum number of bytes per char is for our encoding.
                // Otherwise for UnicodeEncoding we'd have to do ~1+log(n) reads to read n characters.
                // Assume 1 byte can be 1 char unless _2BytesPerChar is true.
                numBytes = twoBytesPerChar ? 2 : 1;

                int r = ReadByte();
                charBytes[0] = (byte)r;
                if (r == -1)
                {
                    numBytes = 0;
                }
                if (numBytes == 2)
                {
                    r = ReadByte();
                    charBytes[1] = (byte)r;
                    if (r == -1)
                    {
                        numBytes = 1;
                    }
                }
                if (numBytes == 0)
                {
                    return -1;
                }
                charsRead = decoder.GetChars(charBytes[..numBytes], new Span<char>(ref singleChar), flush: false);
            }
            return singleChar;
        }
    }
}