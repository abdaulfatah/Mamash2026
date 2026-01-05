using Mamash.Domain.Common;
using Mamash.Modules.Identity.Entities;
using System.ComponentModel.DataAnnotations.Schema;

[Table("user_addresses")]
public class UserAddress : BaseEntity
{
    [Column("user_id")] public int 
    user_id { get; set; }
    [Column("full_name")] 
    public string full_name { get; set; }
    [Column("phone_number")] 
    public string phone_number { get; set; }
    [Column("address_name")] 
    public string address_name { get; set; }
    [Column("address_info")] 
    public string address_info { get; set; }
    [Column("geo_latitude")] 
    public decimal? geo_latitude { get; set; }
    [Column("geo_longtitude")] 
    public decimal? geo_longtitude { get; set; }

    [ForeignKey("user_id")]
    public virtual User user { get; set; }
}