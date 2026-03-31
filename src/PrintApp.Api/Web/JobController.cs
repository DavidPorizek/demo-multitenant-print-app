using Microsoft.AspNetCore.Mvc;
using PrintApp.Api.Domain;
using PrintApp.Api.Service;
using PrintApp.Api.Web.Dto;
using PrintApp.Api.Web.Error;

namespace PrintApp.Api.Web;

[ApiController]
[Route("api/jobs")]
public sealed class JobController(JobService jobService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(JobResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<JobResponse>> Create([FromBody] CreateJobRequest request, CancellationToken cancellationToken)
    {
        var job = await jobService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<JobResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<JobResponse>>> List(
        [FromQuery] JobStatus? status,
        [FromQuery] long? userId,
        [FromQuery] long? printerId,
        [FromQuery] int page = 0,
        [FromQuery] int size = 20,
        CancellationToken cancellationToken = default)
    {
        var jobs = await jobService.ListAsync(status, userId, printerId, page, size, cancellationToken);
        return Ok(jobs);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(JobResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobResponse>> GetById(long id, CancellationToken cancellationToken)
    {
        var job = await jobService.GetByIdAsync(id, cancellationToken);
        return Ok(job);
    }
}
