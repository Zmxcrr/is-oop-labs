using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;

public class LocalPathDriver : IPathDriver
{
    public string ConcatPaths(params string[] path)
    {
        return Path.Combine(path.Select(p => p.TrimStart('\\')).ToArray());
    }

    public FileSystemOperationResult GetRelativePath(string path1, string path2)
    {
        string basePath;
        string derrivedPath;

        if (path1.Length < path2.Length)
        {
            basePath = path1;
            derrivedPath = path2;
        }
        else
        {
            basePath = path2;
            derrivedPath = path1;
        }

        if (!derrivedPath[..basePath.Length].Equals(basePath, StringComparison.OrdinalIgnoreCase))
            return new FileSystemOperationResult.Fail("Not accessible path");

        return new FileSystemOperationResult.Success<string>(derrivedPath[basePath.Length..]);
    }

    public FileSystemOperationResult GetFileDirectory(string path)
    {
        string? fileName;
        try
        {
            fileName = Path.GetFileName(path);
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }

        string parentPath = path.Remove(path.Length - fileName.Length);
        return new FileSystemOperationResult.Success<string>(parentPath);
    }

    public FileSystemOperationResult IsFile(string path)
    {
        try
        {
            return new FileSystemOperationResult.Success<bool>(File.GetAttributes(path).HasFlag(FileAttributes.Normal));
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult IsDirectory(string path)
    {
        try
        {
            return new FileSystemOperationResult.Success<bool>(File.GetAttributes(path).HasFlag(FileAttributes.Directory));
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult IsPathExists(string path)
        => new FileSystemOperationResult.Success<bool>(Path.Exists(path));

    public FileSystemOperationResult IsPathAbsolute(string path)
    {
        try
        {
            bool rooted = Path.IsPathRooted(path);
            return new FileSystemOperationResult.Success<bool>(rooted);
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult IsDerivedFromBasePath(string path, string basePath)
    {
        return path[..basePath.Length].Equals(basePath, StringComparison.Ordinal)
            ? new FileSystemOperationResult.Success<bool>(true)
            : new FileSystemOperationResult.Success<bool>(false);
    }
}