using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CompleteTrainingBatch;

public record CompleteTrainingBatchCommand(int TrainingBatchId) : IRequest<ResultBase>;