using AutoMapper;
using System;
using NotesApplication.Common.Mapping;
using NotesWebApi.Models;
using NotesApplication.Notes.Commands.UpdateNote;
using NotesApplication.Notes.Commands.CreateNote;
using NotesApplication.Notes.Commands.DeleteCommand;
using Microsoft.AspNetCore.Components;


namespace NotesWebApi.Models
{
    [Route("api/[controller]")]
    public class UpdateNoteDto : IMapWith<UpdateNoteCommand>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public void Mapping (Profile profile)
        {
            profile.CreateMap<UpdateNoteDto, UpdateNoteCommand>()
                .ForMember(noteCommand => noteCommand.Id, opt => opt.MapFrom(noteDto => noteDto.Id))
                .ForMember(noteCommand => noteCommand.Title, opt => opt.MapFrom(noteDto => noteDto.Title))
                .ForMember(noteCommand => noteCommand.Details, opt => opt.MapFrom(noteDto => noteDto.Details));
        }
    }
}
