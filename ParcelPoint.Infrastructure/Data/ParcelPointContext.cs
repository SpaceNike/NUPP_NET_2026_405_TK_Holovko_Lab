using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.Infrastructure.Data;

// Контекст наслідується від IdentityDbContext: у БД додаються таблиці AspNetUsers, AspNetRoles тощо
public class ParcelPointContext : IdentityDbContext<UserModel>
{
    public ParcelPointContext(DbContextOptions<ParcelPointContext> options) : base(options) { }

    public DbSet<PersonModel> People => Set<PersonModel>();
    public DbSet<CustomerModel> Customers => Set<CustomerModel>();
    public DbSet<CourierModel> Couriers => Set<CourierModel>();
    public DbSet<LoyaltyCardModel> LoyaltyCards => Set<LoyaltyCardModel>();
    public DbSet<PickupPointModel> PickupPoints => Set<PickupPointModel>();
    public DbSet<ParcelLockerModel> ParcelLockers => Set<ParcelLockerModel>();
    public DbSet<ParcelModel> Parcels => Set<ParcelModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Наслідування людей: Table-per-Type ----
        modelBuilder.Entity<PersonModel>(e =>
        {
            e.UseTptMappingStrategy();
            e.ToTable("People");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            e.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            e.HasIndex(x => x.Phone);
        });
        modelBuilder.Entity<CustomerModel>(e =>
        {
            e.ToTable("Customers");
            e.Property(x => x.Email).IsRequired().HasMaxLength(120);
            e.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<CourierModel>(e =>
        {
            e.ToTable("Couriers");
            e.Property(x => x.VehicleType).HasMaxLength(40);
        });

        // ---- Один-до-одного: Customer <-> LoyaltyCard ----
        modelBuilder.Entity<LoyaltyCardModel>(e =>
        {
            e.ToTable("LoyaltyCards");
            e.HasKey(x => x.Id);
            e.Property(x => x.CardNumber).IsRequired().HasMaxLength(16);
            e.HasIndex(x => x.CardNumber).IsUnique();
            e.Property(x => x.Level).HasMaxLength(20);
            e.HasOne(x => x.Customer)
                .WithOne(c => c.LoyaltyCard)
                .HasForeignKey<LoyaltyCardModel>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- Наслідування пунктів видачі: Table-per-Type ----
        modelBuilder.Entity<PickupPointModel>(e =>
        {
            e.UseTptMappingStrategy();
            e.ToTable("PickupPoints");
            e.HasKey(x => x.Id);
            e.Property(x => x.City).IsRequired().HasMaxLength(60);
            e.Property(x => x.Address).IsRequired().HasMaxLength(200);
        });
        modelBuilder.Entity<ParcelLockerModel>().ToTable("ParcelLockers");

        // ---- Користувач: необов'язковий зв'язок один-до-одного з клієнтом ----
        modelBuilder.Entity<UserModel>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(150);
            e.HasOne(x => x.Customer).WithOne()
                .HasForeignKey<UserModel>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ---- Один-до-багатьох: посилки ----
        modelBuilder.Entity<ParcelModel>(e =>
        {
            e.ToTable("Parcels");
            e.HasKey(x => x.Id);
            e.Property(x => x.TrackingNumber).IsRequired().HasMaxLength(20);
            e.HasIndex(x => x.TrackingNumber).IsUnique();
            e.Property(x => x.DeclaredValue).HasPrecision(12, 2);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(x => x.Customer).WithMany(c => c.Parcels)
                .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.PickupPoint).WithMany(p => p.Parcels)
                .HasForeignKey(x => x.PickupPointId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Courier).WithMany(c => c.Parcels)
                .HasForeignKey(x => x.CourierId).OnDelete(DeleteBehavior.SetNull);
        });

        // ---- Багато-до-багатьох: Courier <-> PickupPoint через таблицю CourierPickupPoints ----
        modelBuilder.Entity<CourierModel>()
            .HasMany(c => c.PickupPoints)
            .WithMany(p => p.Couriers)
            .UsingEntity<Dictionary<string, object>>(
                "CourierPickupPoints",
                r => r.HasOne<PickupPointModel>().WithMany().HasForeignKey("PickupPointId"),
                l => l.HasOne<CourierModel>().WithMany().HasForeignKey("CourierId"),
                j => j.HasKey("CourierId", "PickupPointId"));
    }
}
