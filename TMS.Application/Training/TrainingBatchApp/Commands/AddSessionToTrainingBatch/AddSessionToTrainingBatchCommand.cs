using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.AddSessionToTrainingBatch;

public record AddSessionToTrainingBatchCommand(
    int BatchId,
    DateTime StartTime,
    DateTime EndTime,
    int? RoomId) : IRequest<ResultBase>;