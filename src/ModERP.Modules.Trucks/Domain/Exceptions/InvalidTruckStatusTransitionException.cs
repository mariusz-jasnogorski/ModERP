using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Shared.Exceptions;

namespace ModERP.Modules.Trucks.Domain.Exceptions;

public sealed class InvalidTruckStatusTransitionException : DomainException
{
    public InvalidTruckStatusTransitionException(TruckStatus currentStatus, TruckStatus nextStatus)
        : base($"Invalid truck status transition: {currentStatus} -> {nextStatus}.") { }
}
