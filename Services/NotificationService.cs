namespace NSC.Services
{
    public class NotificationService
    {
        public string? Message { get; private set; }
        public bool IsError { get; private set; }
        public event Action? OnChange;

        public void ShowError(string mes)
        {
            Message = mes;
            IsError = true;
            OnChange?.Invoke();
        }

        public void ShowSuccess(string mes)
        {
            Message = mes;
            IsError = false;
            OnChange?.Invoke();
        }

        public void Hide()
        {
            Message = null;
            IsError = false;
            OnChange?.Invoke();
        }
    }
}
