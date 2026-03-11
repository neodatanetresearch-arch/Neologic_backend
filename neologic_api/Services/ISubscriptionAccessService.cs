namespace NeologicApi.Services;

public interface ISubscriptionAccessService
{
    Task<bool> CanAccessAsync(int userId);
}
