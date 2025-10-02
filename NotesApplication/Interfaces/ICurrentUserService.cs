using System;



namespace NotesApplication.Interfaces
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
    }
}
