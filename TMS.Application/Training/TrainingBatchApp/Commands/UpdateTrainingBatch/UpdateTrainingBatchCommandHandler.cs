using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Training.TrainingBatchApp.Commands.UpdateTrainingBatch;

public class UpdateTrainingBatchCommandHandler : IRequestHandler<UpdateTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public UpdateTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<ResultBase> Handle(UpdateTrainingBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdAsync(request.BatchId, cancellationToken);

        if (batch is null)
            return ResultBase.Failure(TrainingBatchError.TrainingBatchNotFound);

        var updateResult = batch.UpdateDetails(
            request.CourseId,
            request.MentorId,
            request.StartDate,
            request.EndDate);

        if (!updateResult.IsSuccess)
            return ResultBase.Failure(updateResult.Error ?? TrainingBatchError.UpdateFailed);

        await _trainingBatchRepository.UpdateAsync(batch, cancellationToken);

        return ResultBase.Success();
    }
}
