using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Mamash.Modules.Identity.Entities;

namespace Mamash.Modules.Identity.Data;

public class IdentityDbContext : IdentityDbContext<User, Role, int>
{
    // هذا الـ Constructor ضروري جداً لنجاح الـ Migration
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    // الـ DbSets حسب التوثيق
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<PermissionGroup> PermissionGroups { get; set; }
    public DbSet<UserAddress> UserAddresses { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // ... (إعدادات العلاقات التي كتبناها سابقاً)
    }
}