using Domain.Entities;
using Infraestructure.Seeds;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure
{
    public class ApplicationDBContext: DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Subject> Subject { get; set; }
        public DbSet<SubjectInscription> SubjectInscription { get; set; }
        public DbSet<LogActions> LogActions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Relationship configuration
            modelBuilder.Entity<User>()
                .HasOne(l => l.Role)
                .WithMany(u => u.Users)
                .HasForeignKey(l => l.RoleId)
                .IsRequired(false);

            modelBuilder.Entity<Subject>()
                .HasOne(l => l.Teacher)
                .WithMany(u => u.Subjects)
                .HasForeignKey(l => l.UserId)
                .IsRequired(false);

            modelBuilder.Entity<SubjectInscription>()
                .HasOne(l => l.Student)
                .WithMany(u => u.SubjectsInscriptions)
                .HasForeignKey(l => l.UserId)
                .IsRequired();

            modelBuilder.Entity<SubjectInscription>()
                .HasOne(l => l.Subject)
                .WithMany(u => u.SubjectsInscriptions)
                .HasForeignKey(l => l.SubjectId)
                .IsRequired();
            #endregion

            #region Seeds Data
            modelBuilder.Entity<Role>().HasData(SeedsRoles.Roles);

            modelBuilder.Entity<User>().HasData(SeedsUsers.Users);

            modelBuilder.Entity<Subject>().HasData(SeedsSubjects.Subjects);
            #endregion
        }
    }
}
