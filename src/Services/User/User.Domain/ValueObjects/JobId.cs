using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class JobId : ValueObject
{
	public Guid Value { get; }

	public JobId(Guid value)
	{
		if (value == Guid.Empty)
		{
			throw new ArgumentException("Job ID cannot be empty.", nameof(value));
		}

		Value = value;
	}

	public static JobId Create() => new(Guid.NewGuid());

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value;
	}

	public override string ToString() => Value.ToString();

	public static implicit operator Guid(JobId id) => id.Value;
}


