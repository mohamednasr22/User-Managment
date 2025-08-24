using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class DepartmentId : ValueObject
{
	public Guid Value { get; }

	public DepartmentId(Guid value)
	{
		if (value == Guid.Empty)
		{
			throw new ArgumentException("Department ID cannot be empty.", nameof(value));
		}

		Value = value;
	}

	public static DepartmentId Create() => new(Guid.NewGuid());

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value;
	}

	public override string ToString() => Value.ToString();

	public static implicit operator Guid(DepartmentId id) => id.Value;
}


