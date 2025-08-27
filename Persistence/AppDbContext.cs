using System;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class AppDbContext(DbContextOptions options): DbContext(options)
{
    //this is used to make table Activities using model parameter Activity
    public DbSet<Activity> Activities { get; set; }
}
