using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class BlsCertification : ValueObject
{
	public bool HasCertification { get; }
	public DateOnly? ExpiryDate { get; }

	public BlsCertification(bool hasCertification, DateOnly? expiryDate)
	{
		HasCertification = hasCertification;
		ExpiryDate = expiryDate;
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return HasCertification;
		yield return ExpiryDate;
	}
}




