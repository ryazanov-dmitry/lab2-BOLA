using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UseCases.Accounts;
using UseCases.DAL;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : ControllerBase
{
    private readonly CreateAccountUseCase _createAccountUseCase;
    private readonly GetAccountUseCase _getAccountUseCase;

    public AccountController(CreateAccountUseCase createAccountUseCase, GetAccountUseCase getAccountUseCase)
    {
        _createAccountUseCase = createAccountUseCase;
        _getAccountUseCase = getAccountUseCase;
    }

    [HttpGet("v2/{id}")]
    [Authorize]
    public async Task<IActionResult> GetV2(int id, [FromServices] GetAccountV2UseCase getAccountV2UseCase)
    {
        var subClaim = User.FindFirst("sub") ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        var userId = int.Parse(subClaim?.Value ?? "0");
        var result = await getAccountV2UseCase.Invoke(new GetAccountRequest(id), userId);
        
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous] // Allow registration without token
    public async Task<IActionResult> Create([FromBody] CreateAccountRequest request)
    {
        var result = await _createAccountUseCase.Invoke(request);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize] // Require token
    public async Task<IActionResult> Get(int id)
    {
        var result = await _getAccountUseCase.Invoke(new GetAccountRequest(id));
        
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

}
