using Microsoft.EntityFrameworkCore;
using Peach.TriathlonShop.Database.Models;

namespace Peach.TriathlonShop.Database;

public class TriathlonShopDbContext(DbContextOptions<TriathlonShopDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderRow> OrderRows => Set<OrderRow>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<TransportOrder> TransportOrders => Set<TransportOrder>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<OrderEvent> OrderEvents => Set<OrderEvent>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Route> Routes => Set<Route>();

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<AirportEntity> Airports => Set<AirportEntity>();
    public DbSet<AirportScheduleEntity> AirportSchedules => Set<AirportScheduleEntity>();
    public DbSet<FlightRequestEntity> FlightRequests => Set<FlightRequestEntity>();
    public DbSet<FlightRoute> FlightRoutes => Set<FlightRoute>();
    public DbSet<FlightWaypoint> FlightWaypoints => Set<FlightWaypoint>();

    public DbSet<WarehouseShipToCountry> WarehouseShipToCountries => Set<WarehouseShipToCountry>();

    private const string DefaultSchema = "dbo";
    private const string DefaultTimestampSql = "SYSDATETIMEOFFSET()";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.ToTable(nameof(Article), DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable(nameof(Customer), DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("SalesOrder", DefaultSchema);

            entity.Property(e => e.Status)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<OrderRow>(entity =>
        {
            entity.ToTable("SalesOrderRow", DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("CustomerNotification", DefaultSchema);

            entity.Property(e => e.OrderStatus)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<TransportOrder>(entity =>
        {
            entity.ToTable(nameof(TransportOrder), DefaultSchema);

            entity.Property(e => e.Status)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable(nameof(Invoice), DefaultSchema);

            entity.Property(e => e.Status)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<OrderEvent>(entity =>
        {
            entity.ToTable(nameof(OrderEvent), DefaultSchema);

            entity.Property(e => e.Status)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable(nameof(Warehouse), DefaultSchema);

            entity.HasOne(w => w.Location)
                  .WithMany()
                  .HasForeignKey(w => w.LocationId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(w => w.WarehouseShipToCountries)
                  .WithOne(x => x.Warehouse)
                  .HasForeignKey(x => x.WarehouseId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.ToTable(nameof(Stock), DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable(nameof(Location), DefaultSchema);

            entity.HasOne(l => l.Country)
                  .WithMany()
                  .HasForeignKey(l => l.CountryId)
                  .HasConstraintName("FK_Location_Country")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.City)
                  .WithMany()
                  .HasForeignKey(l => l.CityId)
                  .HasConstraintName("FK_Location_City")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Airport)
                  .WithMany()
                  .HasForeignKey(l => l.AirportId)
                  .HasConstraintName("FK_Location_Airport")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.ToTable(nameof(Route), DefaultSchema);

            entity.HasOne(r => r.StartLocation)
                  .WithMany()
                  .HasForeignKey(r => r.StartLocationId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(r => r.EndLocation)
                  .WithMany()
                  .HasForeignKey(r => r.EndLocationId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.RouteStatus)
                  .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<CountryEntity>(entity =>
        {
            entity.ToTable(CountryEntity.TableName, DefaultSchema);

            entity.Property(e => e.Name)
                  .HasColumnName("CountryName");

            entity.Property(e => e.ContinentCode)
                  .HasConversion<string>();

            entity.HasMany(c => c.WarehouseShipToCountries)
                  .WithOne(x => x.Country);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable(nameof(City), DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<AirportEntity>(entity =>
        {
            entity.ToTable(AirportEntity.TableName, DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<AirportScheduleEntity>(entity =>
        {
            entity.ToTable(AirportScheduleEntity.TableName, DefaultSchema);

            entity.Property(e => e.Status)
                  .HasColumnName("FlightStatus");

            entity.HasOne(a => a.OriginAirport)
                  .WithMany()
                  .HasForeignKey(a => a.OriginAirportId)
                  .HasConstraintName("FK_AirportSchedule_OriginAirport")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<FlightRequestEntity>(entity =>
        {
            entity.ToTable(FlightRequestEntity.TableName, DefaultSchema);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<FlightRoute>(entity =>
        {
            entity.ToTable(FlightRoute.TableName, DefaultSchema);

            entity.Property(e => e.TransportOrderId)
                  .IsRequired();

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<FlightWaypoint>(entity =>
        {
            entity.ToTable(FlightWaypoint.TableName, DefaultSchema);

            entity.HasOne(e => e.FlightRoute)
                  .WithMany(r => r.FlightWaypoints)
                  .HasForeignKey(e => e.FlightRouteId)
                  .HasConstraintName("FK_FlightWaypoint_FlightRoute")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });

        modelBuilder.Entity<WarehouseShipToCountry>(entity =>
        {
            entity.ToTable(nameof(WarehouseShipToCountry), DefaultSchema);

            entity.HasOne(w => w.Warehouse)
                  .WithMany(x => x.WarehouseShipToCountries)
                  .HasForeignKey(w => w.WarehouseId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(c => c.Country)
                  .WithMany(x => x.WarehouseShipToCountries)
                  .HasForeignKey(c => c.CountryId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql(DefaultTimestampSql);
        });
    }
}