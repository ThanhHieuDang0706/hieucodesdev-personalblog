using Microsoft.EntityFrameworkCore;
using Shared.Models.Blog;

namespace BlogService.Data;

public class BlogDbContext : DbContext
{
    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }

    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<BlogPostCategory> BlogPostCategories => Set<BlogPostCategory>();
    public DbSet<BlogPostTag> BlogPostTags => Set<BlogPostTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlogPostCategory>()
            .HasKey(x => new { x.BlogPostId, x.CategoryId });
        modelBuilder.Entity<BlogPostTag>()
            .HasKey(x => new { x.BlogPostId, x.TagId });
    }
}
