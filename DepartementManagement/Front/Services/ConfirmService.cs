using System.Threading.Tasks;

namespace BlazorApp2.Services
{
    public class ConfirmService
    {
        private TaskCompletionSource<bool>? _tcs;

        public event Func<string, string, Task>? OnShow; // title, message

        public async Task<bool> Confirm(string title, string message)
        {
            _tcs = new TaskCompletionSource<bool>();
            if (OnShow != null)
            {
                await OnShow.Invoke(title, message);
            }
            return await _tcs.Task;
        }

        public void NotifyResult(bool result)
        {
            _tcs?.TrySetResult(result);
        }
    }
}
