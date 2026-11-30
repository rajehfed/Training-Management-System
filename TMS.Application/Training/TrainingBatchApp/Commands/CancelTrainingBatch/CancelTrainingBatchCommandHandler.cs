using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CancelTrainingBatch;

public sealed class CancelTrainingBatchCommandHandler : IRequestHandler<CancelTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;
    public CancelTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<ResultBase> Handle(
        CancelTrainingBatchCommand request,
        CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdAsync(request.TrainingBatchId, cancellationToken);
        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var result = batch.Cancel();
        if (!result.IsSuccess)
            return ResultBase.Failure(result.Error);

        await _trainingBatchRepository.UpdateAsync(batch, cancellationToken);
        return ResultBase.Success();
    }
{
}
