using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.InlineArrays;

[InlineArray(13)]
public partial struct InlineArray13_cParams_t : IEquatable<InlineArray13_cParams_t>, IEqualityOperators<InlineArray13_cParams_t, InlineArray13_cParams_t, bool>, IEnumerable, IInlineArray<InlineArray13_cParams_t, cParams_t>
{
	private cParams_t __element0;

	public static int Length => 13;

	public static bool operator ==(InlineArray13_cParams_t x, InlineArray13_cParams_t y)
	{
		return InlineArrayHelper.Equals<InlineArray13_cParams_t, cParams_t>(x, y);
	}

	public static bool operator !=(InlineArray13_cParams_t x, InlineArray13_cParams_t y)
	{
		return !(x == y);
	}

	public bool Equals(InlineArray13_cParams_t other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		if (other is InlineArray13_cParams_t)
		{
			return Equals((InlineArray13_cParams_t)other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return this.GetHashCode<InlineArray13_cParams_t, cParams_t>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<cParams_t>)this).GetEnumerator();
	}
}
