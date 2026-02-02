using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UseCases.DAL;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TransactionController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TransactionController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        var subClaim = User.FindFirst("sub") ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        var userId = int.Parse(subClaim?.Value ?? "0");

        // Secure List: Only return transactions for the current user's accounts
        var transactions = await _dbContext.Transactions
            .Join(_dbContext.Accounts, 
                t => t.AccountId, 
                a => a.Id, 
                (t, a) => new { t, a })
            .Where(x => x.a.UserId == userId)
            .Select(x => x.t)
            .ToListAsync();

        return Ok(transactions);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> Get(int id)
    {
        // Vulnerable: Direct access by ID, no ownership check!
        var transaction = await _dbContext.Transactions.FindAsync(id);

        if (transaction == null)
        {
            return NotFound();
        }

        return Ok(transaction);
    }
}
