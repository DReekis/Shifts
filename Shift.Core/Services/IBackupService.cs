using System.Threading.Tasks;

namespace Shift.Core.Services;

public interface IBackupService
{
    Task BackupAsync(string destinationZipPath);
    Task RestoreAsync(string sourceZipPath);
}
