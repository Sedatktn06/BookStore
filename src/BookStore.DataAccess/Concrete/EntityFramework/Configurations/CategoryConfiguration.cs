using BookStore.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.DataAccess.Concrete.EntityFramework.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category");

            builder.HasKey(x => x.Id);

            builder.Property(category => category.Name)
           .IsRequired()
           .HasMaxLength(100);

            builder.Property(category => category.CreatedDate)
                .IsRequired();

            builder.Property(category => category.UpdatedDate)
                .IsRequired(false);

            builder.Property(category => category.IsDeleted)
                .IsRequired();

            builder.HasQueryFilter(category => !category.IsDeleted);
        }
    }
}
