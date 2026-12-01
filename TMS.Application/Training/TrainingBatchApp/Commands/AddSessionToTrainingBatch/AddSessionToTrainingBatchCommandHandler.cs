using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;
using TMS.Domain.TrainingDomain.Session;

namespace TMS.Application.Training.TrainingBatchApp.Commands.AddSessionToTrainingBatch;

public class AddSessionToTrainingBatchCommandHandler : IRequestHandler<AddSessionToTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddSessionToTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository, IUnitOfWork unitOfWork)
    {
        _trainingBatchRepository = trainingBatchRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ResultBase> Handle(AddSessionToTrainingBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdWithSessionsAsync(request.BatchId, cancellationToken);

        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var addResult = batch.AddSession(request.StartTime, request.EndTime, request.RoomId);
        if (!addResult.IsSuccess) return ResultBase.Failure(addResult.Error!);

        await _trainingBatchRepository.AddSessionToTrainingBatchAsync(addResult.Value!, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}
