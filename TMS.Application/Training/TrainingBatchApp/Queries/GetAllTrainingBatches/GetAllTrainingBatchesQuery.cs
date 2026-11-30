using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetAllTrainingBatches;

public sealed record GetAllTrainingBatchesQuery() : IRequest<List<TrainingBatchDto>>;
