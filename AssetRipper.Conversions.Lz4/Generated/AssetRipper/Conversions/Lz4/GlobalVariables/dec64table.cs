using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;

namespace AssetRipper.Conversions.Lz4.GlobalVariables;

internal static partial class dec64table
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

	unsafe static dec64table()
	{
		Value = InlineArrayHelper.Create<InlineArray8_Int32, int>(new int[8] { 0, 0, 0, -1, -4, 1, 2, 3 });
		PointerIndices.Register(Pointer);
	}
}
