using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using NotesApplication.Interfaces;
using NotesApplication.Common.Mapping;
using NotesPersistence;
using Xunit;
using System.Reflection;


namespace NotesTests.Common
{
    public class QueryTextFixture : IDisposable
    {
        public NotesDbContext Context;
        public IMapper Mapper;
        
        public QueryTextFixture()
        {
            Context=NotesContextFactory.Create();
            var configurationProvider = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AssemblyMappingProfile(typeof(INotesDbContext).Assembly));
            });
            Mapper = configurationProvider.CreateMapper();

        }
        
        public void Dispose()
        {
            NotesContextFactory.Destroy(Context);
        }

    
    }

    [CollectionDefinition("QueryCollection")]
    public class QueryCollection : ICollectionFixture<QueryTextFixture> { }

}
