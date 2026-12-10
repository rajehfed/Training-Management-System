using MediatR;
using Microsoft.AspNetCore.Mvc;
using TMS.API.Helpers;
using TMS.Application.Commercial.OfferApp.Commands.ArchiveOffer;
using TMS.Application.Commercial.OfferApp.Commands.ChangePrice;
using TMS.Application.Commercial.OfferApp.Commands.ChangeSellableItem;
using TMS.Application.Commercial.OfferApp.Commands.CreateNewOffer;
using TMS.Application.Commercial.OfferApp.Commands.InDraftOffer;
using TMS.Application.Commercial.OfferApp.Commands.PublishOffer;
using TMS.Application.Commercial.OfferApp.Commands.UpdateOffer;
using TMS.Application.Commercial.OfferApp.Queries.GetAllOffers;
using TMS.Application.Commercial.OfferApp.Queries.GetOfferById;
using TMS.Domain.Shared.Results;

namespace TMS.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OfferController : ApiControllerBase
{
    private readonly ISender _sender;

    public OfferController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOffer(
        [FromBody] CreateNewOfferCommand command,
        CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(command, cancellationToken));

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateOffer(
        [FromRoute] int id,
        [FromBody] UpdateOfferCommand command,
        CancellationToken cancellationToken)
        => HandleResult(await _sender.Send(command with { OfferId = id }, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetOfferById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetOfferByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllOffers(
        CancellationToken cancellationToken)
    {
        var query = new GetAllOffersQuery();
        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPatch("{id:int}/Archive")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ArchiveOffer(
        [FromRoute] int id,
        CancellationToken cancellationToken) => HandleResult(await _sender.Send(new ArchiveOfferCommand(id), cancellationToken));

    [HttpPatch("{id:int}/Publish")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PublishOffer(
       [FromRoute] int id,
       CancellationToken cancellationToken) => HandleResult(await _sender.Send(new PublishOfferCommand(id), cancellationToken));

    [HttpPatch("{id:int}/InDraft")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> InDraftOffer(
       [FromRoute] int id,
       CancellationToken cancellationToken) => HandleResult(await _sender.Send(new InDraftOfferCommand(id), cancellationToken));

    [HttpPatch("{id:int}/Changing Price")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangeOfferPrice(
       [FromRoute] int id,
       [FromBody] ChangePriceCommand command,
       CancellationToken cancellationToken) => HandleResult(await _sender.Send(new ChangePriceCommand(id, command.NewPrice), cancellationToken));

    [HttpPatch("{id:int}/Change Sellable Item")]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResultBase), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangeSellableItem(
       [FromRoute] int id,
       [FromBody] ChangeSellableItemCommand command,
       CancellationToken cancellationToken) => HandleResult(await _sender.Send(new ChangeSellableItemCommand(id, command.NewSellableItemId), cancellationToken));
}