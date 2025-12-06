using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlazorApp2.Services
{
    public enum ToastLevel
    {
        Info,
        Success,
        Warning,
        Error
    }

    public class ToastService
    {
        private readonly ConcurrentDictionary<Guid, ToastMessage> _messages = new();

        public event Action? OnChange;
        public event Action<string, string, ToastLevel>? OnShow;

        public IEnumerable<ToastMessage> Messages => _messages.Values;

        public Guid Show(string title, string message, ToastLevel level = ToastLevel.Info, TimeSpan? duration = null)
        {
            var toast = new ToastMessage
            {
                Id = Guid.NewGuid(),
                Title = title,
                Message = message,
                Level = level,
                CreatedAt = DateTimeOffset.UtcNow,
                Duration = duration ?? TimeSpan.FromSeconds(4)
            };

            if (_messages.TryAdd(toast.Id, toast))
            {
                OnShow?.Invoke(title, message, level);
                NotifyStateChanged();
                _ = ScheduleRemovalAsync(toast);
            }

            return toast.Id;
        }

        public void Dismiss(Guid id)
        {
            if (_messages.TryRemove(id, out _))
            {
                NotifyStateChanged();
            }
        }

        public void Clear()
        {
            _messages.Clear();
            NotifyStateChanged();
        }

        private async Task ScheduleRemovalAsync(ToastMessage toast)
        {
            try
            {
                await Task.Delay(toast.Duration);
                Dismiss(toast.Id);
            }
            catch
            {
                // ignore
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        public class ToastMessage
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public ToastLevel Level { get; set; }
            public DateTimeOffset CreatedAt { get; set; }
            public TimeSpan Duration { get; set; }
        }
    }
}
