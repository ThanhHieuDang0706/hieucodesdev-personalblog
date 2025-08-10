using Microsoft.EntityFrameworkCore;
using Shared.Models.Comments;

namespace CommentService.Data;

public class CommentDbContext : DbContext
{
    public CommentDbContext(DbContextOptions<CommentDbContext> options) : base(options) { }

    public DbSet<Comment> Comments => Set<Comment>();
}
