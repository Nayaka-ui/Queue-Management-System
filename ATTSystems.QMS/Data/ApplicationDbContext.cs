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

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
    {
    }

    public virtual DbSet<AppSetting> AppSettings { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<CounterUser> CounterUsers { get; set; }

    public virtual DbSet<DailyTokenSequence> DailyTokenSequences { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DisplayMessage> DisplayMessages { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Modality> Modalities { get; set; }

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
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-IQ2SR2V;Initial Catalog=QMS;Persist Security Info=True;User ID=sa;Password=P@55w0rd;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AppSetti__3214EC077CEC022C");

            entity.HasIndex(e => e.SettingKey, "UQ__AppSetti__01E719ADEE097542").IsUnique();

            entity.Property(e => e.SettingKey).HasMaxLength(100);
            entity.Property(e => e.SettingValue).HasMaxLength(500);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Companie__3214EC07B9F19459");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Logo).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Counters__3214EC079639ACAF");

            entity.Property(e => e.CounterCode).HasMaxLength(20);
            entity.Property(e => e.CounterName).HasMaxLength(50);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Counters)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Counters_Companies");

            entity.HasOne(d => d.Department).WithMany(p => p.Counters)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Counters_Departments");
        });

        modelBuilder.Entity<CounterUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CounterU__3214EC07CF78F341");

            entity.HasOne(d => d.Counter).WithMany(p => p.CounterUsers)
                .HasForeignKey(d => d.CounterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CounterUsers_Counters");

            entity.HasOne(d => d.User).WithMany(p => p.CounterUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CounterUsers_Users");
        });

        modelBuilder.Entity<DailyTokenSequence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DailyTok__3214EC075F4996A1");

            entity.ToTable("DailyTokenSequence");

            entity.HasOne(d => d.Department).WithMany(p => p.DailyTokenSequences)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyTokenSequence_Departments");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07FE42F4E9");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DepartmentName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Prefix).HasMaxLength(10);
        });

        modelBuilder.Entity<DisplayMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DisplayM__3214EC07A2AC4880");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MessageText).HasMaxLength(500);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Doctors__3214EC077EEAF51A");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmailAddress).HasMaxLength(200);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.Qualification).HasMaxLength(200);
            entity.Property(e => e.RegistrationNumber).HasMaxLength(100);
            entity.Property(e => e.Specialization).HasMaxLength(200);

            entity.HasOne(d => d.Department).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctors_Departments");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Menus__3214EC078B2633AE");

            entity.Property(e => e.ActionName).HasMaxLength(100);
            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuName).HasMaxLength(100);
        });

        modelBuilder.Entity<Modality>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Modaliti__3214EC077CC2E9A2");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModalityCode).HasMaxLength(20);
            entity.Property(e => e.ModalityName).HasMaxLength(100);
            entity.Property(e => e.Prefix).HasMaxLength(20);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patients__3214EC07720F86D8");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.PatientCode).HasMaxLength(50);
            entity.Property(e => e.PatientName).HasMaxLength(200);
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Prioriti__3214EC073113FA84");

            entity.Property(e => e.ColorCode).HasMaxLength(20);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PriorityName).HasMaxLength(100);
        });

        modelBuilder.Entity<QueueCallHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueCal__3214EC0785BCF59B");

            entity.ToTable("QueueCallHistory");

            entity.Property(e => e.CallTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.CalledByUser).WithMany(p => p.QueueCallHistories)
                .HasForeignKey(d => d.CalledByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_Users");

            entity.HasOne(d => d.Counter).WithMany(p => p.QueueCallHistories)
                .HasForeignKey(d => d.CounterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_Counters");

            entity.HasOne(d => d.QueueToken).WithMany(p => p.QueueCallHistories)
                .HasForeignKey(d => d.QueueTokenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueCallHistory_QueueTokens");
        });

        modelBuilder.Entity<QueueStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueSta__3214EC076E89FD70");

            entity.ToTable("QueueStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.StatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<QueueStatus1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueSta__3214EC07D5C821DB");

            entity.ToTable("QueueStatuses");

            entity.Property(e => e.StatusName).HasMaxLength(100);
        });

        modelBuilder.Entity<QueueToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QueueTok__3214EC07EE3511D1");

            entity.HasIndex(e => e.DepartmentId, "IX_QueueTokens_DepartmentId");

            entity.HasIndex(e => e.QueueDate, "IX_QueueTokens_QueueDate");

            entity.HasIndex(e => e.StatusId, "IX_QueueTokens_StatusId");

            entity.HasIndex(e => e.TokenNumber, "IX_QueueTokens_TokenNumber");

            entity.Property(e => e.CalledTime).HasColumnType("datetime");
            entity.Property(e => e.CompletedTime).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CriticalMarkedTime).HasColumnType("datetime");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.IssuedTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MissedDateTime).HasColumnType("datetime");
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.PriorityType).HasMaxLength(50);
            entity.Property(e => e.QueueDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.QueueType).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.ReportCompletedTime).HasColumnType("datetime");
            entity.Property(e => e.ReportingStartTime).HasColumnType("datetime");
            entity.Property(e => e.ScanStartTime).HasColumnType("datetime");
            entity.Property(e => e.ServiceStartTime).HasColumnType("datetime");
            entity.Property(e => e.StatusId).HasDefaultValue(1);
            entity.Property(e => e.TokenNumber).HasMaxLength(20);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Counter).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.CounterId)
                .HasConstraintName("FK_QueueTokens_Counters");

            entity.HasOne(d => d.Department).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueTokens_Departments");

            entity.HasOne(d => d.Doctor).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_QueueTokens_Doctors");

            entity.HasOne(d => d.Modality).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.ModalityId)
                .HasConstraintName("FK_QueueTokens_Modalities");

            entity.HasOne(d => d.Patient).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.PatientId)
                .HasConstraintName("FK_QueueTokens_Patients");

            entity.HasOne(d => d.Service).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK_QueueTokens_Services");

            entity.HasOne(d => d.Status).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QueueTokens_Status");

            entity.HasOne(d => d.UsedByNavigation).WithMany(p => p.QueueTokens)
                .HasForeignKey(d => d.UsedBy)
                .HasConstraintName("FK_QueueTokens_UsedBy");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC07B7E6C76C");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RolePerm__3214EC072C694F4E");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Services__3214EC077E8E45A4");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ServiceCode).HasMaxLength(20);
            entity.Property(e => e.ServiceName).HasMaxLength(100);

            entity.HasOne(d => d.Department).WithMany(p => p.Services)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Services_Departments");
        });

        modelBuilder.Entity<Terminal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Terminal__3214EC0772E139C4");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeviceType).HasMaxLength(50);
            entity.Property(e => e.IpAddress).HasMaxLength(100);
            entity.Property(e => e.LastOnline).HasColumnType("datetime");
            entity.Property(e => e.MacAddress).HasMaxLength(100);
            entity.Property(e => e.TerminalName).HasMaxLength(100);

            entity.HasOne(d => d.Counter).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.CounterId)
                .HasConstraintName("FK_Terminals_Counters");

            entity.HasOne(d => d.Department).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Terminals_Departments");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC078B032471");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E480283859").IsUnique();

            entity.Property(e => e.CounterNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Department).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Users_Departments");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
