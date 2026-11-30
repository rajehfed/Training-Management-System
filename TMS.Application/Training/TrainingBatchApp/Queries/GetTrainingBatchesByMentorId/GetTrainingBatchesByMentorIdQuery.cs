using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByMentorId;

public record GetTrainingBatchesByMentorIdQuery(int MentorId) : IRequest<List<TrainingBatchDto>>;