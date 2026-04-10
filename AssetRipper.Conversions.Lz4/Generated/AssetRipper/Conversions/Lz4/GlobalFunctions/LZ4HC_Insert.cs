using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_Insert
{
	public unsafe static void Invoke(void* hc4, void* ip)
	{
		unchecked
		{
			void* chainTable = &((LZ4HC_CCtx_internal*)hc4)->chainTable;
			void* hashTable = &((LZ4HC_CCtx_internal*)hc4)->hashTable;
			void* prefixStart = ((LZ4HC_CCtx_internal*)hc4)->prefixStart;
			int dictLimit = ((LZ4HC_CCtx_internal*)hc4)->dictLimit;
			int num = (int)((long)ip - (long)prefixStart) + dictLimit;
			for (int i = ((LZ4HC_CCtx_internal*)hc4)->nextToUpdate; (uint)i < (uint)num; i++)
			{
				int num2 = LZ4HC_hashPtr.Invoke((byte*)prefixStart + (uint)i + (0L - (long)(uint)dictLimit));
				long num3 = (uint)(i - ((int*)hashTable)[(uint)num2]);
				if ((ulong)num3 > 65535uL)
				{
					num3 = 65535L;
				}
				((short*)chainTable)[(ushort)(short)i] = (short)num3;
				((int*)hashTable)[(uint)num2] = i;
			}
			((LZ4HC_CCtx_internal*)hc4)->nextToUpdate = num;
		}
	}
}
