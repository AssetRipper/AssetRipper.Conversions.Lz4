using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;

namespace AssetRipper.Conversions.Lz4.GlobalVariables;

[MangledName("??_C@_06NANONOKP@1?410?40?$AA@")]
[DemangledName("\"1.10.0\"")]
internal static partial class String
{
	[FixedAddressValueType]
	private static InlineArray7_SByte __value;

	public unsafe static InlineArray7_SByte* Pointer => unchecked((InlineArray7_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray7_SByte Value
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

	unsafe static String()
	{
		Value = InlineArrayHelper.Create<InlineArray7_SByte, byte>("1.10.0\0"u8);
		PointerIndices.Register(Pointer);
	}
}
