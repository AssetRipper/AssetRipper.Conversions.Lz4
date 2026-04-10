using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_attach_HC_dictionary
{
	public unsafe static void Invoke(void* working_stream, void* dictionary_stream)
	{
		unchecked((LZ4HC_CCtx_internal*)working_stream)->dictCtx = ((dictionary_stream == null) ? null : dictionary_stream);
	}
}
