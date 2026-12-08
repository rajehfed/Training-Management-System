using TMS.Application.Shared.Models.DTOs;
using TMS.Domain.Training.TrainingBatch;

namespace TMS.Application.Shared.Models.DTOs.ToDtosMappers;

public static class ToBatchDto
{
    public static TrainingBatchDto ToDto(this TrainingBatch batch)
    {
        return batch is null
            ? throw new ArgumentNullException(nameof(batch))
            : new TrainingBatchDto
        {
            BatchId = batch.Id,
            MentorID = batch.MentorID,
            CourseID = batch.CourseID,
            StartDate = batch.StartDate!.Value,
            EndDate = batch.EndDate!.Value,
            Status = batch.Status.Name,
            CreatedAt = batch.CreatedAt,
            UpdatedAt = batch.UpdatedAt,
            Sessions = [.. batch.Sessions.Select(s => new SessionDto
            {
                SessionId = s.Id,
                BatchId = s.BatchId,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Status = s.Status.Name,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                RoomId = s.RoomId
            })]
        };
    }
}
