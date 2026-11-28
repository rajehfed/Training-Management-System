using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.StartTrainingBatch;

public sealed record StartTrainingBatchCommand(int BatchId) : IRequest<ResultBase>;
