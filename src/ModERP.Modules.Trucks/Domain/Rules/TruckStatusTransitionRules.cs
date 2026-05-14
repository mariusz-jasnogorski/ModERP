using ModERP.Modules.Trucks.Domain.Enums;

namespace ModERP.Modules.Trucks.Domain.Rules;

public static class TruckStatusTransitionRules
{
    public static bool CanTransition(TruckStatus currentStatus, TruckStatus nextStatus)
    {
        if (nextStatus == currentStatus) return true;
        if (nextStatus == TruckStatus.OutOfService) return true;
        if (currentStatus == TruckStatus.OutOfService) return true;

        return currentStatus switch
        {
            TruckStatus.Loading => nextStatus == TruckStatus.ToJob,
            TruckStatus.ToJob => nextStatus == TruckStatus.AtJob,
            TruckStatus.AtJob => nextStatus == TruckStatus.Returning,
            TruckStatus.Returning => nextStatus == TruckStatus.Loading,
            _ => false
        };
    }
}
