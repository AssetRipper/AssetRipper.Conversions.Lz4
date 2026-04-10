using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalVariables;

internal static partial class k_clTable
{
	[FixedAddressValueType]
	private static InlineArray13_LZ4HC_match_t __value;

	public unsafe static InlineArray13_LZ4HC_match_t* Pointer => unchecked((InlineArray13_LZ4HC_match_t*)Unsafe.AsPointer(ref __value));

	public static InlineArray13_LZ4HC_match_t Value
	{
		get
		{
			return __value;
		}
		set
		{
			__value = value;
		}
	}

	unsafe static k_clTable()
	{
		Value = new InlineArrayBuilder<InlineArray13_LZ4HC_match_t, LZ4HC_match_t>
		{
			new LZ4HC_match_t
			{
				strat = 0,
				nbSearches = 2,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 0,
				nbSearches = 2,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 0,
				nbSearches = 2,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 4,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 8,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 16,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 32,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 64,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 128,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 1,
				nbSearches = 256,
				targetLength = 16
			},
			new LZ4HC_match_t
			{
				strat = 2,
				nbSearches = 96,
				targetLength = 64
			},
			new LZ4HC_match_t
			{
				strat = 2,
				nbSearches = 512,
				targetLength = 128
			},
			new LZ4HC_match_t
			{
				strat = 2,
				nbSearches = 16384,
				targetLength = 4096
			}
		};
		PointerIndices.Register(Pointer);
	}
}
