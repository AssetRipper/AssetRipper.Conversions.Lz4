using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.InlineArrays;

[InlineArray(65536)]
public partial struct InlineArray65536_Int16 : IEquatable<InlineArray65536_Int16>, IEqualityOperators<InlineArray65536_Int16, InlineArray65536_Int16, bool>, IEnumerable, IInlineArray<InlineArray65536_Int16, short>, IInlineArray<InlineArray65536_Int16, ushort>, IInlineArray<InlineArray65536_Int16, char>
{
	private short __element0;

	public static int Length => 65536;

	public static bool operator ==(InlineArray65536_Int16 x, InlineArray65536_Int16 y)
	{
		return InlineArrayHelper.Equals<InlineArray65536_Int16, short>(x, y);
	}

	public static bool operator !=(InlineArray65536_Int16 x, InlineArray65536_Int16 y)
	{
		return !(x == y);
	}

	public bool Equals(InlineArray65536_Int16 other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		if (other is InlineArray65536_Int16)
		{
			return Equals((InlineArray65536_Int16)other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return this.GetHashCode<InlineArray65536_Int16, short>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<short>)this).GetEnumerator();
	}
}
