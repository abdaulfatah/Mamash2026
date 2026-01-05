using Mamash.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

[Table("permission_groups")]
public class PermissionGroup : BaseEntity
{
    [Column("name")] 
    public string name { get; set; }
    [Column("is_active")] 
    public bool is_active { get; set; } = true;
    public virtual ICollection<Permission> permissions { get; set; }
}