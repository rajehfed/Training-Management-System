using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CreateNewTrainingBatch;

public record CreateNewTrainingBatchCommand(
    int CourseId, 
    int MentorId,
    DateOnly StartDate,
    DateOnly EndDate) : IRequest<ResultBase>;
