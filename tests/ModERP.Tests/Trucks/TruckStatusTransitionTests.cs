using ModERP.Modules.Trucks.Domain.Entities;
using ModERP.Modules.Trucks.Domain.Enums;
using Xunit;

namespace ModERP.Tests.Trucks;

public sealed class TruckStatusTransitionTests
{
    [Theory]
    [InlineData(TruckStatus.Loading, TruckStatus.ToJob, true)]
    [InlineData(TruckStatus.ToJob, TruckStatus.AtJob, true)]
    [InlineData(TruckStatus.AtJob, TruckStatus.Returning, true)]
    [InlineData(TruckStatus.Returning, TruckStatus.Loading, true)]
    [InlineData(TruckStatus.Loading, TruckStatus.AtJob, false)]
    [InlineData(TruckStatus.ToJob, TruckStatus.Returning, false)]
    public void CanTransitionTo_Validates_Workflow(TruckStatus current, TruckStatus next, bool expected)
    {
        var truck = Truck.Create("ABC123", "Volvo", current, null);
        Assert.Equal(expected, truck.CanTransitionTo(next));
    }

    [Fact]
    public void OutOfService_Can_Be_Set_From_Any_Status()
    {
        var truck = Truck.Create("ABC123", "Volvo", TruckStatus.AtJob, null);
        Assert.True(truck.CanTransitionTo(TruckStatus.OutOfService));
    }

    [Fact]
    public void Any_Status_Can_Be_Set_When_Current_Status_Is_OutOfService()
    {
        var truck = Truck.Create("ABC123", "Volvo", TruckStatus.OutOfService, null);
        Assert.True(truck.CanTransitionTo(TruckStatus.Returning));
    }
}
