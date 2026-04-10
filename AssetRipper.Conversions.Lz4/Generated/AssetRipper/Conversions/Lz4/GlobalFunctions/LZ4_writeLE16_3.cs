using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_writeLE16.3")]
[DemangledName("LZ4_writeLE16.3")]
internal static partial class LZ4_writeLE16_3
{
	public unsafe static void Invoke(void* memPtr, short value)
	{
		short num = value;
		if (LZ4_isLittleEndian_4.Invoke() != 0)
		{
			LZ4_write16_5.Invoke(memPtr, num);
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
