namespace AvrangNova.Frontend.Services.Ui;

public record ToastMessage(string Text, bool IsError = false);

public class ToastService
{
    public event Action<ToastMessage>? OnShow;

    public void ShowSuccess(string text) => OnShow?.Invoke(new ToastMessage(text));

    public void ShowError(string text) => OnShow?.Invoke(new ToastMessage(text, true));
}
