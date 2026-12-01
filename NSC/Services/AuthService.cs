using Microsoft.JSInterop;

namespace NSC.Services
{
    public class AuthService
    {
        public string? UserId { get; private set; }
        public bool IsAuthorized => !string.IsNullOrEmpty(UserId);
        private readonly IJSRuntime js;

        public async Task Login(string email, string password)
        {
            UserId = await js.InvokeAsync<string?>("firebaseAuth.login", email, password);
        }

        public async Task CheckAuth()
        {
            UserId = await js.InvokeAsync<string?>("firebaseAuth.getCurrentUser");
        }

        public async Task Logout()
        {
            await js.InvokeVoidAsync("firebaseAuth.logout");
            UserId = null;
        }

        public AuthService(IJSRuntime js)
        {
            this.js = js;
        }
    }
}
