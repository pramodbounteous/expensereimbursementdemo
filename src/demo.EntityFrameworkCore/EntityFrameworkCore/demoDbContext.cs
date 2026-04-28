using Abp.Zero.EntityFrameworkCore;
using demo.Authorization.Roles;
using demo.Authorization.Users;
using demo.Expenses;
using demo.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace demo.EntityFrameworkCore;

public class demoDbContext : AbpZeroDbContext<Tenant, Role, User, demoDbContext>
{
    /* Define a DbSet for each entity of the application */
    public DbSet<Expense> Expenses { get; set; }

    public demoDbContext(DbContextOptions<demoDbContext> options)
        : base(options)
    {

    }
}
