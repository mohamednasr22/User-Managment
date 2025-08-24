using System;
using User.Domain.Abstractions;

namespace User.Domain.ValueObjects;

public sealed class LicenseInfo : ValueObject
{public LicenseInfo(
			string licenseNumber,
			DateOnly? issueDate,
			DateOnly? expiryDate
		)
		{
			LicenseNumber = licenseNumber;
			IssueDate = issueDate;
			ExpiryDate = expiryDate;
		}

		public string LicenseNumber { get; }
		public DateOnly? IssueDate { get; }
		public DateOnly? ExpiryDate { get; }

		protected override IEnumerable<object> GetEqualityComponents()
		{
			yield return LicenseNumber;
			yield return IssueDate;
			yield return ExpiryDate;
		}
}




