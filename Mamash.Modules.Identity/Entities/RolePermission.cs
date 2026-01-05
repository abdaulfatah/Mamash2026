using System.ComponentModel.DataAnnotations.Schema;

[Table("relation_role_permission")]
public class RolePermission
{
    [Column("role_id")] public int role_id { get; set; }
    [Column("permission_id")] public int permission_id { get; set; }

    public virtual Role role { get; set; }
    public virtual Permission permission { get; set; }
}