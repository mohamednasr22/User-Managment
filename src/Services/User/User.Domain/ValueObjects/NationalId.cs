using System;
using User.Domain.Enums;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class NationalId : ValueObject
{
	public string Number { get; }
	public NationalIdType Type { get; }
	public DateOnly? ExpiryDate { get; }

	public NationalId(string number, NationalIdType type, DateOnly? expiryDate)
	{
		if (string.IsNullOrWhiteSpace(number))
		{
			throw new ArgumentException("National ID number cannot be empty.", nameof(number));
		}

		Number = number.Trim();
		Type = type;
		ExpiryDate = expiryDate;
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Number.ToLowerInvariant();
		yield return Type;
		yield return ExpiryDate;
	}
}


