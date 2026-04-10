namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStream_fast
{
	public unsafe static void Invoke(void* ctx)
	{
		LZ4_prepareTable.Invoke(ctx, 0, 2);
	}
}
