using MarathonTracker.API.Data;
using MarathonTracker.API.Entities;
using MarathonTracker.API.Services;
using MarathonTracker.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarathonTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RunnersController : ControllerBase
{
    private readonly MarathonDbContext _context;
    private readonly RedisService _redisService;

    public RunnersController(MarathonDbContext context, RedisService redisService)
    {
        _context = context;
        _redisService = redisService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Runner>>> GetRunners()
    {
        return await _context.Runners.ToListAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Runner>> GetRunner(Guid id)
    {
        var runner = await _context.Runners.FindAsync(id);
        if (runner == null) return NotFound($"Corredor con ID {id} no encontrado");
        return runner;
    }

    [HttpPost]
    public async Task<ActionResult<Runner>> CreateRunner(Runner runner)
    {
        _context.Runners.Add(runner);
        await _context.SaveChangesAsync();

        // Actualizar caché de detalle en Redis
        await _redisService.SetRunnerDetailAsync(runner.Id.ToString(), new RunnerDetailDto
        {
            Id = runner.Id,
            BibNumber = runner.BibNumber,
            FullName = runner.FullName,
            Category = runner.Category,
            CountryCode = runner.CountryCode,
            Status = runner.Status
        });

        return CreatedAtAction(nameof(GetRunner), new { id = runner.Id }, runner);
    }
}
