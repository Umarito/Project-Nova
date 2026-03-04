namespace AvrangNova.Frontend.Services.Ui;

public class LoadingStateService
{
    private int _activeRequests;

    public event Action? OnChanged;

    public bool IsLoading => _activeRequests > 0;

    public void Start()
    {
        _activeRequests++;
        OnChanged?.Invoke();
    }

    public void Stop()
    {
        if (_activeRequests > 0)
        {
            _activeRequests--;
            OnChanged?.Invoke();
        }
    }
}
