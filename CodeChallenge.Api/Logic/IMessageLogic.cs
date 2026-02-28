using CodeChallenge.Api.Models;

namespace CodeChallenge.Api.Logic;


public class MessageLogic : IMessageLogic
{
    private readonly IMessageRepository _repository;

    public MessageLogic(IMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<LogicResult<IEnumerable<Message>>> GetAllAsync(Guid organizationId)
    {
        var messages = await _repository.GetAllAsync(organizationId);
        return LogicResult<IEnumerable<Message>>.Ok(messages);
    }

    public async Task<LogicResult<Message>> GetByIdAsync(Guid organizationId, Guid id)
    {
        var message = await _repository.GetByIdAsync(organizationId, id);

        if (message == null)
            return LogicResult<Message>.Fail("Message not found");

        return LogicResult<Message>.Ok(message);
    }

    public async Task<LogicResult<Message>> CreateAsync(Guid organizationId, string title, string content)
    {
        // Validation rules
        if (string.IsNullOrWhiteSpace(title))
            return LogicResult<Message>.Fail("Title is required");

        if (title.Length < 3 || title.Length > 200)
            return LogicResult<Message>.Fail("Title must be between 3 and 200 characters");

        if (content.Length < 10 || content.Length > 1000)
            return LogicResult<Message>.Fail("Content must be between 10 and 1000 characters");

        var existingMessages = await _repository.GetAllAsync(organizationId);

        if (existingMessages.Any(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
            return LogicResult<Message>.Fail("Title must be unique per organization");

        var message = new Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            Title = title.Trim(),
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var created = await _repository.CreateAsync(message);

        return LogicResult<Message>.Ok(created);
    }

    public async Task<LogicResult<Message>> UpdateAsync(Guid organizationId, Guid id, string title, string content)
    {
        var message = await _repository.GetByIdAsync(organizationId, id);

        if (message == null)
            return LogicResult<Message>.Fail("Message not found");

        if (!message.IsActive)
            return LogicResult<Message>.Fail("Cannot update inactive message");

        if (title.Length < 3 || title.Length > 200)
            return LogicResult<Message>.Fail("Title must be between 3 and 200 characters");

        if (content.Length < 10 || content.Length > 1000)
            return LogicResult<Message>.Fail("Content must be between 10 and 1000 characters");

        var existingMessages = await _repository.GetAllAsync(organizationId);

        if (existingMessages.Any(m => m.Id != id &&
            m.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
            return LogicResult<Message>.Fail("Title must be unique per organization");

        message.Title = title.Trim();
        message.Content = content.Trim();
        message.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(message);

        return LogicResult<Message>.Ok(message);
    }

    public async Task<LogicResult<bool>> DeleteAsync(Guid organizationId, Guid id)
    {
        var message = await _repository.GetByIdAsync(organizationId, id);

        if (message == null)
            return LogicResult<bool>.Fail("Message not found");

        if (!message.IsActive)
            return LogicResult<bool>.Fail("Message already inactive");

        message.IsActive = false;
        message.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(message);

        return LogicResult<bool>.Ok(true);
    }
}