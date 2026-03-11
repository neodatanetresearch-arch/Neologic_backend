namespace NeologicApi.Services;

public interface IGlobalSettingService
{
    Task<bool> IsTradingPausedAsync();
    Task SetTradingPausedAsync(bool paused);
}
