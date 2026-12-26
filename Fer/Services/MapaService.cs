namespace Fer.Services;

public sealed class MapaService(HttpClient http) {
    const string dataUrl = "m500.zip";

    private Task<Mapa> loadTask;
    private Mapa cachedMapa;

    public Task<Mapa> GetMapa() {
        if (cachedMapa is not null)
            return Task.FromResult(cachedMapa);

        // если загрузка уже идет (например, два компонента запросили карту одновременно) — возвращаем ту же самую задачу, чтобы не качать файл дважды
        return loadTask ??= LoadInternalAsync();
    }

    private async Task<Mapa> LoadInternalAsync() {
        try {
            var bytes = await http.GetByteArrayAsync(dataUrl);
            using var memoryStream = new MemoryStream(bytes);
            cachedMapa = Saver.Load(memoryStream);
            return cachedMapa;
        }
        catch {
            // cбрасываем задачу при сетевой ошибке, чтобы при следующей попытке можно было повторить загрузку
            loadTask = null;
            throw;
        }
    }
}
