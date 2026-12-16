using System.Text;
using System.Text.Json;

namespace Core.Save;

/// <param name="Data">Null if there is no usable save, meaning a new game.</param>
/// <param name="Error">Why an existing save couldn't be used.</param>
/// <param name="BackupPath">Where the unusable file was moved to.</param>
public sealed record LoadResult(SaveData? Data, string? Error = null, string? BackupPath = null);

/// <summary>Reads and writes the single save file.</summary>
public sealed class SaveStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _path;
    private readonly string _tempPath;

    public SaveStore(string path)
    {
        _path = path;
        _tempPath = path + ".tmp";
    }

    /// <summary>
    /// Writes to a temporary file, forces it to disk, then swaps it in, so the save on disk is
    /// always either the old one or the new one.
    /// </summary>
    public void Write(SaveData data)
    {
        string? folder = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

        byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data, Options));
        using (var file = new FileStream(_tempPath, FileMode.Create, FileAccess.Write))
        {
            file.Write(bytes);
            file.Flush(flushToDisk: true);
        }

        File.Move(_tempPath, _path, overwrite: true);
    }

    /// <summary>
    /// An unusable save is renamed to a backup. Throws only if that rename fails, in which case
    /// the caller must not write over the file.
    /// </summary>
    public LoadResult Load()
    {
        if (!File.Exists(_path)) return new LoadResult(null);

        try
        {
            SaveData data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(_path), Options)
                            ?? throw new InvalidDataException("The file holds no data.");
            Validate(data);
            return new LoadResult(data);
        }
        catch (Exception e) when (e is JsonException or InvalidDataException
                                      or IOException or UnauthorizedAccessException)
        {
            string backup = BackupPath();
            File.Move(_path, backup);
            return new LoadResult(null, e.Message, backup);
        }
    }

    private static void Validate(SaveData data)
    {
        if (data.Version != SaveData.CurrentVersion)
            throw new InvalidDataException($"Unsupported save version {data.Version}.");

        if (data.Player == null || data.Hotbar == null || data.Backpack == null
            || data.DiscoveredItems == null || data.KnownRecipes == null || data.Chests == null
            || data.BrokenObjects == null || data.LooseItems == null
            || data.Chests.Values.Any(slots => slots == null)
            || data.LooseItems.Any(item => item == null))
            throw new InvalidDataException("The save is missing data.");
    }

    private string BackupPath()
    {
        string stem = Path.Combine(Path.GetDirectoryName(_path) ?? "",
            $"{Path.GetFileNameWithoutExtension(_path)}.bad-{DateTime.Now:yyyyMMdd-HHmmss}");
        string extension = Path.GetExtension(_path);

        string backup = stem + extension;
        for (int i = 2; File.Exists(backup); i++) backup = $"{stem}-{i}{extension}";
        return backup;
    }
}
