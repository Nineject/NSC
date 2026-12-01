using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace NSC.Services
{
    public class DbService
    {
        private readonly IJSRuntime js;
        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public DbService(IJSRuntime js)
        {
            this.js = js;
        }

        public async Task SaveAsync<T>(string collection, string docId, T data)
        {
            var json = JsonSerializer.Serialize(data, jsonOptions);
            await js.InvokeVoidAsync("firebaseDb.saveDocument", collection, docId, json);
        }

        public async Task<T?> LoadAsync<T>(string collection, string docId)
        {
            var json = await js.InvokeAsync<string?>("firebaseDb.loadDocument", collection, docId);
            if (string.IsNullOrEmpty(json)) return default;

            return JsonSerializer.Deserialize<T>(json, jsonOptions);
        }

        public async Task<string> AddAsync<T>(string collectionName, T data)
        {
            var json = JsonSerializer.Serialize(data, jsonOptions);
            return await js.InvokeAsync<string>("firebaseDb.addDocument", collectionName, json);
        }

        public async Task<List<T>> GetAllAsync<T>(string collectionName)
        {
            var json = await js.InvokeAsync<string>("firebaseDb.getCollection", collectionName);
            return string.IsNullOrEmpty(json) ? new() : (JsonSerializer.Deserialize<List<T>>(json, jsonOptions) ?? new());
        }
    }
}
