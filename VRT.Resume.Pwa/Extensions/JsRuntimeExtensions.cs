using Microsoft.JSInterop;

namespace VRT.Resume.Pwa.Extensions;

internal static class JsRuntimeExtensions
{
    extension(IJSRuntime jsRuntime)
    {
        public async Task InvokeVoidAsyncSafe(
            string identifier,
            params object?[] args)
        {
            await jsRuntime.InvokeVoidAsyncSafe(identifier, CancellationToken.None, args);
        }

        public async Task InvokeVoidAsyncSafe(
            string identifier,
            CancellationToken cancellationToken = default,
            params object?[] args)
        {
            try
            {
                await jsRuntime.InvokeVoidAsync(identifier, cancellationToken, args);
            }
            catch (JSException)
            {
                // Ignore JS exceptions
            }
        }
    }
}
