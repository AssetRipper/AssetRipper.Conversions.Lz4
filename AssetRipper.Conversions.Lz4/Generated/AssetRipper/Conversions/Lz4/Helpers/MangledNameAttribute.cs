using System;

namespace AssetRipper.Conversions.Lz4.Helpers;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
internal sealed partial class MangledNameAttribute : NameAttribute
{
	public MangledNameAttribute(string name)
		: base(name)
	{
	}
}
