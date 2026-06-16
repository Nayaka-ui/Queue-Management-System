using System;
using System.Collections.Generic;
using ATTSystems.QMS.Models;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppSetting> AppSettings { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<CounterUser> CounterUsers { get; set; }

    public virtual DbSet<DailyTokenSequence> DailyTokenSequences { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DisplayMessage> DisplayMessages { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<QueueCallHistory> QueueCallHistories { get; set; }

    public virtual DbSet<QueueStatus> QueueStatuses { get; set; }

    public virtual DbSet<QueueStatus1> QueueStatuses1 { get; set; }

    public virtual DbSet<QueueToken> QueueTokens { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Terminal> Terminals { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-KK5HGID\\ATTI;Initial Catalog=att-india-qms;Persist Security Info=True;User ID=sa;Password=P@55w0rd;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AppSetti__3214EC077CEC022C");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Companie__3214EC07B9F19459");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Counters__3214EC079639ACAF");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Counters).HasConstraintName("FK_Counters_Companies");

            entity.HasOne(d => d.Department).WithMany(p => p.Counters)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Counters_Departments");
        });

        modelBuilder.Entity<CounterUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CounterU__3214EC07CF78F341");

            entity.HasOne(d => d.Counter).WithMany(p => p.CounterUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CounterUsers_Counters");

            entity.HasOne(d => d.User).WithMany(p => p.CounterUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CounterUsers_Users");
        });

        modelBuilder.Entity<DailyTokenSequence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DailyTok__3214EC075F4996A1");

            entity.HasOne(d => d.Department).WithMany(p => p.DailyTokenSequences)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyTokenSequence_Departments");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07FE42F4E9");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<DisplayMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DisplayM__3214EC07A2AC4880");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Menus__3214EC078B2633AE");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patients__3214EC07720F86D8");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Prioriti__3214EC073113FA84");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<QueueCallHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueCal__3214EC0785BCF59B");

            entity.Property(e => e.CallTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CalledByUser).WithMany(p => p.QueueCallHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_Users");

            entity.HasOne(d => d.Counter).WithMany(p => p.QueueCallHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_Counters");

            entity.HasOne(d => d.QueueToken).WithMany(p => p.QueueCallHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_QueueTokens");
        });

        modelBuilder.Entity<QueueStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueSta__3214EC076E89FD70");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<QueueStatus1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueSta__3214EC07D5C821DB");
        });

        modelBuilder.Entity<QueueToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueTok__3214EC07EE3511D1");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IssuedTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.QueueDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.StatusId).HasDefaultValue(1);

            entity.HasOne(d => d.Counter).WithMany(p => p.QueueTokens).HasConstraintName("FK_QueueTokens_Counters");

            entity.HasOne(d => d.Department).WithMany(p => p.QueueTokens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueTokens_Departments");

            entity.HasOne(d => d.Patient).WithMany(p => p.QueueTokens).HasConstraintName("FK_QueueTokens_Patients");

            entity.HasOne(d => d.Service).WithMany(p => p.QueueTokens).HasConstraintName("FK_QueueTokens_Services");

            entity.HasOne(d => d.Status).WithMany(p => p.QueueTokens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueTokens_Status");

            entity.HasOne(d => d.UsedByNavigation).WithMany(p => p.QueueTokens).HasConstraintName("FK_QueueTokens_UsedBy");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC07B7E6C76C");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RolePerm__3214EC072C694F4E");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Services__3214EC077E8E45A4");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Department).WithMany(p => p.Services)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Services_Departments");
        });

        modelBuilder.Entity<Terminal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Terminal__3214EC0772E139C4");

            entity.HasOne(d => d.Counter).WithMany(p => p.Terminals).HasConstraintName("FK_Terminals_Counters");

            entity.HasOne(d => d.Department).WithMany(p => p.Terminals).HasConstraintName("FK_Terminals_Departments");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC078B032471");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Department).WithMany(p => p.Users).HasConstraintName("FK_Users_Departments");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
