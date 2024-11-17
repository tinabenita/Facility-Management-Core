using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FEM.Core.FacilityManagement.Infrastructure.Data
{
    internal class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {


        }

        public DbSet<Facility> Facilities { get; set; }

    }
}
