using Microsoft.EntityFrameworkCore;

namespace HelloWorldApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // ここにDbSetプロパティを追加していきます
    // 例: public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // ここにエンティティの設定を追加していきます
    }
}