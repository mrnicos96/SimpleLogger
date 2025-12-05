using System.Diagnostics;
using System.Text;

namespace SimpleLogger;

public class FileLogger : SimpleLogger
{
    private readonly string _filePath;
    private readonly object _lockObject = new();
    private readonly long _maxFileSize;
    private readonly int _maxBackupFiles;

    public FileLogger(
        string loggerName,
        string filePath,
        LogLevel minimumLevel = LogLevel.Info,
        long maxFileSize = 10 * 1024 * 1024, // 10 MB
        int maxBackupFiles = 5)
        : base(loggerName, minimumLevel)
    {
        _filePath = filePath;
        _maxFileSize = maxFileSize;
        _maxBackupFiles = maxBackupFiles;
        InitializeLogFile();
    }

    private void InitializeLogFile()
    {
        try
        {
            string directory = Path.GetDirectoryName(_filePath)!;
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        catch (Exception ex)
        {
            // Не можем использовать логгер для логирования ошибки логгера
            Debug.WriteLine($"Failed to initialize log file: {ex.Message}");
        }
    }

    protected override void WriteLogEntry(LogEntry entry)
    {
        lock (_lockObject)
        {
            try
            {
                CheckFileSizeAndRotate();

                using (var writer = new StreamWriter(_filePath, true, Encoding.UTF8))
                {
                    writer.WriteLine(FormatLogEntry(entry));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to write log: {ex.Message}");
            }
        }
    }

    private void CheckFileSizeAndRotate()
    {
        if (!File.Exists(_filePath)) return;

        var fileInfo = new FileInfo(_filePath);
        if (fileInfo.Length < _maxFileSize) return;

        RotateLogFiles();
    }

    private void RotateLogFiles()
    {
        // Удаляем самый старый бэкап, если достигли максимума
        var lastBackupPath = $"{_filePath}.{_maxBackupFiles}";
        if (File.Exists(lastBackupPath))
        {
            File.Delete(lastBackupPath);
        }

        // Сдвигаем существующие бэкапы
        for (int i = _maxBackupFiles - 1; i > 0; i--)
        {
            var oldPath = $"{_filePath}.{i}";
            var newPath = $"{_filePath}.{i + 1}";

            if (File.Exists(oldPath))
            {
                File.Move(oldPath, newPath, true);
            }
        }

        // Перемещаем текущий файл в бэкап
        var firstBackupPath = $"{_filePath}.1";
        File.Move(_filePath, firstBackupPath, true);
    }

    public void Flush()
    {
        // Для FileLogger flush не требуется, так как мы используем using
    }
}