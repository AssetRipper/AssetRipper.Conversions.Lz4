namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_readLE16
{
	public unsafe static short Invoke(void* memPtr)
	{
		if (LZ4_isLittleEndian.Invoke() != 0)
		{
			return LZ4_read16.Invoke(memPtr);
		}
		return unchecked((short)((byte)(*(sbyte*)memPtr) | ((byte)((sbyte*)memPtr)[1] << 8)));
	}
}
