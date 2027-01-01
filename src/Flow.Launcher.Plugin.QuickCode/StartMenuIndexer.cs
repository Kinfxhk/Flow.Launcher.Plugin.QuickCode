namespace Flow.Launcher.Plugin.QuickCode;

/// <summary>Enumerates .lnk and .url shortcuts from the two Start Menu "Programs" folders.</summary>
public sealed class StartMenuIndexer
{
    public IReadOnlyList<Shortcut> Enumerate()
    {
        var results = new List<Shortcut>();
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
        };

        foreach (var root in roots.Distinct(StringComparer.OrdinalIgnoreCase))
            if (Directory.Exists(root))
                EnumerateDirectory(root, results);

        return results;
    }

    private static void EnumerateDirectory(string dir, List<Shortcut> results)
    {
        try
        {
            foreach (var file in Directory.EnumerateFiles(dir))
            {
                var ext = Path.GetExtension(file);
                if (string.Equals(ext, ".lnk", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(ext, ".url", StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(new Shortcut(Path.GetFileNameWithoutExtension(file), file));
                }
            }
        }
        catch (Exception)
        {
            // Ignore unreadable folders; keep indexing the rest.
        }

        try
        {
            // Skip junctions and directory symlinks, which can point back to an ancestor.
            var options = new EnumerationOptions { AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var sub in Directory.EnumerateDirectories(dir, "*", options))
                EnumerateDirectory(sub, results);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A folder can become unreadable while advancing the iterator.
        }
    }
}
