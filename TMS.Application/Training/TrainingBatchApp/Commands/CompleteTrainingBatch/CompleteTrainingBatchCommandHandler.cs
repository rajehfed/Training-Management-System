using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CompleteTrainingBatch;

public sealed class CompleteTrainingBatchCommandHandler : IRequestHandler<CompleteTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;
    public CompleteTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<ResultBase> Handle(
        CompleteTrainingBatchCommand request,
        CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdAsync(request.TrainingBatchId, cancellationToken);
        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var result = batch.Complete();
        if (!result.IsSuccess)
            return ResultBase.Failure(result.Error);

        await _trainingBatchRepository.UpdateAsync(batch, cancellationToken);
        return ResultBase.Success();
    }
{
}
