using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;
using TMS.Domain.TrainingDomain.Session;

namespace TMS.Application.Training.TrainingBatchApp.Commands.AddSessionToTrainingBatch;

public class AddSessionToTrainingBatchCommandHandler : IRequestHandler<AddSessionToTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public AddSessionToTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<ResultBase> Handle(AddSessionToTrainingBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdWithSessionsAsync(request.BatchId, cancellationToken);

        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var sessionResult = Session.Create(
            request.BatchId,
            request.StartTime,
            request.EndTime,
            request.RoomId);

        if (sessionResult is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var addResult = batch.AddSession(sessionResult.StartTime, sessionResult.EndTime, sessionResult.RoomId);
        if (addResult is null) return ResultBase.Failure(addResult.Error);

        await _trainingBatchRepository.AddSessionToTrainingBatchAsync(sessionResult, cancellationToken);
        return ResultBase.Success();
    }
}
