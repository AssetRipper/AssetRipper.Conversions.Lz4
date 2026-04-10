using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;

namespace AssetRipper.Conversions.Lz4.GlobalVariables;

internal static partial class inc32table
{
	[FixedAddressValueType]
	private static InlineArray8_Int32 __value;

	public unsafe static InlineArray8_Int32* Pointer => unchecked((InlineArray8_Int32*)Unsafe.AsPointer(ref __value));

	public static InlineArray8_Int32 Value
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

	unsafe static inc32table()
	{
		Value = InlineArrayHelper.Create<InlineArray8_Int32, int>(new int[8] { 0, 1, 2, 1, 0, 4, 4, 4 });
		PointerIndices.Register(Pointer);
	}
}
