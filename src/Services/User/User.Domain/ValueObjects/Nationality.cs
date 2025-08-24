using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class Nationality : ValueObject
{
	public string Value { get; }

	public Nationality(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Nationality cannot be empty.", nameof(value));
		}
		Value = value.Trim();
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value.ToLowerInvariant();
	}

	public override string ToString() => Value;
}




