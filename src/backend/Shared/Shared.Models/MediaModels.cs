using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Media;

public class MediaFile
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string FileUrl { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string ContentType { get; set; } = string.Empty;
    
    public long FileSize { get; set; }
    
    public int? Width { get; set; }
    
    public int? Height { get; set; }
    
    public int UploadedByUserId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public MediaFileType FileType { get; set; }
    
    [MaxLength(500)]
    public string Alt { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
}

public enum MediaFileType
{
    Image = 0,
    Document = 1,
    Video = 2,
    Audio = 3,
    Other = 4
}

// DTOs
public class MediaFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public MediaFileType FileType { get; set; }
    public string Alt { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UploadFileRequest
{
    public IFormFile File { get; set; } = null!;
    
    [MaxLength(500)]
    public string Alt { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
}

// Interface to work around IFormFile in shared models
public interface IFormFile
{
    string ContentType { get; }
    string FileName { get; }
    long Length { get; }
    Stream OpenReadStream();
}
