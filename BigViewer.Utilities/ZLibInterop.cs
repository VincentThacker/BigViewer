using System.Runtime.InteropServices;

namespace BigViewer.Utilities
{
    internal struct ZStream
    {
        internal nint nextIn;
        internal nint nextOut;
        internal unsafe byte* msg;
        private readonly nint internalState;
        internal uint availIn;
        internal uint availOut;
    }

    internal static partial class ZLibInterop
    {
        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_DeflateInit2_")]
        internal static unsafe partial CompressionErrorCode DeflateInit2_(ZStream* stream, CompressionLevel level, CompressionMethod method, int windowBits, int memLevel, CompressionStrategy strategy);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_Deflate")]
        internal static unsafe partial CompressionErrorCode Deflate(ZStream* stream, CompressionFlushCode flush);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_DeflateEnd")]
        internal static unsafe partial CompressionErrorCode DeflateEnd(ZStream* stream);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_DeflateReset")]
        internal static unsafe partial CompressionErrorCode DeflateReset(ZStream* stream);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_InflateInit2_")]
        internal static unsafe partial CompressionErrorCode InflateInit2_(ZStream* stream, int windowBits);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_InflateReset2_")]
        internal static unsafe partial CompressionErrorCode InflateReset2_(ZStream* stream, int windowBits);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_Inflate")]
        internal static unsafe partial CompressionErrorCode Inflate(ZStream* stream, CompressionFlushCode flush);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_InflateEnd")]
        internal static unsafe partial CompressionErrorCode InflateEnd(ZStream* stream);

        [LibraryImport("System.IO.Compression.Native_custom", EntryPoint = "CompressionNative_Crc32")]
        internal static unsafe partial uint crc32(uint crc, byte* buffer, int len);
    }
}