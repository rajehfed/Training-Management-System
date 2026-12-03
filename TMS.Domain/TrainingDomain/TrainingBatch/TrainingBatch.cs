using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;
using TMS.Domain.TrainingDomain.Session;
using TMS.Domain.TrainingDomain.TrainingBatch;
using TMS.Domain.TrainingDomain.TrainingBatch.Events;

namespace TMS.Domain.Training.TrainingBatch;

public class TrainingBatch : AggregateRoot<int>
{
    public int CourseID { get; private set; }
    public int? MentorID { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public TrainingBatchStatus Status { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Session> _sessions = new List<Session>();
    public IReadOnlyCollection<Session> Sessions => _sessions.AsReadOnly();
    public TrainingBatch() : base(default) { }
    public TrainingBatch(
        int id,
        int courseId,
        int? mentorId,
        DateOnly startDate,
        DateOnly? endDate,
        TrainingBatchStatus status,
        DateTime createdAt,
        DateTime? updatedAt,
        List<Session> sessions) : base(id)
    {
        if (courseId <= 0)
            throw new DomainException(TrainingBatchError.CourseRequired);

        CourseID = courseId;
        MentorID = mentorId;
        StartDate = startDate;
        EndDate = endDate;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Status = status;
        _sessions = sessions;
    }

    public static TrainingBatch Create(
        int courseId,
        int mentorId,
        DateOnly startDate,
        DateOnly endDate) => new(
            id: 0,
            courseId: courseId,
            mentorId: mentorId,
            startDate: startDate,
            endDate: endDate,
            status: TrainingBatchStatus.Draft,
            createdAt: DateTime.UtcNow,
            updatedAt: null,
            sessions: []);

    public Result<Session> AddSession(DateTime startTime, DateTime endTime, int? roomID)
    {
         if (Status == TrainingBatchStatus.Archived || Status == TrainingBatchStatus.Completed)
             return TrainingBatchError.CannotCreateSessionForThisBatch;

        var sessionResult = Session.Create(this.Id, startTime, endTime, roomID);

        if (!sessionResult.IsSuccess)
            return sessionResult.Error!;

        var session = sessionResult.Value!;

        this.AddDomainEvent(new AddSessionToTrainingBatchDomainEvent());
        _sessions.Add(session);
        
        this.UpdatedAt = DateTime.UtcNow;
        return session;
    }
    public ResultBase Start()
    {
        if (Status != TrainingBatchStatus.Draft)
            return TrainingBatchError.InvalidStatus;

        if (!StartDate.HasValue)
            return TrainingBatchError.StartDateRequired;

        if (_sessions.Count == 0)
            return TrainingBatchError.NoSessionsToStart;

        this.AddDomainEvent(new TrainingBatchStartedDomainEvent());
        Status = TrainingBatchStatus.InProgress;

        UpdatedAt = DateTime.UtcNow;
        return ResultBase.Success();
    }
    public ResultBase Complete()
    {
        if(this.Status != TrainingBatchStatus.InProgress)
            return TrainingBatchError.InvalidStatus;

        var hasFutureSessions = _sessions.Any(s => s.StartTime > DateTime.UtcNow);

        if (hasFutureSessions)
            return TrainingBatchError.FutureSessionsExist;

        this.AddDomainEvent(new TrainingBatchCompletedDomainEvent());
        Status = TrainingBatchStatus.Completed;

        UpdatedAt = DateTime.UtcNow;
        return ResultBase.Success();
    }
    public ResultBase Cancel()
    {
        if(this.Status != TrainingBatchStatus.Draft && this.Status != TrainingBatchStatus.InProgress)
            return TrainingBatchError.InvalidStatus;

        this.AddDomainEvent(new TrainingBatchCancelledDomainEvent(this.Id));
        Status = TrainingBatchStatus.Archived;

        UpdatedAt = DateTime.UtcNow;
        return ResultBase.Success();
    }

    public ResultBase UpdateDetails(int courseId, int mentorId, DateOnly startDate, DateOnly endDate)
    {
        if (courseId <= 0)
            return TrainingBatchError.CourseRequired;
        CourseID = courseId;
        MentorID = mentorId;
        StartDate = startDate;
        EndDate = endDate;
        UpdatedAt = DateTime.UtcNow;
        return ResultBase.Success();
    }
}
