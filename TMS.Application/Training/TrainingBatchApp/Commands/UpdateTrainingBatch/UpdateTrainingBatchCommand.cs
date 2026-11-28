using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.UpdateTrainingBatch;

public record UpdateTrainingBatchCommand(int BatchId,
    int CourseId,
    int MentorId,
    DateTime StartDate,
    DateTime EndDate) : IRequest<ResultBase>;