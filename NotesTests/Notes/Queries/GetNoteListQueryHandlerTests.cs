using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotesApplication.Notes.Queries.GetNoteList;
using Xunit;
using AutoMapper;
using System.Threading;
using NotesPersistence;
using NotesTests.Common;
using Shouldly;

namespace NotesTests.Notes.Queries
{

    [Collection("QueryCollection")]
    public  class GetNoteListQueryHandlerTests
    {

        private readonly NotesDbContext Context;
        private readonly IMapper Mapper;
        
        public GetNoteListQueryHandlerTests(QueryTextFixture fixture)
        {
            Context = fixture.Context;
            Mapper = fixture.Mapper;
        }
        
        [Fact]
        public async Task GetNoteListQueryHandler_Success()
        {
            //Arrange
            var handler = new GetNoteListQueryHandler(Context,Mapper);

            //Act

            var result = await handler.Handle(
                new GetNoteListQuery
                {
                    UserId = NotesContextFactory.UserBId
                }, CancellationToken.None
                );


            //Assert
            result.ShouldBeOfType<NoteListVm>();
            result.Notes.Count.ShouldBe( 2 );
        }
    }
}
