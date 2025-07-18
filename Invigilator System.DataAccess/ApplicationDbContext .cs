using Invigilator_System.Domain.Model;
using Invigilator_System.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;
// Make sure Availability is here

namespace Invigilator_System.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public IEnumerable<object> Allocation;

        public DbSet<User> Users { get; set; }
        //public DbSet<CreateInvigilatorViewModel> CreateInvigilatorViewModel { get; set; }
        //public DbSet<AdminInvigilatorCardViewModel> AdminInvigilatorCardViewModel { get; set; }
        //public DbSet<LoginViewModel> LoginViewModel { get; set; }
        public DbSet<Invigilator> Invigilators { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Allocation> Allocations { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Invigilator
            //modelBuilder.Entity<Invigilator>(entity =>
            //{
            //    entity.HasKey(i => i.Id);
            //    entity.Property(i => i.FullName).IsRequired().HasMaxLength(100);
            //    entity.Property(i => i.Email).HasMaxLength(100);
            //    entity.Property(i => i.Phone).HasMaxLength(15);
            //    entity.HasMany(i => i.Availabilities)
            //          .WithOne(a => a.Invigilator)
            //          .HasForeignKey(a => a.InvigilatorId)
            //          .OnDelete(DeleteBehavior.Cascade);
            //});

            modelBuilder.Entity<Invigilator>(entity =>
            {
                entity.HasMany(i => i.Availabilities)
                      .WithOne(a => a.Invigilator)
                      .HasForeignKey(a => a.InvigilatorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            // Availability
            //modelBuilder.Entity<Availability>(entity =>
            //{
            //    entity.HasKey(a => a.Id);
            //    entity.Property(a => a.AvailableDate)
            //          .IsRequired();
            //});

            modelBuilder.Entity<Availability>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Day).IsRequired(); // If DayOfWeek
                entity.Property(a => a.SubmittedDate).IsRequired();
                entity.Property(a => a.Status).IsRequired();
            });


            // Venue
            modelBuilder.Entity<Venue>( entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.BlockName).IsRequired().HasMaxLength(50);
                entity.Property(v => v.HallNumber).IsRequired().HasMaxLength(10);
                entity.Property(v => v.Capacity)
                  .HasDefaultValueSql("30");

                entity.Property(v => v.IsActive)
                      .HasDefaultValueSql("1");

            });

            // Allocation
            modelBuilder.Entity<Allocation>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Date).IsRequired();

                entity.HasOne(a => a.Invigilator)
                      .WithMany()
                      .HasForeignKey(a => a.InvigilatorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Venue)
                      .WithMany()
                      .HasForeignKey(a => a.VenueId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(a => a.Status).IsRequired();
            });

        }
    }
}
