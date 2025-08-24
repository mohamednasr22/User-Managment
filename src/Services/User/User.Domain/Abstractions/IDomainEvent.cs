using System;

namespace User.Domain.Abstractions;

public interface IDomainEvent
{
	DateTime OccurredOnUtc { get; }
}




