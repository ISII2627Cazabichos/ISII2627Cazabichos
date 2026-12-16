
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.Web.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // La tabla AspNetUsers es compartida con la API.
        // La API utiliza el discriminador "Cliente" para sus clientes.
        // La Web utiliza "ApplicationUser" para sus usuarios de Identity.
        builder.Entity<ApplicationUser>()
            .HasDiscriminator<string>("Discriminator")
            .IsComplete(false)
            .HasValue<ApplicationUser>("ApplicationUser")
            .HasValue<Cliente>("Cliente");
    }
}

