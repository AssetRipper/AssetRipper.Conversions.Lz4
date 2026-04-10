using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalVariables;

[MangledName("__const.LZ4_isLittleEndian.one.9")]
[DemangledName("__const.LZ4_isLittleEndian.one.9")]
internal static partial class _9
{
	[FixedAddressValueType]
	private static anon __value;

	public unsafe static anon* Pointer => unchecked((anon*)Unsafe.AsPointer(ref __value));

	public static anon Value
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

	unsafe static _9()
	{
		Value = new anon
		{
			field_0 = 1
		};
		PointerIndices.Register(Pointer);
	}
}
