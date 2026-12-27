namespace Fer.Common;

public sealed class Loader(HttpClient httpClient) {
    const string dataUrl = "m500.zip";

    Task<Mapa> loadTask;
    Mapa cachedMapa;

    public Task<Mapa> GetMapa() {
        if (cachedMapa is not null)
            return Task.FromResult(cachedMapa);

        // если загрузка уже идет (например, два компонента запросили карту одновременно) — возвращаем ту же самую задачу, чтобы не качать файл дважды
        return loadTask ??= LoadInternalAsync();
    }

    async Task<Mapa> LoadInternalAsync() {
        try {
            var bytes = await httpClient.GetByteArrayAsync(dataUrl);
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

    public async Task<SKBitmap> GetBitmap(string path) {
        byte[] bytes = await httpClient.GetByteArrayAsync(path);
        return SKBitmap.Decode(bytes);
    }
}

