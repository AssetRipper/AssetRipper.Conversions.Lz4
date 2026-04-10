using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_fillHTable
{
	public unsafe static void Invoke(void* cctx, void* dict, long size)
	{
		unchecked
		{
			void* hashTable = &((LZ4HC_CCtx_internal*)cctx)->hashTable;
			void* hTable = (byte*)hashTable + 65536;
			int dictLimit = ((LZ4HC_CCtx_internal*)cctx)->dictLimit;
			int num = dictLimit + (int)size - 8;
			int i = ((LZ4HC_CCtx_internal*)cctx)->nextToUpdate;
			if ((ulong)size > 8uL)
			{
				for (; (uint)i < (uint)num; i += 3)
				{
					LZ4MID_addPosition.Invoke(hashTable, LZ4MID_hash4Ptr.Invoke((byte*)dict + (uint)i + (0L - (long)(uint)dictLimit)), i);
					LZ4MID_addPosition.Invoke(hTable, LZ4MID_hash8Ptr.Invoke((byte*)dict + (uint)i + 1 + (0L - (long)(uint)dictLimit)), i + 1);
				}
				for (i = (((ulong)size <= 32776uL) ? ((LZ4HC_CCtx_internal*)cctx)->nextToUpdate : (num - 32768)); (uint)i < (uint)num; i++)
				{
					LZ4MID_addPosition.Invoke(hTable, LZ4MID_hash8Ptr.Invoke((byte*)dict + (uint)i + (0L - (long)(uint)dictLimit)), i);
				}
				((LZ4HC_CCtx_internal*)cctx)->nextToUpdate = num;
			}
		}
	}
}
