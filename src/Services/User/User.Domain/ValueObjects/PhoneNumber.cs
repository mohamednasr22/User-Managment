using System;
using System.Text.RegularExpressions;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
	private static readonly Regex DigitsOnly = new(@"^[0-9]{6,20}$", RegexOptions.Compiled);

	public string Number { get; }
	public bool IsConfidential { get; }

	public PhoneNumber(string number, bool isConfidential)
	{
		if (string.IsNullOrWhiteSpace(number))
		{
			throw new ArgumentException("Phone number cannot be empty.", nameof(number));
		}

		var cleaned = number.Replace(" ", string.Empty).Replace("-", string.Empty);
		if (!DigitsOnly.IsMatch(cleaned))
		{
			throw new ArgumentException("Phone number must contain 6-20 digits.", nameof(number));
		}

		Number = cleaned;
		IsConfidential = isConfidential;
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Number;
		yield return IsConfidential;
	}

	public override string ToString() => Number;
}


