using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Blog;

public class BlogPost
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(250)]
    public string Slug { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Summary { get; set; } = string.Empty;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string FeaturedImageUrl { get; set; } = string.Empty;
    
    public int AuthorId { get; set; }
    
    public BlogPostStatus Status { get; set; } = BlogPostStatus.Draft;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? PublishedAt { get; set; }
    
    public int ViewCount { get; set; } = 0;
    
    // Navigation properties
    public List<BlogPostTag> Tags { get; set; } = new();
    public List<BlogPostCategory> Categories { get; set; } = new();
    
    // SEO fields
    [MaxLength(160)]
    public string MetaDescription { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string MetaKeywords { get; set; } = string.Empty;
}

public enum BlogPostStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public class Category
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(150)]
    public string Slug { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    
    [MaxLength(7)]
    public string Color { get; set; } = "#000000";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public List<BlogPostCategory> BlogPosts { get; set; } = new();
}

public class Tag
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(70)]
    public string Slug { get; set; } = string.Empty;
    
    [MaxLength(7)]
    public string Color { get; set; } = "#000000";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public List<BlogPostTag> BlogPosts { get; set; } = new();
}

// Junction tables
public class BlogPostCategory
{
    public int BlogPostId { get; set; }
    public int CategoryId { get; set; }
    
    public BlogPost BlogPost { get; set; } = null!;
    public Category Category { get; set; } = null!;
}

public class BlogPostTag
{
    public int BlogPostId { get; set; }
    public int TagId { get; set; }
    
    public BlogPost BlogPost { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}

// DTOs
public class BlogPostDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string FeaturedImageUrl { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public BlogPostStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public List<CategoryDto> Categories { get; set; } = new();
    public List<TagDto> Tags { get; set; } = new();
    public string MetaDescription { get; set; } = string.Empty;
    public string MetaKeywords { get; set; } = string.Empty;
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

public class TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

public class CreateBlogPostRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Summary { get; set; } = string.Empty;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string FeaturedImageUrl { get; set; } = string.Empty;
    
    public BlogPostStatus Status { get; set; } = BlogPostStatus.Draft;
    
    public List<int> CategoryIds { get; set; } = new();
    public List<int> TagIds { get; set; } = new();
    
    [MaxLength(160)]
    public string MetaDescription { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string MetaKeywords { get; set; } = string.Empty;
}
