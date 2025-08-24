using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class PasswordHash : ValueObject
{
	public string Value { get; }

	public PasswordHash(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Password hash cannot be empty.", nameof(value));
		}
		Value = value;
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value;
	}
}




