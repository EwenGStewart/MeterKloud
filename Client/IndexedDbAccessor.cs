using Microsoft.JSInterop;

namespace MeterKloud
{
    public class IndexedDbAccessor : IAsyncDisposable
    {
        private Lazy<IJSObjectReference> _accessorJsRef = new();
        private readonly IJSRuntime _jsRuntime;

        public IndexedDbAccessor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task InitializeAsync()
        {
            await WaitForReference();
            await InvokeVoidAsync("initialize");
        }

        private async Task WaitForReference()
        {
            if (_accessorJsRef.IsValueCreated is false)
            {
                IJSObjectReference module;
                try
                {
                    module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "/js/IndexedDbAccessor.js");
                }
                catch (JSDisconnectedException exception)
                {
                    throw new InvalidOperationException("Unable to load the IndexedDB JavaScript module because the browser connection was lost.", exception);
                }
                catch (JSException exception)
                {
                    throw new InvalidOperationException("Unable to load the IndexedDB JavaScript module.", exception);
                }

                _accessorJsRef = new(module);
            }
        }
        

        public async ValueTask DisposeAsync()
        {
            if (_accessorJsRef.IsValueCreated)
            {
                await _accessorJsRef.Value.DisposeAsync();
            }
        }



        public async Task<T> GetValueAsync<T>(string collectionName, string id)
        {
            await WaitForReference();
            return await InvokeAsync<T>("get", collectionName, id);
        }

        public async Task SetValueAsync<T>(string collectionName, T value)
        {
            await WaitForReference();
            await InvokeVoidAsync("set", collectionName, value);
        }


        //get all values from a collection
        public async Task<List<T>> GetAllValuesAsync<T>(string collectionName)
        {
            await WaitForReference();
            return await InvokeAsync<List<T>>("getAll", collectionName);
        }

        // get range 
        public async Task<List<T>> GetRangeAsync<T>(string collectionName, string fromId, string toId)
        {
            await WaitForReference();
            return await InvokeAsync<List<T>>("getRange", collectionName, fromId, toId);
        }

        // remove 
        public async Task RemoveValueAsync(string collectionName, string id)
        {
            await WaitForReference();
            await InvokeVoidAsync("remove", collectionName, id);
        }

        private async ValueTask<T> InvokeAsync<T>(string identifier, params object?[] arguments)
        {
            try
            {
                return await _accessorJsRef.Value.InvokeAsync<T>(identifier, arguments);
            }
            catch (JSDisconnectedException exception)
            {
                throw new InvalidOperationException($"Unable to invoke IndexedDB operation '{identifier}' because the browser connection was lost.", exception);
            }
            catch (JSException exception)
            {
                throw new InvalidOperationException($"IndexedDB operation '{identifier}' failed.", exception);
            }
        }

        private async ValueTask InvokeVoidAsync(string identifier, params object?[] arguments)
        {
            try
            {
                await _accessorJsRef.Value.InvokeVoidAsync(identifier, arguments);
            }
            catch (JSDisconnectedException exception)
            {
                throw new InvalidOperationException($"Unable to invoke IndexedDB operation '{identifier}' because the browser connection was lost.", exception);
            }
            catch (JSException exception)
            {
                throw new InvalidOperationException($"IndexedDB operation '{identifier}' failed.", exception);
            }
        }



    }
}
