using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchById;

public record GetTrainingBatchByIdQuery(int BatchId) : IRequest<TrainingBatchDto>;
