using Microsoft.EntityFrameworkCore;
using Orbit.API.Models;

namespace Orbit.API.Data;

public class OrbitDbContext : DbContext
{
    public OrbitDbContext(DbContextOptions<OrbitDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
}