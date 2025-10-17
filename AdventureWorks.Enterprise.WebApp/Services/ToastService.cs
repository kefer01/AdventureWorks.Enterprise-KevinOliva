using System.Collections.Concurrent;

namespace AdventureWorks.Enterprise.WebApp.Services;

public enum ToastLevel { Info, Success, Warning, Error }

public record ToastMessage(Guid Id, ToastLevel Level, string Title, string Message, DateTime CreatedUtc, int DurationMs);

public interface IToastService
{
    event Action? OnChanged;
    IReadOnlyCollection<ToastMessage> Messages { get; }
    void Show(ToastLevel level,string title,string message,int durationMs=5000);
    void Info(string message,string title="Info",int durationMs=4000)=>Show(ToastLevel.Info,title,message,durationMs);
    void Success(string message,string title="Éxito",int durationMs=4000)=>Show(ToastLevel.Success,title,message,durationMs);
    void Warning(string message,string title="Atención",int durationMs=5000)=>Show(ToastLevel.Warning,title,message,durationMs);
    void Error(string message,string title="Error",int durationMs=8000)=>Show(ToastLevel.Error,title,message,durationMs);
}

public class ToastService : IToastService, IDisposable
{
    private readonly ConcurrentDictionary<Guid,ToastMessage> _messages = new();
    private readonly Timer _timer;
    private bool _disposing;

    public ToastService(){ _timer=new Timer(_=>Cleanup(),null,2000,2000);}    
    public event Action? OnChanged;
    public IReadOnlyCollection<ToastMessage> Messages => _messages.Values.OrderBy(m=>m.CreatedUtc).ToList();

    public void Show(ToastLevel level,string title,string message,int durationMs=5000)
    {
        var msg=new ToastMessage(Guid.NewGuid(),level,title,message,DateTime.UtcNow,durationMs);
        _messages[msg.Id]=msg; SafeNotify();
    }

    private void Cleanup()
    {
        if(_disposing) return;
        var now=DateTime.UtcNow;
        foreach(var kv in _messages.ToArray())
        {
            if((now-kv.Value.CreatedUtc).TotalMilliseconds>kv.Value.DurationMs)
                _messages.TryRemove(kv.Key,out _);
        }
        SafeNotify();
    }

    private void SafeNotify()
    {
        try { OnChanged?.Invoke(); } catch { /* swallow cross-thread listeners */ }
    }

    public void Dispose()
    {
        _disposing=true;
        _timer.Dispose();
        _messages.Clear();
    }
}
