using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByCourseId;

public class GetTrainingBatchesByCourseIdQueryHandler : IRequestHandler<GetTrainingBatchesByCourseIdQuery, List<TrainingBatchDto>>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public GetTrainingBatchesByCourseIdQueryHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<List<TrainingBatchDto>> Handle(GetTrainingBatchesByCourseIdQuery request, CancellationToken cancellationToken)
    {
        var trainingBatches = await _trainingBatchRepository.GetTrainingBatchesByCourseIdAsync(request.CourseId, cancellationToken);
        return trainingBatches?.Select(b => ToBatchDto.ToDto(b)).ToList() ?? [];
    }
}
