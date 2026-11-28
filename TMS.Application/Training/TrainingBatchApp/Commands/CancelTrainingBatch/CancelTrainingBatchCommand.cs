using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CancelTrainingBatch;

public record CancelTrainingBatchCommand(int TrainingBatchId) : IRequest<ResultBase>;