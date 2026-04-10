namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_readLE64
{
	public unsafe static long Invoke(void* memPtr)
	{
		if (LZ4_isLittleEndian_4.Invoke() != 0)
		{
			return LZ4_read64.Invoke(memPtr);
		}
		return unchecked((long)((byte)(*(sbyte*)memPtr) | ((ulong)(byte)((sbyte*)memPtr)[1] << 8) | ((ulong)(byte)((sbyte*)memPtr)[2] << 16) | ((ulong)(byte)((sbyte*)memPtr)[3] << 24) | ((ulong)(byte)((sbyte*)memPtr)[4] << 32) | ((ulong)(byte)((sbyte*)memPtr)[5] << 40) | ((ulong)(byte)((sbyte*)memPtr)[6] << 48) | ((ulong)(byte)((sbyte*)memPtr)[7] << 56)));
	}
}
