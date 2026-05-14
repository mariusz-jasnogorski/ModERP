using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ModERP.Modules.Trucks.Persistence;
using ModERP.Modules.Trucks.Domain.Enums;

#nullable disable

namespace ModERP.Modules.Trucks.Persistence.Migrations;

[DbContext(typeof(TruckDbContext))]
partial class TruckDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("ModERP.Modules.Trucks.Domain.Entities.Truck", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
            b.Property<string>("Code").IsRequired().HasMaxLength(32).HasColumnType("TEXT");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("TEXT");
            b.Property<string>("Description").HasMaxLength(1024).HasColumnType("TEXT");
            b.Property<string>("Name").IsRequired().HasMaxLength(128).HasColumnType("TEXT");
            b.Property<ModERP.Modules.Trucks.Domain.Enums.TruckStatus>("Status").IsRequired().HasMaxLength(32).HasColumnType("TEXT").HasConversion<string>();
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Code").IsUnique();
            b.ToTable("trucks_Trucks");
        });
    }
}
