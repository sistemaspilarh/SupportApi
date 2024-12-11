using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SupportApi.Models;

public partial class SupportPilarhContext : DbContext
{
    public SupportPilarhContext()
    {
    }

    public SupportPilarhContext(DbContextOptions<SupportPilarhContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CategoryRoleAccess> CategoryRoleAccesses { get; set; }

    public virtual DbSet<Function> Functions { get; set; }

    public virtual DbSet<FunctionCategory> FunctionCategories { get; set; }

    public virtual DbSet<PriorityLevel> PriorityLevels { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SecureOtp> SecureOtps { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketAssigment> TicketAssigments { get; set; }

    public virtual DbSet<TicketAttachment> TicketAttachments { get; set; }

    public virtual DbSet<TicketAttachmentHistory> TicketAttachmentHistories { get; set; }

    public virtual DbSet<TicketStatusHistory> TicketStatusHistories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDevice> UserDevices { get; set; }

    public virtual DbSet<UserFunction> UserFunctions { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.1.231; Database=SupportPilarh; User=sa; Password=Pilarh-01; Trust Server Certificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("branches", "support");

            entity.HasIndex(e => e.Acronyms, "Index_branches_1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Acronyms)
                .HasMaxLength(10)
                .HasColumnName("acronyms");
            entity.Property(e => e.BranchName)
                .HasMaxLength(120)
                .HasColumnName("branchName");
            entity.Property(e => e.ContactCellPhone)
                .HasMaxLength(20)
                .HasColumnName("contactCellPhone");
            entity.Property(e => e.ContactName)
                .HasMaxLength(120)
                .HasColumnName("contactName");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(20)
                .HasColumnName("contactPhone");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser).HasColumnName("createdUser");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser).HasColumnName("updatedUser");

            entity.HasOne(d => d.CreatedUserNavigation).WithMany(p => p.BranchCreatedUserNavigations)
                .HasForeignKey(d => d.CreatedUser)
                .HasConstraintName("FK_branches_users_created");

            entity.HasOne(d => d.UpdatedUserNavigation).WithMany(p => p.BranchUpdatedUserNavigations)
                .HasForeignKey(d => d.UpdatedUser)
                .HasConstraintName("FK_branches_users_updated");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(220)
                .HasColumnName("categoryName");
            entity.Property(e => e.Coments)
                .HasMaxLength(220)
                .HasColumnName("coments");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.IsDelegate).HasColumnName("isDelegate");
            entity.Property(e => e.ParentId).HasColumnName("parentId");
            entity.Property(e => e.PriorityId).HasColumnName("priorityId");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser)
                .HasMaxLength(120)
                .HasColumnName("updatedUser");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_categories_categories");

            entity.HasOne(d => d.Priority).WithMany(p => p.Categories)
                .HasForeignKey(d => d.PriorityId)
                .HasConstraintName("FK_categories_priorityLevel");
        });

        modelBuilder.Entity<CategoryRoleAccess>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_support.categoryRoleAccess");

            entity.ToTable("categoryRoleAccess", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("categoryId");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.SubCategoryId).HasColumnName("subCategoryId");

            entity.HasOne(d => d.Category).WithMany(p => p.CategoryRoleAccessCategories)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_support.categoryRoleAccess_categories");

            entity.HasOne(d => d.Role).WithMany(p => p.CategoryRoleAccesses)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_support.categoryRoleAccess_roles");

            entity.HasOne(d => d.SubCategory).WithMany(p => p.CategoryRoleAccessSubCategories)
                .HasForeignKey(d => d.SubCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_support.categoryRoleAccess_subCategories");
        });

        modelBuilder.Entity<Function>(entity =>
        {
            entity.ToTable("functions", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coments)
                .HasMaxLength(300)
                .HasColumnName("coments");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.FunctionName)
                .HasMaxLength(120)
                .HasColumnName("functionName");
            entity.Property(e => e.ParentId).HasColumnName("parentId");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser)
                .HasMaxLength(120)
                .HasColumnName("updatedUser");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_functions_functions");
        });

        modelBuilder.Entity<FunctionCategory>(entity =>
        {
            entity.ToTable("functionCategories", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("categoryID");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.FunctionId).HasColumnName("functionID");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser)
                .HasMaxLength(120)
                .HasColumnName("updatedUser");

            entity.HasOne(d => d.Category).WithMany(p => p.FunctionCategories)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_functionCategories_categories");

            entity.HasOne(d => d.Function).WithMany(p => p.FunctionCategories)
                .HasForeignKey(d => d.FunctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_functionCategories_functions");
        });

        modelBuilder.Entity<PriorityLevel>(entity =>
        {
            entity.ToTable("priorityLevel", "support", tb => tb.HasComment("priority level for categories"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.PriorityName)
                .HasMaxLength(150)
                .HasColumnName("priorityName");
            entity.Property(e => e.State).HasColumnName("state");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RolName)
                .HasMaxLength(120)
                .HasColumnName("rolName");
            entity.Property(e => e.State).HasColumnName("state");
        });

        modelBuilder.Entity<SecureOtp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_verifyPhone");

            entity.ToTable("secureOTP", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(500)
                .HasColumnName("code");
            entity.Property(e => e.DueDate)
                .HasColumnType("datetime")
                .HasColumnName("dueDate");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.ToTable("settings", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(150)
                .HasColumnName("companyName");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UrlLink)
                .HasMaxLength(150)
                .HasColumnName("urlLink");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("status", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coments)
                .HasMaxLength(300)
                .HasColumnName("coments");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.StatusName)
                .HasMaxLength(120)
                .HasColumnName("statusName");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("categoryID");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser).HasColumnName("createdUser");
            entity.Property(e => e.Description)
                .HasMaxLength(600)
                .HasColumnName("description");
            entity.Property(e => e.IsCreatedByUser).HasColumnName("isCreatedByUser");
            entity.Property(e => e.StatusId).HasColumnName("statusID");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");

            entity.HasOne(d => d.Category).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tickets_categories");

            entity.HasOne(d => d.CreatedUserNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CreatedUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tickets_users");

            entity.HasOne(d => d.Status).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tickets_status");
        });

        modelBuilder.Entity<TicketAssigment>(entity =>
        {
            entity.ToTable("ticketAssigments", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.TicketId).HasColumnName("ticketID");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketAssigments)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK_ticketAssigments_tickets");

            entity.HasOne(d => d.User).WithMany(p => p.TicketAssigments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ticketAssigments_users");
        });

        modelBuilder.Entity<TicketAttachment>(entity =>
        {
            entity.ToTable("ticketAttachment", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(200)
                .HasColumnName("contentType");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.FileData).HasColumnName("fileData");
            entity.Property(e => e.FileName)
                .HasMaxLength(500)
                .HasColumnName("fileName");
            entity.Property(e => e.TicketId).HasColumnName("ticketId");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketAttachments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ticketAttachment_tickets");
        });

        modelBuilder.Entity<TicketAttachmentHistory>(entity =>
        {
            entity.ToTable("ticketAttachmentHistory", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContentType)
                .HasMaxLength(200)
                .HasColumnName("contentType");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.FileData).HasColumnName("fileData");
            entity.Property(e => e.FileName)
                .HasMaxLength(500)
                .HasColumnName("fileName");
            entity.Property(e => e.IsTechSolution).HasColumnName("isTechSolution");
            entity.Property(e => e.TicketHistoryId).HasColumnName("ticketHistoryId");

            entity.HasOne(d => d.TicketHistory).WithMany(p => p.TicketAttachmentHistories)
                .HasForeignKey(d => d.TicketHistoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ticketAttachmentHistory");
        });

        modelBuilder.Entity<TicketStatusHistory>(entity =>
        {
            entity.ToTable("ticketStatusHistory", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coment)
                .HasMaxLength(500)
                .HasColumnName("coment");
            entity.Property(e => e.ComentSolution)
                .HasMaxLength(500)
                .HasColumnName("comentSolution");
            entity.Property(e => e.ProcessedAt).HasColumnType("datetime");
            entity.Property(e => e.ProcessedBy).HasMaxLength(120);
            entity.Property(e => e.TicketId).HasColumnName("ticketId");

            entity.HasOne(d => d.NewStatus).WithMany(p => p.TicketStatusHistoryNewStatuses)
                .HasForeignKey(d => d.NewStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ticketStatusHistory_statusNew");

            entity.HasOne(d => d.PreviousStatus).WithMany(p => p.TicketStatusHistoryPreviousStatuses)
                .HasForeignKey(d => d.PreviousStatusId)
                .HasConstraintName("FK_ticketStatusHistory_statusPrev");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ticketStatusHistory_tickets");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", "support");

            entity.HasIndex(e => e.Email, "Index_users_1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BranchId).HasColumnName("branchID");
            entity.Property(e => e.CellPhone)
                .HasMaxLength(20)
                .HasColumnName("cellPhone");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(200)
                .HasColumnName("firstName");
            entity.Property(e => e.Hash)
                .HasMaxLength(500)
                .HasColumnName("hash");
            entity.Property(e => e.Ip)
                .HasMaxLength(70)
                .HasColumnName("IP");
            entity.Property(e => e.LastName)
                .HasMaxLength(200)
                .HasColumnName("lastName");
            entity.Property(e => e.Recent).HasColumnName("recent");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser)
                .HasMaxLength(150)
                .HasColumnName("updatedUser");
            entity.Property(e => e.UserName)
                .HasMaxLength(70)
                .HasColumnName("userName");

            entity.HasOne(d => d.Branch).WithMany(p => p.Users)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_users_branches");
        });

        modelBuilder.Entity<UserDevice>(entity =>
        {
            entity.ToTable("userDevices", "support");

            entity.HasIndex(e => e.Email, "Index_userDevices_email").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DeviceToken)
                .HasMaxLength(450)
                .HasColumnName("deviceToken");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
        });

        modelBuilder.Entity<UserFunction>(entity =>
        {
            entity.ToTable("userFunctions", "support");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser)
                .HasMaxLength(120)
                .HasColumnName("createdUser");
            entity.Property(e => e.FunctionId).HasColumnName("functionID");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("updatedUser");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.Function).WithMany(p => p.UserFunctions)
                .HasForeignKey(d => d.FunctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_userFunctions_functions");

            entity.HasOne(d => d.User).WithMany(p => p.UserFunctions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_userFunctions_users");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("userRoles", "support");

            entity.HasIndex(e => new { e.UserId, e.RoleId }, "UC_UserRole").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedUser).HasColumnName("createdUser");
            entity.Property(e => e.RoleId).HasColumnName("roleID");
            entity.Property(e => e.State).HasColumnName("state");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updatedAt");
            entity.Property(e => e.UpdatedUser).HasColumnName("updatedUser");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.CreatedUserNavigation).WithMany(p => p.UserRoleCreatedUserNavigations)
                .HasForeignKey(d => d.CreatedUser)
                .HasConstraintName("FK_userRoles_users_created");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_userRoles_userRoles");

            entity.HasOne(d => d.UpdatedUserNavigation).WithMany(p => p.UserRoleUpdatedUserNavigations)
                .HasForeignKey(d => d.UpdatedUser)
                .HasConstraintName("FK_userRoles_users_updated");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoleUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_userRoles_users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
