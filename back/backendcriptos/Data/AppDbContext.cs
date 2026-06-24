using backendcriptos.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace backendcriptos.Data
{
    
        public class AppDBContext : DbContext
        {
            protected override void OnConfiguring(DbContextOptionsBuilder options)
            {
                options.UseSqlServer("Server=DESKTOP-MA09TKJ\\SQLEXPRESS;Database=Proyecto_final_prog3;Trusted_Connection=True;TrustServerCertificate=True;");
            }

            public DbSet<transacciones> Transacciones { get; set; }
        }
    }

