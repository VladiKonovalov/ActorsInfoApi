using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ActorIAPI.Models;
using ActorIAPI.Models.DTOs;
using ActorIAPI.Services;
using System.ComponentModel.DataAnnotations;

namespace ActorIAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ActorsController : ControllerBase
    {
        private readonly IActorService _actorService;
        private readonly ILogger<ActorsController> _logger;

        public ActorsController(IActorService actorService, ILogger<ActorsController> logger)
        {
            _actorService = actorService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves list of actors with filtering and pagination
        /// </summary>
        /// <param name="name">Filter by name (partial match)</param>
        /// <param name="rankMin">Minimum rank filter</param>
        /// <param name="rankMax">Maximum rank filter</param>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10)</param>
        /// <returns>List of actor summaries</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ActorSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<ActorSummaryDto>>> GetActors(
            [FromQuery] string? name = null,
            [FromQuery] int? rankMin = null,
            [FromQuery] int? rankMax = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var query = new ActorsQueryDto
                {
                    Name = name,
                    RankMin = rankMin,
                    RankMax = rankMax,
                    Page = page,
                    PageSize = pageSize
                };

                var actors = await _actorService.GetActorsAsync(query);
                return Ok(actors);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid query parameters");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving actors");
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Retrieves actor details by ID
        /// </summary>
        /// <param name="id">Actor ID</param>
        /// <returns>Actor details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Actor), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Actor>> GetActor(int id)
        {
            try
            {
                var actor = await _actorService.GetActorByIdAsync(id);
                
                if (actor == null)
                {
                    return NotFound(new { error = $"Actor with ID {id} not found." });
                }

                return Ok(actor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving actor {ActorId}", id);
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Creates a new actor
        /// </summary>
        /// <param name="dto">Actor creation data</param>
        /// <returns>Created actor summary</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ActorSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ActorSummaryDto>> CreateActor([FromBody] CreateActorDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var actor = await _actorService.CreateActorAsync(dto);
                return Ok(actor);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Duplicate rank validation failed");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating actor");
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Updates an existing actor
        /// </summary>
        /// <param name="id">Actor ID</param>
        /// <param name="dto">Actor update data</param>
        /// <returns>Updated actor</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Actor), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Actor>> UpdateActor(int id, [FromBody] UpdateActorDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var actor = await _actorService.UpdateActorAsync(id, dto);
                
                if (actor == null)
                {
                    return NotFound(new { error = $"Actor with ID {id} not found." });
                }

                return Ok(actor);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Duplicate rank validation failed for actor {ActorId}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating actor {ActorId}", id);
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Deletes an actor by ID
        /// </summary>
        /// <param name="id">Actor ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteActor(int id)
        {
            try
            {
                var deleted = await _actorService.DeleteActorAsync(id);
                
                if (!deleted)
                {
                    return NotFound(new { error = $"Actor with ID {id} not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting actor {ActorId}", id);
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }

        /// <summary>
        /// Scrapes actors from a provider URL and adds them to the database
        /// </summary>
        /// <param name="provider">Provider name (e.g., IMDb, Rotten Tomatoes)</param>
        /// <param name="url">URL to scrape</param>
        /// <returns>List of added actors</returns>
        [HttpPost("scrape")]
        [ProducesResponseType(typeof(IEnumerable<Actor>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<Actor>>> ScrapeActors(
            [FromQuery, Required] string provider,
            [FromQuery, Required] string url)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var actors = await _actorService.ScrapeAndAddActorsAsync(provider, url);
                return Ok(actors);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid provider or URL");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scraping actors from {Provider}", provider);
                return StatusCode(500, new { error = "An internal server error occurred." });
            }
        }
    }
}

