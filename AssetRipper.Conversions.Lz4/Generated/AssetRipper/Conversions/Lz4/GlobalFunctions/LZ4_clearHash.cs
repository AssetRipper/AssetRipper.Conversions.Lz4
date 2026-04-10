using System;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_clearHash
{
	public unsafe static void Invoke(int h, void* tableBase, int tableType)
	{
		unchecked
		{
			switch (tableType)
			{
			case 0:
				break;
			case 1:
				*(IntPtr*)((byte*)tableBase + (nint)(uint)h * (nint)sizeof(void*)) = (nint)0;
				break;
			case 2:
				((int*)tableBase)[(uint)h] = 0;
				break;
			case 3:
				((short*)tableBase)[(uint)h] = 0;
				break;
			}
		}
	}
}
