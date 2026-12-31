using TBP.Domain.Entities;

namespace TBP.Domain.Common;

public class AuditableEntity : Entity
{
	public AuditableEntity()
	{

	}
	public AuditableEntity(Guid id) : base(id)
	{

	}
	public DateTimeOffset CreatedAtUtc { get; set; }
	public string? CreatedBy { get; set; }
	public DateTimeOffset LastModifiedAtUtc { get; set; }
	public string? LastModifiedBy { get; set; }
}
