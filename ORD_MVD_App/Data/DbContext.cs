using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVD_ORD.Models;

namespace MVD_ORD.Data
{
    public class MvdOrdContext : DbContext
    {
        public DbSet<Case> Cases { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Figure> Figures { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EmployeeCaseAssignment> EmployeeCaseAssignments { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<ActionLog> ActionLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=MIARIK\\SQLEXPRESS;Database=MVD_ORD;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
