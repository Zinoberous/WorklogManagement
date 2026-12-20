using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using WorklogManagement.Domain.Core;

namespace WorklogManagement.Data.Core;

public static class EntityTypeBuilderExtensions
{
    public static EntityTypeBuilder<T> ConfigureEntity<T>(this EntityTypeBuilder<T> builder, string tableName, string? schemaName = null)
        where T : Entity
    {
        builder.ToTable(tableName, schemaName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        return builder;
    }

    public static EntityTypeBuilder<T> ConfigureAttachmentEntity<T>(this EntityTypeBuilder<T> builder, string tableName, string? schemaName = null)
        where T : AttachmentEntity
    {
        builder.ToTable(tableName, schemaName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Ignore(x => x.Data);

        builder.Property(x => x.Comment)
            .IsRequired(false);

        return builder;
    }

    public static EntityTypeBuilder<T> ConfigureTypeDefinitionEntity<T>(this EntityTypeBuilder<T> builder, string tableName, string? schemaName = null)
        where T : TypeDefinitionEntity
    {
        builder.ToTable(tableName, schemaName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        return builder;
    }

    public static EntityTypeBuilder<TEntity> HasData<TEntity, TEnum>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : TypeDefinitionEntity
        where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>()
            .Select(value => new
            {
                Id = Convert.ToInt32(value),
                Name = value.ToString()
            });

        builder.HasData(values);

        return builder;
    }
}

