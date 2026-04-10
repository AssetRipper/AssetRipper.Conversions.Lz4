using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_continue
{
	public unsafe static int Invoke(void* LZ4_stream, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		int num = acceleration;
		unchecked
		{
			void* ptr = ((((LZ4_stream_t_internal*)LZ4_stream)->dictSize == 0) ? null : ((byte*)((LZ4_stream_t_internal*)LZ4_stream)->dictionary + (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize));
			LZ4_renormDictT.Invoke(LZ4_stream, inputSize);
			if (num < 1)
			{
				num = 1;
			}
			if (num > 65537)
			{
				num = 65537;
			}
			if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 4u && ptr != source && inputSize > 0 && ((LZ4_stream_t_internal*)LZ4_stream)->dictCtx == null)
			{
				((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 0;
				((LZ4_stream_t_internal*)LZ4_stream)->dictionary = source;
				ptr = source;
			}
			void* ptr2 = (byte*)source + inputSize;
			if (ptr2 > ((LZ4_stream_t_internal*)LZ4_stream)->dictionary && ptr2 < ptr)
			{
				((LZ4_stream_t_internal*)LZ4_stream)->dictSize = (int)((long)ptr - (long)ptr2);
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize > 65536u)
				{
					((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 65536;
				}
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 4u)
				{
					((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 0;
				}
				((LZ4_stream_t_internal*)LZ4_stream)->dictionary = (byte*)ptr + (0L - (long)(uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize);
			}
			if (ptr == source)
			{
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 65536u && (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < (uint)((LZ4_stream_t_internal*)LZ4_stream)->currentOffset)
				{
					return LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 1, 1, num);
				}
				return LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 1, 0, num);
			}
			int result;
			if (((LZ4_stream_t_internal*)LZ4_stream)->dictCtx != null)
			{
				if (inputSize > 4096)
				{
					llvm_memcpy_p0_p0_i64.Invoke(LZ4_stream, ((LZ4_stream_t_internal*)LZ4_stream)->dictCtx, 16416L, isVolatile: false);
					result = LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 2, 0, num);
				}
				else
				{
					result = LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 3, 0, num);
				}
			}
			else
			{
				result = (((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize >= 65536u || (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize >= (uint)((LZ4_stream_t_internal*)LZ4_stream)->currentOffset) ? LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 2, 0, num) : LZ4_compress_generic.Invoke(LZ4_stream, source, dest, inputSize, null, maxOutputSize, 1, 2, 2, 1, num));
			}
			((LZ4_stream_t_internal*)LZ4_stream)->dictionary = source;
			((LZ4_stream_t_internal*)LZ4_stream)->dictSize = inputSize;
			return result;
		}
	}
}
