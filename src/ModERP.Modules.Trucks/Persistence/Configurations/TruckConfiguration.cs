using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModERP.Modules.Trucks.Domain.Entities;

namespace ModERP.Modules.Trucks.Persistence.Configurations;

public sealed class TruckConfiguration : IEntityTypeConfiguration<Truck>
{
    public void Configure(EntityTypeBuilder<Truck> truck)
    {
        truck.ToTable("trucks_Trucks");
        truck.HasKey(x => x.Id);
        truck.Property(x => x.Code).HasMaxLength(32).IsRequired();
        truck.HasIndex(x => x.Code).IsUnique();
        truck.Property(x => x.Name).HasMaxLength(128).IsRequired();
        truck.Property(x => x.Description).HasMaxLength(1024);
        truck.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        truck.Property(x => x.CreatedAt).IsRequired();
        truck.Property(x => x.UpdatedAt).IsRequired();
    }
}
