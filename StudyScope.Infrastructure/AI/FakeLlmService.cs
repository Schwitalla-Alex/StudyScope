using StudyScope.Core.Interfaces;
using StudyScope.Core.Models;

namespace StudyScope.Infrastructure.AI;

public class FakeLlmService : ILlmService
{
    public Task<bool> ValidateConnectionAsync(AiConfig? config = null)
    {
        return Task.FromResult(true);
    }

    // Gleiche Weiche wie der Dispatcher: Art nur aus dem Request
    public Task<string> AskAsync(LlmRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(FakeAiRouter.Answer(request));
}
