using Microsoft.AspNetCore.Mvc;
using User.Application.Dtos;
using User.Application.User;

namespace User.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffUsersController : ControllerBase
{
    private readonly IStaffUserService _staffUserService;

    public StaffUsersController(IStaffUserService staffUserService)
    {
        _staffUserService = staffUserService;
    }

    /// <summary>
    /// Get all staff users
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StaffUserDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        var staffUsers = await _staffUserService.GetAllAsync(cancellationToken);
        return Ok(staffUsers);
    }

    /// <summary>
    /// Get staff user by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StaffUserDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var staffUser = await _staffUserService.GetByIdAsync(id, cancellationToken);
        
        if (staffUser == null)
            return NotFound($"Staff user with ID {id} not found.");

        return Ok(staffUser);
    }

    /// <summary>
    /// Get staff user by User ID
    /// </summary>
    [HttpGet("by-user-id/{userId}")]
    public async Task<ActionResult<StaffUserDto>> GetByUserId(string userId, CancellationToken cancellationToken = default)
    {
        var staffUser = await _staffUserService.GetByUserIdAsync(userId, cancellationToken);
        
        if (staffUser == null)
            return NotFound($"Staff user with User ID {userId} not found.");

        return Ok(staffUser);
    }

    /// <summary>
    /// Create a new staff user
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StaffUserDto>> Create([FromBody] CreateStaffUserDto createDto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if user already exists
            if (await _staffUserService.ExistsByUserIdAsync(createDto.UserId, cancellationToken))
            {
                return BadRequest($"Staff user with User ID {createDto.UserId} already exists.");
            }

            var createdStaffUser = await _staffUserService.CreateAsync(createDto, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetById), 
                new { id = createdStaffUser.Id }, 
                createdStaffUser);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the staff user: {ex.Message}");
        }
    }

    /// <summary>
    /// Update an existing staff user
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<StaffUserDto>> Update(Guid id, [FromBody] CreateStaffUserDto updateDto, CancellationToken cancellationToken = default)
    {
        try
        {
            var updatedStaffUser = await _staffUserService.UpdateAsync(id, updateDto, cancellationToken);
            return Ok(updatedStaffUser);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while updating the staff user: {ex.Message}");
        }
    }

    /// <summary>
    /// Delete a staff user
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _staffUserService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while deleting the staff user: {ex.Message}");
        }
    }

    /// <summary>
    /// Check if staff user exists
    /// </summary>
    [HttpGet("{id:guid}/exists")]
    public async Task<ActionResult<bool>> Exists(Guid id, CancellationToken cancellationToken = default)
    {
        var exists = await _staffUserService.ExistsAsync(id, cancellationToken);
        return Ok(exists);
    }

    /// <summary>
    /// Check if staff user exists by User ID
    /// </summary>
    [HttpGet("by-user-id/{userId}/exists")]
    public async Task<ActionResult<bool>> ExistsByUserId(string userId, CancellationToken cancellationToken = default)
    {
        var exists = await _staffUserService.ExistsByUserIdAsync(userId, cancellationToken);
        return Ok(exists);
    }
}


