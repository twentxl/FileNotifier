using System;
using System.IO;

namespace FileNotifier.Models;

public sealed class WatchItem
{
    public string Path { get; }
    public string DisplayName { get; }
    public bool IsFolder { get; }
    public DateTimeOffset AddedAt { get; }
    public DateTimeOffset? LastModifiedAt { get; set; }

    public WatchItem(string path, bool isFolder)
    {
        Path = path;
        IsFolder = isFolder;
        AddedAt = DateTimeOffset.Now;

        var name = System.IO.Path.GetFileName(
            path.TrimEnd(System.IO.Path.DirectorySeparatorChar));

        if (string.IsNullOrEmpty(name))
            name = path;

        DisplayName = isFolder
            ? $"Folder · {name}"
            : $"File · {name}";

        if (isFolder && Directory.Exists(path))
            LastModifiedAt = new DateTimeOffset(Directory.GetLastWriteTimeUtc(path));
        else if (!isFolder && File.Exists(path))
            LastModifiedAt = new DateTimeOffset(File.GetLastWriteTimeUtc(path));
    }
}