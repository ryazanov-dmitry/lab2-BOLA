using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UseCases.Secrets;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class SecretsController : ControllerBase
{
    private readonly GetSecretDataUseCase _getSecretDataUseCase;

    public SecretsController(GetSecretDataUseCase getSecretDataUseCase)
    {
        _getSecretDataUseCase = getSecretDataUseCase;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        // We might want to simulate getting the current user ID for context, 
        // effectively demonstrating we HAVE it but ignore it in the UseCase.
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 
        // or JwtRegisteredClaimNames.Sub depending on how we issue tokens.
        
        var request = new GetSecretDataRequest(id);
        var result = await _getSecretDataUseCase.Invoke(request);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
