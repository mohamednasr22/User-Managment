using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class SpecialityId : ValueObject
{
	public Guid Value { get; }

	public SpecialityId(Guid value)
	{
		if (value == Guid.Empty)
		{
			throw new ArgumentException("Speciality ID cannot be empty.", nameof(value));
		}

		Value = value;
	}

	public static SpecialityId Create() => new(Guid.NewGuid());

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value;
	}

	public override string ToString() => Value.ToString();

	public static implicit operator Guid(SpecialityId id) => id.Value;
}


