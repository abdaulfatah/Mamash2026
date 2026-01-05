using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mamash.Modules.Identity.Entities;

[Table("users")]
public class User : IdentityUser<int>
{
    [Column("username")] 
    public override string UserName { get; set; }
    [Column("phone_number")] 
    public override string PhoneNumber { get; set; }
    [Column("gender")] 
    public string gender { get; set; } // أو char حسب التوثيق
    [Column("dob")] 
    public DateTime? dob { get; set; }
    [Column("is_verified")] 
    public bool is_verified { get; set; } = false;
    [Column("is_enabled")] 
    public bool is_enabled { get; set; } = true;
    [Column("is_mfa_active")] 
    public bool is_mfa_active { get; set; } = false;
    [Column("is_active")] 
    public bool is_active { get; set; } = true;
    [Column("country_id")] 
    public int? country_id { get; set; }
    [Column("calling_code_type_id")] 
    public int? calling_code_type_id { get; set; }
    [Column("registration_type_id")] 
    public int? registration_type_id { get; set; }

    [Column("created_at")] public DateTime created_at { get; set; } = DateTime.UtcNow;
    [Column("updated_at")] public DateTime updated_at { get; set; } = DateTime.UtcNow;

    public virtual ICollection<UserAddress> addresses { get; set; }
}