using Xunit;

using ModERP.Modules.Trucks.Domain.Entities;
using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Modules.Trucks.Domain.Exceptions;

namespace ModERP.Tests.Trucks;

public sealed class TruckStatusTransitionFullMatrixTests
{
    [Theory]
    [InlineData(TruckStatus.Loading, TruckStatus.ToJob)]
    [InlineData(TruckStatus.ToJob, TruckStatus.AtJob)]
    [InlineData(TruckStatus.AtJob, TruckStatus.Returning)]
    [InlineData(TruckStatus.Returning, TruckStatus.Loading)]
    [InlineData(TruckStatus.Loading, TruckStatus.OutOfService)]
    [InlineData(TruckStatus.ToJob, TruckStatus.OutOfService)]
    [InlineData(TruckStatus.AtJob, TruckStatus.OutOfService)]
    [InlineData(TruckStatus.Returning, TruckStatus.OutOfService)]
    [InlineData(TruckStatus.OutOfService, TruckStatus.Loading)]
    [InlineData(TruckStatus.OutOfService, TruckStatus.ToJob)]
    [InlineData(TruckStatus.OutOfService, TruckStatus.AtJob)]
    [InlineData(TruckStatus.OutOfService, TruckStatus.Returning)]
    public void Allowed_transition_changes_status(TruckStatus current, TruckStatus next)
    {
        var truck = Truck.Create("TRK777", "Transition Test Truck", current, null);

        truck.ChangeStatus(next);

        Assert.Equal(next, truck.Status);
    }

    [Theory]
    [InlineData(TruckStatus.Loading, TruckStatus.AtJob)]
    [InlineData(TruckStatus.Loading, TruckStatus.Returning)]
    [InlineData(TruckStatus.ToJob, TruckStatus.Loading)]
    [InlineData(TruckStatus.ToJob, TruckStatus.Returning)]
    [InlineData(TruckStatus.AtJob, TruckStatus.Loading)]
    [InlineData(TruckStatus.Returning, TruckStatus.ToJob)]
    public void Invalid_transition_throws(TruckStatus current, TruckStatus next)
    {
        var truck = Truck.Create("TRK778", "Transition Test Truck", current, null);

        Assert.Throws<InvalidTruckStatusTransitionException>(() => truck.ChangeStatus(next));
    }
}
