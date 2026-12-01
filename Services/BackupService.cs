using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Data;

namespace BrooklynPearlManagement.Services;

/// <summary>
/// Provides safe database backup functionality for the SQLite database.
///
/// Uses SQLite's VACUUM INTO command, which creates a transactionally
/// consistent backup file without locking or corrupting the active database.
/// VACUUM INTO reads a consistent snapshot of the database and writes it to
/// a separate file, guaranteeing that the backup reflects a single point in
/// time even if the active database is undergoing writes.
/// </summary>
public class BackupService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public BackupService(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    /// <summary>
    /// Creates a backup of the SQLite database.
    ///
    /// Returns a result indicating success or failure, along with a message
    /// and the path to the backup file when successful.
    /// </summary>
    public async Task<BackupResult> CreateBackupAsync()
    {
        try
        {
            var connection = _context.Database.GetDbConnection();
            if (!(connection is SqliteConnection sqliteConnection))
            {
                return new BackupResult
                {
                    Success = false,
                    Message = "Database connection is not a SQLite connection."
                };
            }

            // Ensure the connection is open so we can issue the backup command.
            var wasClosed = sqliteConnection.State == System.Data.ConnectionState.Closed;
            if (wasClosed)
            {
                await sqliteConnection.OpenAsync();
            }

            try
            {
                // Generate a backup filename with a timestamp.
                var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff");
                var backupFileName = $"BrooklynPearl_Backup_{timestamp}_{Guid.NewGuid():N}.db";

                // Store backups outside wwwroot so they are not directly downloadable as static assets.
                var backupDirectory = Path.Combine(
                    _environment.ContentRootPath,
                    "Data",
                    "Backups");

                Directory.CreateDirectory(backupDirectory);

                var backupPath = Path.Combine(backupDirectory, backupFileName);

                // VACUUM INTO creates a transactionally consistent copy of the
                // database into a separate file. It does not modify the active
                // database and guarantees the backup reflects a single point in time.
                using var command = sqliteConnection.CreateCommand();
                command.CommandText = "VACUUM INTO @backupPath";
                command.Parameters.Add(new SqliteParameter("@backupPath", backupPath));

                await command.ExecuteNonQueryAsync();

                return new BackupResult
                {
                    Success = true,
                    Message = $"Database backup created successfully: {backupFileName}",
                    BackupFilePath = backupPath,
                    BackupFileName = backupFileName
                };
            }
            finally
            {
                if (wasClosed)
                {
                    sqliteConnection.Close();
                }
            }
        }
        catch (SqliteException ex)
        {
            return new BackupResult
            {
                Success = false,
                Message = $"SQLite error during backup: {ex.Message}"
            };
        }
        catch (IOException ex)
        {
            return new BackupResult
            {
                Success = false,
                Message = $"File system error during backup: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            return new BackupResult
            {
                Success = false,
                Message = $"Unexpected error during backup: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Lists available backup files in the backups directory.
    /// </summary>
    public BackupFileInfo[] ListBackups()
    {
        try
        {
            var backupDirectory = Path.Combine(
                _environment.ContentRootPath,
                "Data",
                "Backups");

            if (!Directory.Exists(backupDirectory))
            {
                return Array.Empty<BackupFileInfo>();
            }

            return Directory.GetFiles(backupDirectory, "*.db")
                .Select(path => new FileInfo(path))
                .OrderByDescending(f => f.LastWriteTimeUtc)
                .Select(f => new BackupFileInfo
                {
                    FileName = f.Name,
                    FilePath = f.FullName,
                    SizeBytes = f.Length,
                    CreatedAt = f.LastWriteTimeUtc
                })
                .ToArray();
        }
        catch
        {
            return Array.Empty<BackupFileInfo>();
        }
    }
}

/// <summary>
/// Result of a backup operation.
/// </summary>
public class BackupResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? BackupFilePath { get; set; }
    public string? BackupFileName { get; set; }
}

/// <summary>
/// Information about an existing backup file.
/// </summary>
public class BackupFileInfo
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime CreatedAt { get; set; }

    public string SizeDisplay =>
        SizeBytes >= 1024 * 1024
            ? $"{SizeBytes / (1024.0 * 1024.0):F2} MB"
            : SizeBytes >= 1024
                ? $"{SizeBytes / 1024.0:F2} KB"
                : $"{SizeBytes} bytes";
}
