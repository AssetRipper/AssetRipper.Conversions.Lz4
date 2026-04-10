using System;

namespace AssetRipper.Conversions.Lz4.Helpers;

internal abstract partial class NameAttribute(string name) : Attribute
{
	public string Name { get; } = name;
}
