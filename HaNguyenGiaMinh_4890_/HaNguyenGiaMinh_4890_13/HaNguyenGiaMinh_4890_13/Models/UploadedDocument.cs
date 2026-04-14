using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class UploadedDocument
{
    public int Id { get; set; }

    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Extension { get; set; } = string.Empty;

    [MaxLength(150)]
    public string ContentType { get; set; } = "application/octet-stream";

    public long FileSize { get; set; }

    public byte[] Content { get; set; } = Array.Empty<byte>();

    public DateTime UploadedAt { get; set; } = DateTime.Now;

    [MaxLength(450)]
    public string? UploadedByUserId { get; set; }

    [MaxLength(256)]
    public string? UploadedByUserName { get; set; }
}
