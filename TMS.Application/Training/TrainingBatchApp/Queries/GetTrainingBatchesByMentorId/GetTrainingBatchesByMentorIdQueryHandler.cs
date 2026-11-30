using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByMentorId;

public class GetTrainingBatchesByMentorIdQueryHandler : IRequestHandler<GetTrainingBatchesByMentorIdQuery, List<TrainingBatchDto>>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public GetTrainingBatchesByMentorIdQueryHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<List<TrainingBatchDto>> Handle(GetTrainingBatchesByMentorIdQuery request, CancellationToken cancellationToken)
    {
        var trainingBatches = await _trainingBatchRepository.GetTrainingBatchesByMentorIdAsync(request.MentorId, cancellationToken);
        return trainingBatches?.Select(b => ToBatchDto.ToDto(b)).ToList() ?? [];
    }
}
