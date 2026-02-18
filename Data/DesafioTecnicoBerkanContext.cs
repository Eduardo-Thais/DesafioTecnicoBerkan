using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DesafioTecnicoBerkan.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DesafioTecnicoBerkan.Data
{
    public class DesafioTecnicoBerkanContext : IdentityDbContext<Usuario>
    {
        public DesafioTecnicoBerkanContext (DbContextOptions<DesafioTecnicoBerkanContext> options)
            : base(options)
        {
        }

        public DbSet<DesafioTecnicoBerkan.Model.Products> Products { get; set; } = default!;
    }
}
