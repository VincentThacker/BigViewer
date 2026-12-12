using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace BigViewer.Utilities
{
    public enum ZLibStreamHandleState
    {
        NotInitialized,
        InitializedForDeflate,
        InitializedForInflate,
        Disposed
    }

    public sealed class ZLibStreamHandle : SafeHandle
    {
        private ZStream _zStream;
        private volatile ZLibStreamHandleState _initializationState;
        public override bool IsInvalid => handle == new nint(-1);
        public ZLibStreamHandleState InitializationState => _initializationState;

        public nint NextIn
        {
            get => _zStream.nextIn;
            set => _zStream.nextIn = value;
        }

        public uint AvailIn
        {
            get => _zStream.availIn;
            set => _zStream.availIn = value;
        }

        public nint NextOut
        {
            set => _zStream.nextOut = value;
        }

        public uint AvailOut
        {
            get => _zStream.availOut;
            set => _zStream.availOut = value;
        }

        public ZLibStreamHandle(bool inflate, int windowBits, CompressionLevel level, CompressionStrategy strategy) : base(new nint(-1), true)
        {
            _initializationState = ZLibStreamHandleState.NotInitialized;
            SetHandle(nint.Zero);
            try
            {
                if (inflate)
                {
                    InflateInit2_(windowBits);
                }
                else
                {
                    DeflateInit2_(level, windowBits, level == CompressionLevel.NoCompression ? 7 : 8, strategy);
                }
            }
            catch (Exception)
            {
                Dispose();
                throw;
            }
        }

        protected override bool ReleaseHandle()
        {
            return InitializationState switch
            {
                ZLibStreamHandleState.NotInitialized => true,
                ZLibStreamHandleState.InitializedForDeflate => DeflateEnd() == ErrorCode.Ok,
                ZLibStreamHandleState.InitializedForInflate => InflateEnd() == ErrorCode.Ok,
                ZLibStreamHandleState.Disposed => true,
                _ => false,
            };
        }

        private void EnsureState(ZLibStreamHandleState requiredState)
        {
            if (InitializationState != requiredState)
            {
                throw new InvalidOperationException("InitializationState != " + requiredState);
            }
        }

        private void EnsureNativeHandleInitialized(ErrorCode zlibErrorCode, string zlibErrorContext)
        {
            if (zlibErrorCode != ErrorCode.Ok)
            {
                string errorMessage = GetErrorMessage();
                throw new InvalidDataException("Error: " + zlibErrorCode switch
                {
                    ErrorCode.MemError => "ZLibErrorNotEnoughMemory",
                    ErrorCode.VersionError => "ZLibErrorVersionMismatch",
                    ErrorCode.StreamError => "ZLibErrorIncorrectInitParameters",
                    _ => "ZLibErrorUnexpected: " + zlibErrorCode.ToString(),
                } + "; Context: " + zlibErrorContext + "; Message: " + errorMessage);
            }
        }

        private unsafe void DeflateInit2_(CompressionLevel level, int windowBits, int memLevel, CompressionStrategy strategy)
        {
            ErrorCode zlibErrorCode;
            try
            {
                fixed (ZStream* zStream = &_zStream)
                {
                    zlibErrorCode = ZLibInterop.DeflateInit2_(zStream, level, CompressionMethod.Deflated, windowBits, memLevel, strategy);
                }
            }
            catch (Exception innerException)
            {
                throw new DllNotFoundException("ZLibErrorDLLLoadError", innerException);
            }
            EnsureNativeHandleInitialized(zlibErrorCode, "deflateInit2_");
            _initializationState = ZLibStreamHandleState.InitializedForDeflate;
        }

        public unsafe ErrorCode Deflate(FlushCode flush)
        {
            bool success = false;
            try
            {
                DangerousAddRef(ref success);
                EnsureState(ZLibStreamHandleState.InitializedForDeflate);
                fixed (ZStream* zStream = &_zStream)
                {
                    return ZLibInterop.Deflate(zStream, flush);
                }
            }
            finally
            {
                if (success)
                {
                    DangerousRelease();
                }
            }
        }

        public unsafe ErrorCode DeflateReset()
        {
            bool success = false;
            try
            {
                DangerousAddRef(ref success);
                EnsureState(ZLibStreamHandleState.InitializedForDeflate);
                fixed (ZStream* zStream = &_zStream)
                {
                    return ZLibInterop.DeflateReset(zStream);
                }
            }
            finally
            {
                if (success)
                {
                    DangerousRelease();
                }
            }
        }

        private unsafe ErrorCode DeflateEnd()
        {
            EnsureState(ZLibStreamHandleState.InitializedForDeflate);
            fixed (ZStream* zStream = &_zStream)
            {
                ErrorCode result = ZLibInterop.DeflateEnd(zStream);
                _initializationState = ZLibStreamHandleState.Disposed;
                return result;
            }
        }

        private unsafe void InflateInit2_(int windowBits)
        {
            ErrorCode zlibErrorCode;
            try
            {
                fixed (ZStream* zStream = &_zStream)
                {
                    zlibErrorCode = ZLibInterop.InflateInit2_(zStream, windowBits);
                }
            }
            catch (Exception innerException)
            {
                throw new DllNotFoundException("ZLibErrorDLLLoadError", innerException);
            }
            EnsureNativeHandleInitialized(zlibErrorCode, "inflateInit2_");
            _initializationState = ZLibStreamHandleState.InitializedForInflate;
        }

        public unsafe ErrorCode InflateReset2_(int windowBits)
        {
            bool success = false;
            try
            {
                DangerousAddRef(ref success);
                EnsureState(ZLibStreamHandleState.InitializedForInflate);
                fixed (ZStream* zStream = &_zStream)
                {
                    return ZLibInterop.InflateReset2_(zStream, windowBits);
                }
            }
            finally
            {
                if (success)
                {
                    DangerousRelease();
                }
            }
        }

        public unsafe ErrorCode Inflate(FlushCode flush)
        {
            bool success = false;
            try
            {
                DangerousAddRef(ref success);
                EnsureState(ZLibStreamHandleState.InitializedForInflate);
                fixed (ZStream* zStream = &_zStream)
                {
                    return ZLibInterop.Inflate(zStream, flush);
                }
            }
            finally
            {
                if (success)
                {
                    DangerousRelease();
                }
            }
        }

        private unsafe ErrorCode InflateEnd()
        {
            EnsureState(ZLibStreamHandleState.InitializedForInflate);
            fixed (ZStream* zStream = &_zStream)
            {
                ErrorCode result = ZLibInterop.InflateEnd(zStream);
                _initializationState = ZLibStreamHandleState.Disposed;
                return result;
            }
        }

        public unsafe string GetErrorMessage()
        {
            return Utf8StringMarshaller.ConvertToManaged(_zStream.msg) ?? string.Empty;
        }
    }
}