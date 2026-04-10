namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_writeLE16
{
	public unsafe static void Invoke(void* memPtr, short value)
	{
		short num = value;
		if (LZ4_isLittleEndian.Invoke() != 0)
		{
			LZ4_write16.Invoke(memPtr, num);
			return;
		}
		void* ptr = memPtr;
		unchecked
		{
			*(sbyte*)ptr = (sbyte)num;
			((sbyte*)ptr)[1] = (sbyte)((ushort)num >> 8);
		}
	}
}
