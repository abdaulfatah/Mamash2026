namespace Mamash.Domain.Common;

public abstract class BaseEntity
{
    public int id { get; set; }
    public DateTime created_at { get; set; } = DateTime.UtcNow;
    public DateTime updated_at { get; set; } = DateTime.UtcNow;
}