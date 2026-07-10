namespace Olique.Esportes.Presentation.Components.Pages.Shared
{
    public class NotificationService
    {
        public event Action<NotificationMessage>? OnNotify;

        public void Success(string message)
        {
            Show("Sucesso", message, NotificationType.Success);
        }

        public void Error(string message)
        {
            Show("Erro", message, NotificationType.Error);
        }

        public void Warning(string message)
        {
            Show("Aviso", message, NotificationType.Warning);
        }

        public void Info(string message)
        {
            Show("Informação", message, NotificationType.Info);
        }

        private void Show(string title,
                          string message,
                          NotificationType type)
        {
            OnNotify?.Invoke(new NotificationMessage
            {
                Title = title,
                Message = message,
                Type = type
            });
        }
    }
}
