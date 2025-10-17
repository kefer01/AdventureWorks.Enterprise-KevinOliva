using AdventureWorks.Enterprise.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// AdventureWorks Enterprise Database Context
    /// </summary>
    public class AdventureWorksDbContext : DbContext
    {
        public AdventureWorksDbContext(DbContextOptions<AdventureWorksDbContext> options)
            : base(options)
        {
        }

        #region Human Resources DbSets
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; }
        #endregion

        #region Sales DbSets
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesPerson> SalesPersons { get; set; }
        public DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; }
        public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }
        #endregion

        #region Production DbSets
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        #endregion

        #region Person DbSets
        public DbSet<Person> Persons { get; set; }
        public DbSet<BusinessEntity> BusinessEntities { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureHumanResourcesEntities(modelBuilder);
            ConfigureSalesEntities(modelBuilder);
            ConfigureProductionEntities(modelBuilder);
            ConfigurePersonEntities(modelBuilder);
        }

        #region Human Resources Configuration
        private static void ConfigureHumanResourcesEntities(ModelBuilder modelBuilder)
        {
            // Employee Configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.BusinessEntityId);
                entity.Property(p => p.VacationHours).HasColumnType("smallint");
                entity.Property(p => p.SickLeaveHours).HasColumnType("smallint");
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.HasIndex(e => e.LoginId).IsUnique();
                entity.HasIndex(e => e.NationalIdNumber).IsUnique();

                entity.ToTable(tb => tb.UseSqlOutputClause(false));
            });

            // Department Configuration
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.DepartmentId);
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // EmployeeDepartmentHistory Configuration
            modelBuilder.Entity<EmployeeDepartmentHistory>(entity =>
            {
                entity.HasKey(e => new { e.BusinessEntityId, e.StartDate, e.DepartmentId, e.ShiftId });
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Employee)
                    .WithMany(emp => emp.EmployeeDepartmentHistories)
                    .HasForeignKey(e => e.BusinessEntityId);

                entity.HasOne(e => e.Department)
                    .WithMany(dept => dept.EmployeeDepartmentHistories)
                    .HasForeignKey(e => e.DepartmentId);
            });
        }
        #endregion

        #region Sales Configuration
        private static void ConfigureSalesEntities(ModelBuilder modelBuilder)
        {
            // Customer Configuration
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(e => e.Person)
                    .WithMany(p => p.Customers)
                    .HasForeignKey(e => e.PersonId)
                    .HasPrincipalKey(p => p.BusinessEntityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // SalesPerson Configuration
            modelBuilder.Entity<SalesPerson>(entity =>
            {
                entity.HasKey(e => e.BusinessEntityId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Bonus).HasDefaultValue(0.00m);
                entity.Property(e => e.CommissionPct).HasDefaultValue(0.00m);
                entity.Property(e => e.SalesYtd).HasDefaultValue(0.00m);
                entity.Property(e => e.SalesLastYear).HasDefaultValue(0.00m);
            });

            // SalesOrderHeader Configuration
            modelBuilder.Entity<SalesOrderHeader>(entity =>
            {
                entity.HasKey(e => e.SalesOrderId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.RevisionNumber).HasDefaultValue((byte)0);

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.SalesOrderHeaders)
                    .HasForeignKey(e => e.CustomerId);

                entity.HasOne(e => e.SalesPerson)
                    .WithMany(sp => sp.SalesOrderHeaders)
                    .HasForeignKey(e => e.SalesPersonId);

                entity.ToTable(tb => tb.UseSqlOutputClause(false));
            });

            // SalesOrderDetail Configuration
            modelBuilder.Entity<SalesOrderDetail>(entity =>
            {
                entity.HasKey(e => e.SalesOrderDetailId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.SalesOrderHeader)
                    .WithMany(soh => soh.SalesOrderDetails)
                    .HasForeignKey(e => e.SalesOrderId);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.SalesOrderDetails)
                    .HasForeignKey(e => e.ProductId);
                entity.ToTable(tb => tb.UseSqlOutputClause(false));
            });
        }
        #endregion

        #region Production Configuration
        private static void ConfigureProductionEntities(ModelBuilder modelBuilder)
        {
            // Product Configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.HasIndex(e => e.ProductNumber).IsUnique();

                entity.HasOne(e => e.ProductSubcategory)
                    .WithMany(ps => ps.Products)
                    .HasForeignKey(e => e.ProductSubcategoryId);
            });

            // ProductSubcategory Configuration
            modelBuilder.Entity<ProductSubcategory>(entity =>
            {
                entity.HasKey(e => e.ProductSubcategoryId);
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // ProductInventory Configuration
            modelBuilder.Entity<ProductInventory>(entity =>
            {
                entity.HasKey(e => new { e.ProductId, e.LocationId });
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.ProductInventories)
                    .HasForeignKey(e => e.ProductId);
            });

            // WorkOrder Configuration
            modelBuilder.Entity<WorkOrder>(entity =>
            {
                entity.HasKey(e => e.WorkOrderId);
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.WorkOrders)
                    .HasForeignKey(e => e.ProductId);
            });
        }
        #endregion

        #region Person Configuration
        private static void ConfigurePersonEntities(ModelBuilder modelBuilder)
        {
            // BusinessEntity Configuration
            modelBuilder.Entity<BusinessEntity>(entity =>
            {
                entity.HasKey(e => e.BusinessEntityId);
                
                // Configurar BusinessEntityId como auto-incremento (IDENTITY)
                entity.Property(e => e.BusinessEntityId)
                    .ValueGeneratedOnAdd()
                    .UseIdentityColumn();
                
                // Configurar valores por defecto generados por la base de datos
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                
                // Deshabilitar OUTPUT clause para evitar problemas con triggers
                entity.ToTable(tb => tb.UseSqlOutputClause(false));
            });

            // Person Configuration
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.BusinessEntityId);
                
                // BusinessEntityId NO se auto-genera aquí, se asigna desde BusinessEntity
                entity.Property(e => e.BusinessEntityId)
                    .ValueGeneratedNever(); // No auto-generar, será asignado manualmente
                
                // Configurar valores por defecto generados por la base de datos
                entity.Property(e => e.RowGuid).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("GETDATE()");
                
                // Configurar restricciones y validaciones de las propiedades
                entity.Property(e => e.PersonType).HasMaxLength(2).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.MiddleName).HasMaxLength(50);
                entity.Property(e => e.Title).HasMaxLength(8);
                entity.Property(e => e.Suffix).HasMaxLength(10);
                
                // Deshabilitar OUTPUT clause para evitar problemas con triggers
                entity.ToTable(tb => tb.UseSqlOutputClause(false));
                
                // Configurar relación con Customer
                entity.HasMany(e => e.Customers)
                    .WithOne(c => c.Person)
                    .HasForeignKey(c => c.PersonId)
                    .HasPrincipalKey(p => p.BusinessEntityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
        #endregion
    }
}