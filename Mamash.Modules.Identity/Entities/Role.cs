using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

[Table("roles")]
public class Role : IdentityRole<int>
{
    [Column("is_master")] public bool is_master { get; set; } = false;
    [Column("is_active")] public bool is_active { get; set; } = true;

    [Column("created_at")] public DateTime created_at { get; set; } = DateTime.UtcNow;
    [Column("updated_at")] public DateTime updated_at { get; set; } = DateTime.UtcNow;

    public virtual ICollection<RolePermission> role_permissions { get; set; }
}