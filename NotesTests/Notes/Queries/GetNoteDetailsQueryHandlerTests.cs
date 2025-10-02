
using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using NotesApplication.Notes.Queries.GetNoteDetails;
using NotesPersistence;
using NotesTests.Common;
using Shouldly;
using Xunit;


namespace NotesTests.Notes.Queries
{
    // HUI
    [Collection("QueryCollection")]
    public class GetNoteDetailsQueryHandlerTests
    {
        private readonly NotesDbContext Context;
        private readonly IMapper Mapper;

        public GetNoteDetailsQueryHandlerTests(QueryTextFixture fixture)
        {
            Context = fixture.Context;
            Mapper=fixture.Mapper;
        }

        // HUI
        [Fact]
        public async Task GetNoteDetailsQueryHandler_Success()
        {
            //Arrange
            var handler = new GetNoteDetailsQueryHandler(Context,Mapper);
            //Act
            var result = await handler.Handle(
                new GetNoteDetailsQuery
                {
                    UserId = NotesContextFactory.UserBId,
                    Id = Guid.Parse("F58A9BBA-8DF1-449E-B8BE-21E52E0B1BFD")
                }, CancellationToken.None);

            //Assert
            result.ShouldBeOfType<NoteDetailsVm>();
            result.Title.ShouldBe("Title2");
            result.CreationDate.ShouldBe(DateTime.Today);
        }
    }
}
