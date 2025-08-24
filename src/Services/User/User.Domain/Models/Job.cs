using System;
using System.Collections.Generic;
using User.Domain.Abstractions;
using User.Domain.ValueObjects;

namespace User.Domain.Models;

public sealed class Job : ValueObject
{
	public JobId Id { get; }
	public string LatinName { get; }
	public string LocalName { get; }

	public Job(JobId id, string latinName, string localName)
	{
		if (id is null) throw new ArgumentNullException(nameof(id));
		if (string.IsNullOrWhiteSpace(latinName)) throw new ArgumentException("Job Latin name cannot be empty.", nameof(latinName));
		if (string.IsNullOrWhiteSpace(localName)) throw new ArgumentException("Job Local name cannot be empty.", nameof(localName));

		Id = id;
		LatinName = latinName.Trim();
		LocalName = localName.Trim();
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Id;
		yield return LatinName.ToLowerInvariant();
		yield return LocalName;
	}

	public override string ToString() => $"{LatinName} ({LocalName})";
}
