namespace WhatsappCloudApp.Client.Pages.Conversation
{
    
        public class SharedStateService
        {
            public bool ShowContactList { get; private set; } = true;
            public bool ShowContactDetail { get; private set; } = false;

            public event Action OnChange;

            private void NotifyStateChanged() => OnChange?.Invoke();

            public void ToggleContactList()
            {
                ShowContactList = !ShowContactList;
                NotifyStateChanged();
            }

            public void ToggleContactDetail()
            {
                ShowContactDetail = !ShowContactDetail;
                NotifyStateChanged();
            }
        }
    
}
