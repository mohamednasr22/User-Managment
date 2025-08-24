using System;
using System.Text.RegularExpressions;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class Email : ValueObject
{
	private static readonly Regex EmailRegex = new(
		@"^[^@\s]+@[^@\s]+\.[^@\s]+$",
		RegexOptions.Compiled | RegexOptions.IgnoreCase);

	public string Value { get; }
	public bool IsConfidential { get; }

	public Email(string value, bool isConfidential)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Email cannot be empty.", nameof(value));
		}

		if (!EmailRegex.IsMatch(value))
		{
			throw new ArgumentException("Email format is invalid.", nameof(value));
		}

		Value = value.Trim();
		IsConfidential = isConfidential;
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Value.ToLowerInvariant();
		yield return IsConfidential;
	}

	public override string ToString() => Value;
}


