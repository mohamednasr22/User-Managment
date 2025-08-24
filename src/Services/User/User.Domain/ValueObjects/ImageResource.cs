using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class ImageResource : ValueObject
{
	public string? Url { get; }

	public ImageResource(string? url)
	{
		Url = string.IsNullOrWhiteSpace(url) ? null : url.Trim();
	}

	protected override IEnumerable<object?> GetEqualityComponents()
	{
		yield return Url?.ToLowerInvariant();
	}
}




