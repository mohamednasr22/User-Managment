using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class Address : ValueObject
{
	public string Line1 { get; }
	public string? Line2 { get; }
	public string City { get; }
	public string? State { get; }
	public string Country { get; }
	public string? PostalCode { get; }

	public Address(string line1, string? line2, string city, string? state, string country, string? postalCode)
	{
		if (string.IsNullOrWhiteSpace(line1))
		{
			throw new ArgumentException("Address line1 cannot be empty.", nameof(line1));
		}

		if (string.IsNullOrWhiteSpace(city))
		{
			throw new ArgumentException("City cannot be empty.", nameof(city));
		}

		if (string.IsNullOrWhiteSpace(country))
		{
			throw new ArgumentException("Country cannot be empty.", nameof(country));
		}

		Line1 = line1.Trim();
		Line2 = string.IsNullOrWhiteSpace(line2) ? null : line2.Trim();
		City = city.Trim();
		State = string.IsNullOrWhiteSpace(state) ? null : state.Trim();
		Country = country.Trim();
		PostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim();
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Line1.ToLowerInvariant();
		yield return Line2?.ToLowerInvariant();
		yield return City.ToLowerInvariant();
		yield return State?.ToLowerInvariant();
		yield return Country.ToLowerInvariant();
		yield return PostalCode?.ToLowerInvariant();
	}

	public override string ToString()
	{
		return string.Join(", ", new[] { Line1, Line2, City, State, Country, PostalCode }.Where(s => !string.IsNullOrWhiteSpace(s)));
	}
}


