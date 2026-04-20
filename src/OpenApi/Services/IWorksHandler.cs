using OpenAlex.Model;

namespace OpenAlex.Services;

public interface IWorksHandler
{
    Task HandleAsync(WorksPage worksPage, CancellationToken cancellationToken);
}