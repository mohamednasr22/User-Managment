using System;
using System.Collections.Generic;
using User.Domain.Abstractions;
using User.Domain.ValueObjects;

namespace User.Domain.Models;

public sealed class Speciality : ValueObject
{
	public SpecialityId Id { get; }
	public string LatinName { get; }
	public string LocalName { get; }

	public Speciality(SpecialityId id, string latinName, string localName)
	{
		if (id is null) throw new ArgumentNullException(nameof(id));
		if (string.IsNullOrWhiteSpace(latinName)) throw new ArgumentException("Speciality Latin name cannot be empty.", nameof(latinName));
		if (string.IsNullOrWhiteSpace(localName)) throw new ArgumentException("Speciality Local name cannot be empty.", nameof(localName));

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
