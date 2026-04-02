using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.CompanyFolios;
using HotelBooking.API.Application.Queries.CompanyFolios;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.CompanyFolios;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize(Roles = "Admin,FrontDesk")]
[Route("api/company-folios")]
public class CompanyFoliosController : ControllerBase
{
    private readonly IMediator _mediator;

    public CompanyFoliosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<CompanyFolioDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? search)
    {
        var result = await _mediator.Send(
            new GetAllCompanyFoliosQuery(pagination, search));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommandResult<CompanyFolioDetailDTO>>> GetById(int id)
    {
        var result = await _mediator.Send(
            new GetCompanyFolioByIdQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPost]
    public async Task<ActionResult<CommandResult<CompanyFolioDetailDTO>>> Create(
        [FromBody] CreateCompanyFolioDTO model)
    {
        var result = await _mediator.Send(
            new CreateCompanyFolioCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CommandResult<CompanyFolioDetailDTO>>> Update(
        int id, [FromBody] UpdateCompanyFolioDTO model)
    {
        var result = await _mediator.Send(
            new UpdateCompanyFolioCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var result = await _mediator.Send(
            new GetCompanyFolioPdfQuery(id));

        if (result.Response is null)
        {
            return NotFound(new { errors = result.Errors });
        }

        return File(result.Response, "application/pdf", $"folio-{id}.pdf");
    }

    // ──── Transactions ────

    [HttpGet("{id:int}/transactions")]
    public async Task<ActionResult<CommandResult<List<CompanyFolioTransactionDTO>>>> GetTransactions(int id)
    {
        var result = await _mediator.Send(new GetFolioTransactionsQuery(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPost("{id:int}/transactions")]
    public async Task<ActionResult<CommandResult<CompanyFolioTransactionDTO>>> CreateTransaction(
        int id, [FromBody] CreateCompanyFolioTransactionDTO model)
    {
        var result = await _mediator.Send(new CreateTransactionCommand(id, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id:int}/transactions/{txId:int}")]
    public async Task<ActionResult<CommandResult<CompanyFolioTransactionDTO>>> UpdateTransaction(
        int id, int txId, [FromBody] UpdateCompanyFolioTransactionDTO model)
    {
        var result = await _mediator.Send(new UpdateTransactionCommand(id, txId, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpDelete("{id:int}/transactions/{txId:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteTransaction(int id, int txId)
    {
        var result = await _mediator.Send(new DeleteTransactionCommand(id, txId));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
