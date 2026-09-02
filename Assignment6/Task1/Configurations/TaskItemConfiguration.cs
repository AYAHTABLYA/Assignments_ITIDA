//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Task1.Models;

//namespace Task1.Configurations
//{
//    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
//    {
//        public void Configure(EntityTypeBuilder<TaskItem> entity)
//        {
//            entity.ToTable("TaskItems");
//            entity.HasKey(e => e.Id);

//            entity.Property(e => e.Title)
//                  .IsRequired()
//                  .HasMaxLength(200);

//            entity.Property(e => e.Description)
//                  .HasMaxLength(1000);

//            entity.HasOne(e => e.User)
//                  .WithMany(u => u.Tasks)
//                  .HasForeignKey(e => e.UserId);

//        }
//    }
//}