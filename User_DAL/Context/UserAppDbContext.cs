using Microsoft.EntityFrameworkCore;
using UserApp_Domain.Entities.Concretes;

namespace User_DAL.Context;

public class UserAppDbContext:DbContext
{

    public UserAppDbContext(DbContextOptions<UserAppDbContext> options) : base(options)
    {

    }
    public DbSet<User> Users { get; set; }
}
