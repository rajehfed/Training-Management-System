using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchById;

public class GetTrainingBatchByIdQueryHandler : IRequestHandler<GetTrainingBatchByIdQuery, TrainingBatchDto>
{
    private readonly ITrainingBatchRepository _trainingBatchRepository;

    public GetTrainingBatchByIdQueryHandler(ITrainingBatchRepository trainingBatchRepository)
    {
        _trainingBatchRepository = trainingBatchRepository;
    }
    public async Task<TrainingBatchDto> Handle(GetTrainingBatchByIdQuery request, CancellationToken cancellationToken)
    {
        var batch = await _trainingBatchRepository.GetByIdAsync(request.BatchId, cancellationToken);

        if (batch is null)
            throw new KeyNotFoundException($"Training batch with ID {request.BatchId} not found.");

        return ToBatchDto.ToDto(batch);
    }
}
