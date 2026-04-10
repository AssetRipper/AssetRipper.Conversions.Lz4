using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_clearTables
{
	public unsafe static void Invoke(void* hc4)
	{
		unchecked
		{
			llvm_memset_p0_i64.Invoke(&((LZ4HC_CCtx_internal*)hc4)->hashTable, 0, 131072L, isVolatile: false);
			llvm_memset_p0_i64.Invoke(&((LZ4HC_CCtx_internal*)hc4)->chainTable, -1, 131072L, isVolatile: false);
		}
	}
}
