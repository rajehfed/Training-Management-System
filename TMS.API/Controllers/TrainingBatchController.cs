using MediatR;
using Microsoft.AspNetCore.Mvc;
using TMS.API.Helpers;
using TMS.Application;
using TMS.Application.Training.TrainingBatchApp.Commands.AddSessionToTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Commands.CancelTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Commands.CompleteTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Commands.CreateNewTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Commands.StartTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Commands.UpdateTrainingBatch;
using TMS.Application.Training.TrainingBatchApp.Queries.GetAllTrainingBatches;
using TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchById;
using TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByCourseId;
using TMS.Application.Training.TrainingBatchApp.Queries.GetTrainingBatchesByMentorId;
using TMS.Domain.Shared.Results;

namespace TMS.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TrainingBatchController : ApiControllerBase
{
    private readonly ISender _sender;

    public TrainingBatchController(ISender sender) => _sender = sender;

    [HttpPost]
    public async Task<IActionResult> CreateTrainingBatch(
        [FromBody] CreateNewTrainingBatchCommand command, 
        CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(command, cancellationToken));

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateTrainingBatch(
        int id,
        [FromBody] UpdateTrainingBatchCommand command,
        CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(command with { BatchId = id }, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTrainingBatchById(
        int id,
        CancellationToken cancellationToken)
    {
        var query = new GetTrainingBatchByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllTrainingBatches(CancellationToken cancellationToken)
    {
        var query = new GetAllTrainingBatchesQuery();
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("mentor/{mentorId:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTrainingBatchesByMentorId(int mentorId, CancellationToken cancellationToken)
    {
        var query = new GetTrainingBatchesByMentorIdQuery(mentorId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("course/{courseId:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTrainingBatchesByCourseId(int courseId, CancellationToken cancellationToken)
    {
        var query = new GetTrainingBatchesByCourseIdQuery(courseId);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{batchId:int}/sessions/AddSessionToTrainingBatch")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddSessionToTrainingBatch(
        int batchId,
        [FromBody] AddSessionRequest request,
        CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(
            new AddSessionToTrainingBatchCommand(batchId, request.StartTime, request.EndTime, request.RoomId),
            cancellationToken: cancellationToken
        ));

    [HttpPatch("{batchId:int}/Cancel")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CancelTrainingBatch(int batchId, CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(new CancelTrainingBatchCommand(batchId), cancellationToken));

    [HttpPatch("{batchId:int}/Complete")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CompleteTrainingBatch(int batchId, CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(new CompleteTrainingBatchCommand(batchId), cancellationToken));

    [HttpPatch("{batchId:int}/Start")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> StartTrainingBatch(int batchId, CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(new StartTrainingBatchCommand(batchId), cancellationToken));
}
