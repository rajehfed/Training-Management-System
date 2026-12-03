using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetAllTrainingBatches;

public class GetAllTrainingBatchesQueryHandler : IRequestHandler<GetAllTrainingBatchesQuery, List<TrainingBatchDto>>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public GetAllTrainingBatchesQueryHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<List<TrainingBatchDto>> Handle(
        GetAllTrainingBatchesQuery request, 
        CancellationToken cancellationToken)
    {
        var batches = await _trainingBatchRepository.GetAllTrainingBatchesAsync(cancellationToken: cancellationToken);

        var result = batches?.Select(b => ToBatchDto.ToDto(b)).ToList();

        return result ?? [];
    }
}
