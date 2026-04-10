namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_generic
{
	public unsafe static int Invoke(void* cctx, void* src, void* dst, int srcSize, void* inputConsumed, int dstCapacity, int outputDirective, int tableType, int dictDirective, int dictIssue, int acceleration)
	{
		unchecked
		{
			if ((uint)srcSize > 2113929216u)
			{
				return 0;
			}
			if (srcSize == 0)
			{
				if (outputDirective != 0 && dstCapacity <= 0)
				{
					return 0;
				}
				*(sbyte*)dst = 0;
				if (outputDirective == 2)
				{
					*(int*)inputConsumed = 0;
				}
				return 1;
			}
			return LZ4_compress_generic_validated.Invoke(cctx, src, dst, srcSize, inputConsumed, dstCapacity, outputDirective, tableType, dictDirective, dictIssue, acceleration);
		}
	}
}
