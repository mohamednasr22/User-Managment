using System;
using User.Domain.Abstractions;

namespace User.Domain.Events;

public sealed class StaffUserCreated : IDomainEvent
{
	public StaffUserCreated(Guid staffUserId)
	{
		StaffUserId = staffUserId;
		OccurredOnUtc = DateTime.UtcNow;
	}

	public Guid StaffUserId { get; }
	public DateTime OccurredOnUtc { get; }
}


