using System.Buffers;
using System.Runtime.InteropServices;

namespace BigViewer.Utilities
{
    public enum CompressionFlushCode
    {
        NoFlush = 0,
        SyncFlush = 2,
        Finish = 4,
        Block = 5
    }

    public enum CompressionErrorCode
    {
        Ok = 0,
        StreamEnd = 1,
        StreamError = -2,
        DataError = -3,
        MemError = -4,
        BufError = -5,
        VersionError = -6
    }

    public enum CompressionStrategy
    {
        DefaultStrategy,
        Filtered,
        HuffmanOnly,
        RunLengthEncoding,
        Fixed
    }

    public enum CompressionMethod
    {
        Deflated = 8
    }

    public enum CompressionLevel
    {
        NoCompression = 0,
        BestSpeed = 1,
        DefaultCompression = -1,
        BestCompression = 9
    }

    public static class Compression
    {
        public const int defaultDeflateWindowBits = -15;
        public const int defaultZLibWindowBits = 15;

        public static int GetMaxCompressedLength(int inputLength)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(inputLength);
            // This method does not know which windowLog2 or quality the caller will use, so compute the maximum of the bounds used by zlib-ng's deflateBound().
            // The code below mimics the logic to compute the maximum possible size returned by deflateBound.
            // Our API doesn't expose all knobs so z_stream's strstart and gzhead are always null. We also don't handle the s390 corner case.
            uint sourceLength = (uint)inputLength;
            const uint wrapLength = 6; // GZIP_WRAPLEN is 18, GZipEncoder compensates for the rest
            uint maxCompressedLength = sourceLength + ((sourceLength + 7) >> 3) + ((sourceLength + 63) >> 6) + 5;
            uint storedBlockBound = sourceLength + (sourceLength >> 5) + (sourceLength >> 7) + (sourceLength >> 11) + 7;
            maxCompressedLength = Math.Max(maxCompressedLength, storedBlockBound) + wrapLength;

            if (maxCompressedLength > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(inputLength));
            }
            return (int)maxCompressedLength;
        }

        public static unsafe int CompressZLib(ReadOnlySpan<byte> input, Stream output, int bufferSize = 65536)
        {
            byte[] buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
            int totalBytesRead = 0;
            fixed (byte* inputPtr = &MemoryMarshal.GetReference(input))
            fixed (byte* bufPtr = &MemoryMarshal.GetArrayDataReference(buffer))
            {
                try
                {
                    ZLibStreamHandle handle = new ZLibStreamHandle(false, defaultZLibWindowBits, CompressionLevel.BestCompression, CompressionStrategy.DefaultStrategy)
                    {
                        NextIn = (nint)inputPtr,
                        AvailIn = (uint)input.Length
                    };
                    CompressionErrorCode errCode = CompressionErrorCode.Ok;
                    while (handle.AvailIn > 0)
                    {
                        handle.NextOut = (nint)bufPtr;
                        handle.AvailOut = (uint)bufferSize;
                        errCode = handle.Deflate(CompressionFlushCode.NoFlush);
                        int bytesRead = bufferSize - (int)handle.AvailOut;
                        if (bytesRead > 0)
                        {
                            output.Write(buffer, 0, bytesRead);
                            totalBytesRead += bytesRead;
                        }
                    }
                    do
                    {
                        handle.NextOut = (nint)bufPtr;
                        handle.AvailOut = (uint)bufferSize;
                        errCode = handle.Deflate(CompressionFlushCode.Finish);
                        int bytesRead = bufferSize - (int)handle.AvailOut;
                        if (bytesRead > 0)
                        {
                            output.Write(buffer, 0, bytesRead);
                            totalBytesRead += bytesRead;
                        }
                    } while (errCode != CompressionErrorCode.StreamEnd);
                    handle.AvailIn = 0;
                    handle.NextIn = nint.Zero;
                    handle.Dispose();
                    return totalBytesRead;
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }
            }
        }

        public static unsafe int DecompressZLib(ReadOnlySpan<byte> input, Stream output, int bufferSize = 65536)
        {
            byte[] buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
            int totalBytesRead = 0;
            fixed (byte* inputPtr = &MemoryMarshal.GetReference(input))
            fixed (byte* bufPtr = &MemoryMarshal.GetArrayDataReference(buffer))
            {
                try
                {
                    ZLibStreamHandle handle = new ZLibStreamHandle(true, defaultZLibWindowBits, CompressionLevel.DefaultCompression, CompressionStrategy.DefaultStrategy)
                    {
                        NextIn = (nint)inputPtr,
                        AvailIn = (uint)input.Length
                    };
                    CompressionErrorCode errCode = CompressionErrorCode.Ok;
                    while (true)
                    {
                        handle.NextOut = (nint)bufPtr;
                        handle.AvailOut = (uint)bufferSize;
                        errCode = handle.Inflate(CompressionFlushCode.NoFlush);
                        int bytesRead = bufferSize - (int)handle.AvailOut;
                        if (bytesRead > 0)
                        {
                            output.Write(buffer, 0, bytesRead);
                            totalBytesRead += bytesRead;
                        }
                        else
                        {
                            break;
                        }
                        if (errCode == CompressionErrorCode.Ok)
                        {
                            continue;
                        }
                        else if (errCode == CompressionErrorCode.StreamEnd)
                        {
                            break;
                        }
                        else
                        {
                            throw new InvalidDataException($"Decompression error: {errCode}");
                        }
                    }
                    handle.AvailIn = 0;
                    handle.NextIn = nint.Zero;
                    handle.Dispose();
                    return totalBytesRead;
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }
            }
        }
    }
}
