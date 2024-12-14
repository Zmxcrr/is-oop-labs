using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;

public class LocalDirectoryDriver : IDirectoryDriver
{
    public FileSystemOperationResult GetDirectoryItems(string path)
    {
        IEnumerable<FileSystemInfo> files;
        try
        {
             files = new DirectoryInfo(path).EnumerateFileSystemInfos();
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }

        var result = new List<FileSystemItem>();
        foreach (FileSystemInfo file in files)
        {
            switch (file)
            {
                case DirectoryInfo dir:
                    result.Add(new FileSystemItem(dir.Name, dir.FullName, true));
                    break;
                case FileInfo f:
                    result.Add(new FileSystemItem(f.Name, f.FullName, false));
                    break;
            }
        }

        return new FileSystemOperationResult.Success<IEnumerable<FileSystemItem>>(result);
    }

    public FileSystemOperationResult ReadDataFromFile(string path)
    {
        if (!File.Exists(path))
        {
            return new FileSystemOperationResult.Fail($"File not found: {path}");
        }

        try
        {
            using var reader = new StreamReader(path);
            string data = reader.ReadToEnd();
            return new FileSystemOperationResult.Success<string>(data);
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult FileMove(string sourcePath, string destinationPath)
    {
        if (!File.Exists(sourcePath))
        {
            return new FileSystemOperationResult.Fail($"Source file not found: {sourcePath}");
        }

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            return new FileSystemOperationResult.Fail("Destination path cannot be empty");
        }

        try
        {
            string name = new FileInfo(sourcePath).Name;
            string? fullDestinationPath = Path.GetFullPath(sourcePath);

            File.Delete(fullDestinationPath + name);
            File.Move(sourcePath, destinationPath + name);
            return new FileSystemOperationResult.Success();
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult FileCopy(string sourcePath, string destinationPath)
    {
        if (!File.Exists(sourcePath))
        {
            return new FileSystemOperationResult.Fail($"Source file not found: {sourcePath}");
        }

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            return new FileSystemOperationResult.Fail("Destination path cannot be empty");
        }

        try
        {
            string name = new FileInfo(sourcePath).Name;
            string? fullDestinationPath = Path.GetFullPath(sourcePath);

            File.Delete(fullDestinationPath + name);
            File.Copy(sourcePath, destinationPath + name);
            return new FileSystemOperationResult.Success();
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult FileDelete(string path)
    {
        if (!File.Exists(path))
        {
            return new FileSystemOperationResult.Fail($"File not found: {path}");
        }

        try
        {
            string fullPath = Path.GetFullPath(path);
            File.Delete(fullPath);
            return new FileSystemOperationResult.Success();
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }

    public FileSystemOperationResult FileRename(string path, string name)
    {
        if (!File.Exists(path))
        {
            return new FileSystemOperationResult.Fail($"File not found: {path}");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return new FileSystemOperationResult.Fail("New name cannot be empty");
        }

        try
        {
            string oldName = Path.GetFileName(path);
            string directoryPath = path[..^oldName.Length];

            File.Move(path,  directoryPath + name);
            return new FileSystemOperationResult.Success();
        }
        catch (Exception e)
        {
            return new FileSystemOperationResult.Fail(e.Message);
        }
    }
}