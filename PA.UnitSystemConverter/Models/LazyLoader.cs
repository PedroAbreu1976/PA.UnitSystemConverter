using System;
using System.Collections;
using System.Collections.Generic;

namespace PA.UnitSystemConverter.Models;

internal class LazyLoader<T>(Func<IEnumerable<T>> factory) : IEnumerable<T>
{
    private IEnumerable<T> _value = null;

    public IEnumerator<T> GetEnumerator()
    {
        return Load().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<T> Load()
    {
        if (_value == null)
        {
            _value = factory() ?? [];
        }
        return _value;
    }

    public static LazyLoader<T> Create<T>(Func<IEnumerable<T>> factory) =>
        new LazyLoader<T>(factory);
}