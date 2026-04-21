using Microsoft.EntityFrameworkCore;
using RagApi.Models;
namespace RagApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Chunk> Chunks { get; set; }

}
