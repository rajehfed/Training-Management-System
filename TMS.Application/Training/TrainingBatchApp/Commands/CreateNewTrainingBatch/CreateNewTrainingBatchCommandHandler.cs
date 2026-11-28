using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared.Results;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Training.TrainingBatchApp.Commands.CreateNewTrainingBatch;

public class CreateNewTrainingBatchCommandHandler : IRequestHandler<CreateNewTrainingBatchCommand, ResultBase>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;
    private readonly ICourseRepository _courseRepository;

    public CreateNewTrainingBatchCommandHandler(ITrainingBatchRepository trainingBatchRepository, ICourseRepository courseRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
        _courseRepository = courseRepository;
    }

    public async Task<ResultBase> Handle(CreateNewTrainingBatchCommand request, CancellationToken cancellationToken)
    {
        var courseExists = await _courseRepository.ExistsAsync(request.CourseId, cancellationToken);
        if(!courseExists)
            return ResultBase.Failure(TrainingBatchError.CourseRequired);

        var batchResult = TrainingBatch.Create(request.CourseId, request.MentorId, request.StartDate, request.EndDate);

        if(batchResult is not TrainingBatch batch)
            return ResultBase.Failure(TrainingBatchError.CreationFailed);

        await _trainingBatchRepository.AddAsync(batch, cancellationToken);

        return ResultBase.Success();
    }
}
