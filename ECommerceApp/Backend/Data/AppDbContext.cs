using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    private static readonly DateTime SeedDate = new(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc);

    private const string AdminRoleId = "11111111-1111-1111-1111-111111111111";
    private const string NormalRoleId = "22222222-2222-2222-2222-222222222222";
    private const string AdminUserId = "33333333-3333-3333-3333-333333333333";
    private const string NormalUserId = "44444444-4444-4444-4444-444444444444";
    private const string AdminEmail = "admin@ecommerce.com";
    private const string NormalEmail = "user@ecommerce.com";

    private const string AdminPasswordHash =
        "AQAAAAIAAYagAAAAEDN7UivO/PI++s9NxqUvaP5jNJ3H+WT8kaOB8griTZuIse+pChKQ8BCcfhlFYw8zKg==";
    private const string NormalPasswordHash =
        "AQAAAAIAAYagAAAAEAZAVPnN2uKg5tqMiyDH3owGGoqnr4qDQR5gpFcS5H+xw5sQpyuYNhHrTZRzXzayzQ==";

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = AdminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "a1b2c3d4-0000-4000-8000-000000000001"
            },
            new IdentityRole
            {
                Id = NormalRoleId,
                Name = "Normal",
                NormalizedName = "NORMAL",
                ConcurrencyStamp = "a1b2c3d4-0000-4000-8000-000000000002"
            });

        builder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = AdminUserId,
                UserName = AdminEmail,
                NormalizedUserName = AdminEmail.ToUpperInvariant(),
                Email = AdminEmail,
                NormalizedEmail = AdminEmail.ToUpperInvariant(),
                EmailConfirmed = true,
                PasswordHash = AdminPasswordHash,
                SecurityStamp = "admin-security-stamp",
                ConcurrencyStamp = "b1b2c3d4-0000-4000-8000-000000000001",
                FirstName = "Admin",
                LastName = "Sistem",
                Address = "Ankara",
                Gender = Gender.Male,
                CreatedDate = SeedDate,
                UpdatedDate = null,
                IsDeleted = false
            },
            new AppUser
            {
                Id = NormalUserId,
                UserName = NormalEmail,
                NormalizedUserName = NormalEmail.ToUpperInvariant(),
                Email = NormalEmail,
                NormalizedEmail = NormalEmail.ToUpperInvariant(),
                EmailConfirmed = true,
                PasswordHash = NormalPasswordHash,
                SecurityStamp = "user-security-stamp",
                ConcurrencyStamp = "b1b2c3d4-0000-4000-8000-000000000002",
                FirstName = "Mehmet",
                LastName = "Yılmaz",
                Address = "İstanbul",
                Gender = Gender.Male,
                CreatedDate = SeedDate,
                UpdatedDate = null,
                IsDeleted = false
            });

        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string> { UserId = AdminUserId, RoleId = AdminRoleId },
            new IdentityUserRole<string> { UserId = NormalUserId, RoleId = NormalRoleId });

        builder.Entity<Cart>().HasData(
            new Cart { Id = 1, AppUserId = AdminUserId, CreatedDate = SeedDate, IsDeleted = false },
            new Cart { Id = 2, AppUserId = NormalUserId, CreatedDate = SeedDate, IsDeleted = false });

        builder.Entity<AppUser>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<Category>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<Product>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<ProductCategory>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<Cart>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<CartItem>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<Order>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
        builder.Entity<OrderItem>().HasQueryFilter("SoftDelete", e => !e.IsDeleted);
    }
}