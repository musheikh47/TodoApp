using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoApp.Application.DTOs.Requests;
using TodoApp.Application.Interfaces;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService) => _taskService = taskService;

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null) throw new InvalidOperationException("User ID claim not found");
        return int.Parse(userIdClaim.Value);
    }

    [HttpGet]
    public async Task<IActionResult> MyTasks()
    {
        var items = await _taskService.GetByUserIdAsync(GetUserId());
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _taskService.GetByIdAsync(GetUserId(), id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TaskCreateRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title)) return BadRequest("Title required");
        var created = await _taskService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskUpdateRequestDto dto)
    {
        var ok = await _taskService.UpdateAsync(GetUserId(), id, dto);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _taskService.DeleteAsync(GetUserId(), id);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var ok = await _taskService.ToggleCompleteAsync(GetUserId(), id);
        if (!ok) return NotFound();
        return NoContent();
    }
}