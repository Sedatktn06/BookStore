using BookStore.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.DataAccess.Concrete.EntityFramework.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x=> x.AuthorName)
            .IsRequired()
            .HasMaxLength (200);

        builder.Property(book => book.Description)
            .HasMaxLength(1000);

        builder.Property(book => book.Isbn)
            .HasMaxLength(20);

        builder.Property(book => book.PageCount)
            .IsRequired();

        builder.Property(book => book.Price)
            .HasPrecision(18, 2);

        builder.Property(book => book.CreatedDate)
            .IsRequired();

        builder.Property(book => book.UpdatedDate)
            .IsRequired(false);

        builder.Property(book => book.IsDeleted)
            .IsRequired();

        builder.HasQueryFilter(book => !book.IsDeleted);
    }
}