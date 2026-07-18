using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Services;

namespace Shift.Data.Services;

public class BackupService : IBackupService
{
    private readonly AppDbContext _context;

    public BackupService(AppDbContext context)
    {
        _context = context;
    }

    public async Task BackupAsync(string destinationZipPath)
    {
        var dbPath = _context.Database.GetDbConnection().DataSource;
        var shiftDir = Path.GetDirectoryName(dbPath) ?? Environment.CurrentDirectory;
        
        var tempDbPath = Path.Combine(Path.GetTempPath(), $"shift_backup_{Guid.NewGuid()}.db");
        var tempFolder = Path.Combine(Path.GetTempPath(), $"shift_zip_{Guid.NewGuid()}");
        
        try
        {
            Directory.CreateDirectory(tempFolder);
            
            // VACUUM INTO safely snapshots the live SQLite database without locking it.
            await _context.Database.ExecuteSqlRawAsync($"VACUUM INTO '{tempDbPath}'");
            
            File.Copy(tempDbPath, Path.Combine(tempFolder, "shift.db"));
            
            if (File.Exists(destinationZipPath))
            {
                File.Delete(destinationZipPath);
            }
            ZipFile.CreateFromDirectory(tempFolder, destinationZipPath);
        }
        finally
        {
            if (File.Exists(tempDbPath)) File.Delete(tempDbPath);
            if (Directory.Exists(tempFolder)) Directory.Delete(tempFolder, true);
        }
    }

    public async Task RestoreAsync(string sourceZipPath)
    {
        var dbPath = _context.Database.GetDbConnection().DataSource;
        var shiftDir = Path.GetDirectoryName(dbPath) ?? Environment.CurrentDirectory;
        
        var tempFolder = Path.Combine(Path.GetTempPath(), $"shift_restore_{Guid.NewGuid()}");
        
        try
        {
            ZipFile.ExtractToDirectory(sourceZipPath, tempFolder);
            var extractedDb = Path.Combine(tempFolder, "shift.db");
            
            if (!File.Exists(extractedDb))
            {
                throw new Exception("Invalid backup file: Database missing.");
            }
            
            // Validate DB integrity
            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseSqlite($"Data Source={extractedDb}");
            using (var tempContext = new AppDbContext(builder.Options))
            {
                var result = await tempContext.Database.SqlQueryRaw<string>("PRAGMA integrity_check").ToListAsync();
                if (result.Count == 0 || result[0].ToLower() != "ok")
                {
                    throw new Exception("Backup database failed integrity check.");
                }
            }
            
            // Validation passed, swap live
            SqliteConnection.ClearAllPools();
            
            var liveDbPath = dbPath;
            File.Copy(extractedDb, liveDbPath, true);
        }
        finally
        {
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
    }
}
