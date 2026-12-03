namespace TMS.Application;

public sealed record AddSessionRequest(DateTime StartTime, DateTime EndTime, int RoomId);