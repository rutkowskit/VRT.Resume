using Microsoft.JSInterop;
using SqliteWasmBlazor;

namespace VRT.Resume.Pwa.Services;

public sealed class PwaDatabaseBackupService(
    ISqliteWasmDatabaseService databaseService)
{
    private const string SqliteHeader = "SQLite format 3\0";
    public async Task ExportAsync(CancellationToken cancellationToken = default)
    {
        var fileName = $"vrt-resume-{DateTime.UtcNow:yyyy-MM-dd}.db";


        //var base64 = Convert.ToBase64String(data);
        try
        {
            await databaseService.ExportDatabaseToDownloadAsync(PwaDatabaseNames.FileName, fileName, cancellationToken: cancellationToken);
            //await jsRuntime.InvokeVoidAsync("pwaDbBackup.downloadFile", cancellationToken, fileName, base64);
        }
        catch (JSException ex)
        {
            throw new InvalidOperationException("Database export download failed.", ex);
        }
    }

    public async Task ImportAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        if (!IsValidSqliteFile(data))
            throw new InvalidDataException("The selected file is not a valid SQLite database.");
        await using var stream = new MemoryStream(data);
        await databaseService.ImportDatabaseFromStreamAsync(PwaDatabaseNames.FileName, stream, data.Length, cancellationToken: cancellationToken);
    }

    internal static bool IsValidSqliteFile(byte[] data)
    {
        if (data.Length < SqliteHeader.Length)
            return false;

        return System.Text.Encoding.ASCII.GetString(data, 0, SqliteHeader.Length) == SqliteHeader;
    }
}