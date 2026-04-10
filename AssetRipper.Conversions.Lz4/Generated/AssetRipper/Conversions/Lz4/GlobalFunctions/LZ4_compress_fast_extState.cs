namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_extState
{
	public unsafe static int Invoke(void* state, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		int num = acceleration;
		void* cctx = LZ4_initStream.Invoke(state, 16416L);
		if (num < 1)
		{
			num = 1;
		}
		if (num > 65537)
		{
			num = 65537;
		}
		if (maxOutputSize >= LZ4_compressBound.Invoke(inputSize))
		{
			if (inputSize < 65547)
			{
				return LZ4_compress_generic.Invoke(cctx, source, dest, inputSize, null, 0, 0, 3, 0, 0, num);
			}
			return LZ4_compress_generic.Invoke(cctx, source, dest, inputSize, null, 0, 0, 2, 0, 0, num);
		}
		if (inputSize < 65547)
		{
			return LZ4_compress_generic.Invoke(cctx, source, dest, inputSize, null, maxOutputSize, 1, 3, 0, 0, num);
		}
		return LZ4_compress_generic.Invoke(cctx, source, dest, inputSize, null, maxOutputSize, 1, 2, 0, 0, num);
	}
}
