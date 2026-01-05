using Mamash.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

[Table("permissions")]
public class Permission : BaseEntity
{
    [Column("permission_group_id")] 
    public int permission_group_id { get; set; }
    [Column("name")] 
    public string name { get; set; }
    [Column("action")] 
    public string action { get; set; }
    [Column("is_active")] 
    public bool is_active { get; set; } = true;

    [ForeignKey("permission_group_id")]
    public virtual PermissionGroup group { get; set; }
}