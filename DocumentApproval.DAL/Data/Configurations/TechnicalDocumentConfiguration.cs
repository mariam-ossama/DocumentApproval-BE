using DocumentApproval.DAL.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Configurations
{
    public class TechnicalDocumentConfiguration : IEntityTypeConfiguration<TechnicalDocument>
    {
        public void Configure(EntityTypeBuilder<TechnicalDocument> builder)
        {
            builder.ToTable("Documents");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.Department)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Feedback)
                .HasMaxLength(1000);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();

            builder.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReviewedBy)
                .WithMany()
                .HasForeignKey(x => x.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.AuthorId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => x.Department);

            builder.HasIndex(x => x.CreatedAt);

            builder.HasIndex(x => new
            {
                x.AuthorId,
                x.Status
            });
        }
    }
}
