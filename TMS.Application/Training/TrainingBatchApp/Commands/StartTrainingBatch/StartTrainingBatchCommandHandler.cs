using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Training.TrainingBatchApp.Commands.StartTrainingBatch;

internal class StartTrainingBatchCommandHandler : IRequestHandler<StartTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public StartTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }

    public async Task<ResultBase> Handle(
        StartTrainingBatchCommand request,
        CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdAsync(request.BatchId, cancellationToken);
        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var result = batch.Start();
        if (!result.IsSuccess)
            return ResultBase.Failure(result.Error);

        await _trainingBatchRepository.UpdateAsync(batch, cancellationToken);

        return ResultBase.Success();
    }
}
