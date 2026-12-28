using API_de_biblioteca_pessoal.Models;
using Microsoft.EntityFrameworkCore;

namespace API_de_biblioteca_pessoal.Context;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Book>? Book { get; set; }
    public DbSet<Genre>? Genre { get; set; }
}
