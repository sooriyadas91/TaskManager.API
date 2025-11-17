using AutoMapper;
using TaskManager.Application.Task.Commands;
using TaskManager.Application.Task.Dto;
using TaskManager.Domain.Entities;


namespace TaskManager.Application.Task.Profiles;

public class TaskProfile : Profile
{
    public TaskProfile()
    {
        CreateMap<CreateTaskCommand, TaskItem>();

        CreateMap<UpdateTaskCommand, TaskItem>();

        CreateMap<TaskItem, TaskItemDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority != null ? src.Priority.Name : null));
    }
}

