using SqliteWasmBlazor;

namespace VRT.Resume.Pwa.Tests.Fixtures;

internal sealed class StubSqliteWasmDatabaseService : ISqliteWasmDatabaseService
{
    public bool CanCancelQueries { get; }

    public Task<bool> ExistsDatabaseAsync(string databaseName, CancellationToken ct = default)
        => Task.FromResult(true);

    public Task DeleteDatabaseAsync(string databaseName, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task RenameDatabaseAsync(string oldName, string newName, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task CloseDatabaseAsync(string databaseName, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task<IReadOnlyList<string>> ListDatabasesAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<string>>([]);

    public Task<int> ImportRowsAsync(string databaseName, byte[] payload, CancellationToken ct = default)
        => Task.FromResult(0);

    public Task ExportDatabaseToStreamAsync(string databaseName, Stream destination, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ExportDatabaseToDownloadAsync(string databaseName, string filename, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ExportDatabasesToDownloadAsync(IReadOnlyList<string> databaseNames, string filename, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ImportDatabaseFromStreamAsync(string databaseName, Stream stream, long size, Func<string, CancellationToken, ValueTask>? validateImported = null, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task ImportDatabasesFromStreamAsync(Stream envelopeStream, long envelopeSize, Func<string, CancellationToken, ValueTask>? validateImported = null, CancellationToken cancellationToken = default)
         => Task.CompletedTask;
}