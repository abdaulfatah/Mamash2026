using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

[Table("admins")]
public class Admin : IdentityUser<int>
{
    [Column("username")] 
    public override string UserName { get; set; }
    [Column("is_enabled")] 
    public bool is_enabled { get; set; } = true;
    [Column("is_mfa_active")] 
    public bool is_mfa_active { get; set; } = false;
    [Column("is_active")] 
    public bool is_active { get; set; } = true;

    [Column("created_at")] public DateTime created_at { get; set; } = DateTime.UtcNow;
    [Column("updated_at")] public DateTime updated_at { get; set; } = DateTime.UtcNow;
}