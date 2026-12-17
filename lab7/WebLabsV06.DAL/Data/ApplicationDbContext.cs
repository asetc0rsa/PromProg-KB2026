using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.DAL.Data;

/// <summary>
/// Контекст базы данных Identity. Находится в отдельной библиотеке классов,
/// как того требует задание №4.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}
