using System;
using Microsoft.EntityFrameworkCore;


namespace NotesPersistence.EntityTepeConfigurations
{
    public class NoteConfiguration : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            builder.HasKey(NoteConfiguration => note.Id);
            builder.HasIndex(NoteConfiguration => note.Id).IsUnique();
            builder.Property(mote => note.Id).HasMaxLength(250);

        }

    }
}