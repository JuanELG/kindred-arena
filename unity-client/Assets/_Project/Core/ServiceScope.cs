using System;
using System.Collections.Generic;

namespace Kindred.Core
{
    /// <summary>Owns the services built by a composition root and disposes them in reverse order.</summary>
    public sealed class ServiceScope : IDisposable
    {
        private readonly Stack<IDisposable> _owned = new Stack<IDisposable>();

        public bool IsDisposed { get; private set; }

        public T Own<T>(T service) where T : IDisposable
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (IsDisposed) throw new ObjectDisposedException(nameof(ServiceScope));

            _owned.Push(service);
            return service;
        }

        public void Dispose()
        {
            if (IsDisposed) return;

            IsDisposed = true;
            while (_owned.Count > 0) _owned.Pop().Dispose();
        }
    }
}
