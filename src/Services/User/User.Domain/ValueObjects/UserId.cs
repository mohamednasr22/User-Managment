using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class UserId : ValueObject
{
	public string Value { get; }

	public UserId(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("User ID cannot be empty.", nameof(value));
		}
		Value = value.Trim();
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value.ToLowerInvariant();
	}

	public override string ToString() => Value;
}




