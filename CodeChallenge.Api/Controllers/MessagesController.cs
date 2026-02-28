using CodeChallenge.Api.Models;
using CodeChallenge.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CodeChallenge.Api.Controllers;

[ApiController]
[Route("api/v1/organizations/{organizationId}/messages")]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _repository;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageRepository repository, ILogger<MessagesController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Message>>> GetAll(Guid organizationId)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        var messages = await _repository.GetAllAsync(organizationId);
        return Ok(messages);

        
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById(Guid organizationId, Guid id)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        var message = await _repository.GetByIdAsync(organizationId, id);
        var result = await _logic.GetByIdAsync(organizationId, id);

        if (message == null)
            return NotFound(new { message = "Message not found" });

        if (!result.Success)
            return NotFound(new { message = result.Error });

        return Ok(result.Data);

    }

    [HttpPost]
    public async Task<ActionResult<Message>> Create(Guid organizationId, [FromBody] CreateMessageRequest request)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        
        var created = await _repository.CreateAsync(message);

        var result = await _logic.CreateAsync(organizationId, request.Title, request.Content);

        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { message = "Text cannot be empty" });

        var message = new Message
        {
            OrganizationId = organizationId,
            Text = request.Text.Trim()
        };


        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return CreatedAtAction(nameof(GetById),
            new { organizationId, id = result.Data!.Id },
            result.Data);


    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid organizationId, Guid id, [FromBody] UpdateMessageRequest request)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        var existing = await _repository.GetByIdAsync(organizationId, id);

        if (existing == null)
            return NotFound(new { message = "Message not found" });

        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { message = "Text cannot be empty" });

        existing.Text = request.Text.Trim();

        await _repository.UpdateAsync(existing);

        return NoContent();

    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid organizationId, Guid id)
    {
        // TODO: Implement
        // throw new NotImplementedException();
        var existing = await _repository.GetByIdAsync(organizationId, id);

        if (existing == null)
            return NotFound(new { message = "Message not found" });

        await _repository.DeleteAsync(organizationId, id);

        return NoContent();

    }
}

