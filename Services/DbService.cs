using System.Text.Json;
using Microsoft.JSInterop;

namespace NSC.Services
{
    public class DbService
    {
        private readonly IJSRuntime js;
        public DbService(IJSRuntime js)
        {
            this.js = js;
        }
        public async Task SaveAsync<T>(string collection, string docId, T data)
        {
            var json = JsonSerializer.Serialize(data);
            await js.InvokeVoidAsync("firebaseDb.saveDocument", collection, docId, json);
        }

        public async Task<T?> LoadAsync<T>(string collection, string docId)
        {
            var json = await js.InvokeAsync<string?>("firebaseDb.loadDocument", collection, docId);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}
