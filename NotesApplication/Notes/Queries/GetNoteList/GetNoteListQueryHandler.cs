using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MediatR;
using NotesApplication.Interfaces;

namespace NotesApplication.Notes.Queries.GetNoteList
{
    public class GetNoteListQueryHandler:IRequestHandler<GetNoteListQuery,NoteListVm>
    {
        private readonly IMapper _mapper;
        private readonly INotesDbContext _dbContext;

        public GetNoteListQueryHandler(INotesDbContext dbContext,IMapper mapper) => (_dbContext,_mapper)=(dbContext, mapper);

        public async Task<NoteListVm> Handle(GetNoteListQuery request,CancellationToken cancellationToken)
        {
            var notesQuery = await _dbContext.Notes
                .Where(note => note.UserId==request.UserId)
                .ProjectTo<NoteLookupDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return new NoteListVm { Notes= notesQuery };
        }
    }
}
