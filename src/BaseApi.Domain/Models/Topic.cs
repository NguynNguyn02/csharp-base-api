using BaseApi.Core.Domain;

namespace BaseApi.Domain.Models;

/// <summary>
/// Entity mẫu (ví dụ một danh mục / chủ đề).
/// Copy cấu trúc này khi thêm entity mới (luôn kế thừa AuditableEntity).
/// </summary>
public class Topic : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
}
