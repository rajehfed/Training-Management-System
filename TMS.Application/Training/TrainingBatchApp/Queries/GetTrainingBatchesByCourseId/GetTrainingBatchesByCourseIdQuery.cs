using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByCourseId;

public record GetTrainingBatchesByCourseIdQuery(int CourseId) : IRequest<List<TrainingBatchDto>>;
