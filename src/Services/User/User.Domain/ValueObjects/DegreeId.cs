using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class DegreeId : ValueObject
{
	public Guid Value { get; }

	public DegreeId(Guid value)
	{
		if (value == Guid.Empty)
		{
			throw new ArgumentException("Degree ID cannot be empty.", nameof(value));
		}

		Value = value;
	}

	public static DegreeId Create() => new(Guid.NewGuid());

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value;
	}

	public override string ToString() => Value.ToString();

	public static implicit operator Guid(DegreeId id) => id.Value;
}


