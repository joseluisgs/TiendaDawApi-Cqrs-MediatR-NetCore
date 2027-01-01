using Microsoft.JSInterop;
using System.Text.Json;

namespace ClientBlazor.Cliente.Services.Storage;

/// <inheritdoc cref="ILocalStorageService" />
public class LocalStorageService(IJSRuntime jsRuntime) : ILocalStorageService {
    /// <inheritdoc cref="ILocalStorageService.SetItemAsync{T}(string, T)" />
    public async Task SetItemAsync<T>(string key, T value) {
        var json = JsonSerializer.Serialize(value);
        // BL0016: la interop JS puede fallar (almacenamiento deshabilitado,
        // cuota llena, contexto privado) — mejor degradar en silencio que
        // tumbar la página; el propio GetItemAsync ya trataba sus fallos.
        try {
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", key, json);
        } catch (Exception ex) {
            Console.WriteLine($"[LocalStorage] No se pudo guardar {key}: {ex.Message}");
        }
    }

    /// <inheritdoc cref="ILocalStorageService.GetItemAsync{T}(string)" />
    public async Task<T?> GetItemAsync<T>(string key) {
        string? json;
        try {
            json = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", key);
        } catch (Exception ex) {
            Console.WriteLine($"[LocalStorage] No se pudo leer {key}: {ex.Message}");
            return default;
        }

        if (string.IsNullOrEmpty(json)) return default;

        try {
            return JsonSerializer.Deserialize<T>(json);
        } catch {
            return default;
        }
    }

    /// <inheritdoc cref="ILocalStorageService.RemoveItemAsync(string)" />
    public async Task RemoveItemAsync(string key) {
        try {
            await jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
        } catch (Exception ex) {
            Console.WriteLine($"[LocalStorage] No se pudo eliminar {key}: {ex.Message}");
        }
    }

    /// <inheritdoc cref="ILocalStorageService.ClearAsync" />
    public async Task ClearAsync() {
        try {
            await jsRuntime.InvokeVoidAsync("localStorage.clear");
        } catch (Exception ex) {
            Console.WriteLine($"[LocalStorage] No se pudo vaciar el almacén: {ex.Message}");
        }
    }
}
