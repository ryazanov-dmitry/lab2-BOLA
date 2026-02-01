using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UseCases.Accounts;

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
