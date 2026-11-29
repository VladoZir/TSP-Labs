
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public sealed class OrdersController(
    IOrderRepository orderRepository,
    IOrderService orderService,
    IAuthorizationService authorizationService)
    : ControllerBase
{

    // TODO: osigurati da samo administrator može vidjeti sve narudzbe.
    // TODO: osigurati da autentificirani korisnik može vidjeti samo vlastite narudzbe.
    [HttpGet]
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll(CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out var userId))
            return Unauthorized();

        var result = await orderService.GetAllAsync(userId, User.IsInRole("Admin"), ct);
        return Ok(result);
    }

    // TODO: osigurati da autentificirani korisnik vidi samo svoju narudzbu.
    // TODO osigurati da samo administrator može vidjeti svaku narudzbu.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken ct)
    {
        // 1. Dohvat resursa.
        var order = await orderRepository.GetByIdAsync(id, ct);

        if (order is null)
            return NotFound();

        // 2. TODO: unutar Autorizacijske politike osigurati provjeru prava pristupa resursu
        var authorizationResult = await authorizationService.AuthorizeAsync(User, order, "OrderOwner");
        if (!authorizationResult.Succeeded)
        {
            // TODO: osigurati odgovarajuci Error Status Response umjesto OK.
            return NotFound();
        }

        // 3. Tek nakon autorizacije vraćamo podatke.
        var response = new OrderResponse(order.Id, order.Description, order.Total, order.CreatedAt);
        return Ok(response);
    }
}
