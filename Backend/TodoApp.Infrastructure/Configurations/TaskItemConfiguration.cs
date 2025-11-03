using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoApp.Domain.Entities;

namespace TodoApp.Infrastructure.Configurations
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("TaskItems");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(250);
            builder.Property(x => x.Detail).HasColumnType("nvarchar(max)").IsRequired(false);
            builder.Property(x => x.IsCompleted).IsRequired();
            builder.Property(x => x.CreateDate).IsRequired();
            builder.Property(x => x.UserId).IsRequired().HasMaxLength(50);

            // Map enum property PriorityLevel as int
            builder.Property(x => x.Priority)
                   .HasConversion<int>()
                   .HasColumnName("Priority")
                   .IsRequired();

            builder.HasIndex(x => new { x.UserId, x.CreateDate, x.Id });

        }
    }

}
