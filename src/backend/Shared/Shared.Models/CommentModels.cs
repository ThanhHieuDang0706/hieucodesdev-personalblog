using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Comments;

public class Comment
{
    public int Id { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public int BlogPostId { get; set; }
    
    public int AuthorId { get; set; }
    
    public int? ParentCommentId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsDeleted { get; set; } = false;
    
    public CommentStatus Status { get; set; } = CommentStatus.Approved;
    
    // Navigation properties
    public Comment? ParentComment { get; set; }
    public List<Comment> Replies { get; set; } = new();
}

public enum CommentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

// DTOs
public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int BlogPostId { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorEmail { get; set; } = string.Empty;
    public int? ParentCommentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public CommentStatus Status { get; set; }
    public List<CommentDto> Replies { get; set; } = new();
}

public class CreateCommentRequest
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    public int BlogPostId { get; set; }
    
    public int? ParentCommentId { get; set; }
}

public class UpdateCommentRequest
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
}
