using System;
using Microsoft.EntityFrameworkCore;
using NotesApplication.Notes.Queries.GetNoteDetails;
using NotesDomain;
using NotesPersistence;

namespace NotesTests.Common
{
    public class NotesContextFactory
    {
        public static Guid UserAId = Guid.NewGuid();
        public static Guid UserBId = Guid.NewGuid();

        public static Guid NoteIdForDelete = Guid.NewGuid();
        public static Guid NoteIdForUpdate = Guid.NewGuid();

        public static NotesDbContext Create()
        {
            var options = new DbContextOptionsBuilder<NotesDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var context = new NotesDbContext(options); 
            context.Database.EnsureCreated();
            context.Notes.AddRange(
                new Note
                {
                    CreationDate = DateTime.Today,
                    Details = "Details1",
                    EditDate = null,
                    Id=Guid.Parse("006D7F8F-8E1A-4371-A920-F0310DA2BD8E"),
                    Title="Title1",
                    UserId=UserAId
                },
                new Note
                {
                    CreationDate = DateTime.Today,
                    Details = "Details2",
                    EditDate = null,
                    Id = Guid.Parse("F58A9BBA-8DF1-449E-B8BE-21E52E0B1BFD"),
                    Title = "Title2",
                    UserId = UserBId
                },
                 new Note
                 {
                     CreationDate = DateTime.Today,
                     Details = "Details3",
                     EditDate = null,
                     Id = NoteIdForDelete,
                    Title = "Title3",
                     UserId = UserAId
                 },
                 new Note
                 {
                     CreationDate = DateTime.Today,
                     Details = "Details4",
                     EditDate = null,
                     Id = NoteIdForUpdate,
                     Title = "Title4",
                     UserId = UserBId
                 }
                );

            context.SaveChanges();
            return context;
        }


        public static void Destroy(NotesDbContext context)
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

    }
}
