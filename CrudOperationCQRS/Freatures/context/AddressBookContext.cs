using CoreApplication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.context
{
    public class AddressBookContext:IdentityDbContext<ApplicationUser>
    {
        public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public virtual DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Jobs> Jobs { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<AddressBookEntry> AddressBookEntries { get; set; }
        public AddressBookContext():base()
        {
            
        }
        public AddressBookContext(DbContextOptions<AddressBookContext> options):base(options) 
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
 

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Jobs>()
    .HasOne(j => j.Department)
    .WithMany(d => d.Jobs)
    .HasForeignKey(j => j.DepartmentId)
    .OnDelete(DeleteBehavior.NoAction); // أو Restrict

            modelBuilder.Entity<AddressBookEntry>()
    .HasOne(e => e.Job)
    .WithMany(j => j.AddressBookEntries)
    .HasForeignKey(e => e.JobId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AddressBookEntry>()
                .HasOne(e => e.Department)
                .WithMany(d => d.AddressBookEntries)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);


        }
    }
}
