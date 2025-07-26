using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data.Abstractions.Entities;
using Project.Data.Entity;

namespace Project.Data.Data
{
    public sealed class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, int,
       IdentityUserClaim<int>, IdentityUserRole<int>, IdentityUserLogin<int>,
       IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentStatus> DocumentStatuses { get; set; }
        public DbSet<FileUpload> FileUploads { get; set; }
        public DbSet<TrackingBook> TrackingBooks { get; set; }
        public DbSet<TrackingBookCategory> TrackingBookCategories { get; set; }
        public DbSet<Administrator> Administrators { get; set; }
        public DbSet<Follower> Followers { get; set; }
        public DbSet<ReferenceTemplate> ReferenceTemplates { get; set; }
        public DbSet<ComponentReferenceTemplate> ComponentReferenceTemplates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Ignore<IdentityUserRole<int>>();

            ApplySoftDeleteQueryFilters(modelBuilder);

            SeedData.SeedAllData(modelBuilder);
        }

        private void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
        {
            // Apply soft delete filter to all entities that implement ISoftDelete
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var property = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                    var filter = Expression.Lambda(Expression.Not(property), parameter);
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
                }
            }
        }
    }
}
