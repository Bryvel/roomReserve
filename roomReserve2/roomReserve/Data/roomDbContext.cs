namespace roomReserve.Data;
using Microsoft.EntityFrameworkCore;
using roomReserve.Models;

public class roomDbContext(DbContextOptions<roomDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Reservation> Reservarvations { get; set; }



}
