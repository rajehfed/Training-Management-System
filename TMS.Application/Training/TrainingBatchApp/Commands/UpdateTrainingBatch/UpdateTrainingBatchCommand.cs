using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.UpdateTrainingBatch;

public record UpdateTrainingBatchCommand(
    int BatchId,
    int CourseId,
    int MentorId,
    DateOnly StartDate,
    DateOnly EndDate) : IRequest<ResultBase>;