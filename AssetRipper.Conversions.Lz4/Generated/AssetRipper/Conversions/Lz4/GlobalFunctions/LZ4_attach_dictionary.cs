using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_attach_dictionary
{
	public unsafe static void Invoke(void* workingStream, void* dictionaryStream)
	{
		void* ptr = ((dictionaryStream != null) ? dictionaryStream : null);
		unchecked
		{
			if (ptr != null)
			{
				if (((LZ4_stream_t_internal*)workingStream)->currentOffset == 0)
				{
					((LZ4_stream_t_internal*)workingStream)->currentOffset = 65536;
				}
				if (((LZ4_stream_t_internal*)ptr)->dictSize == 0)
				{
					ptr = null;
				}
			}
			((LZ4_stream_t_internal*)workingStream)->dictCtx = ptr;
		}
	}
}
