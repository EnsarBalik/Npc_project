using System;
using System.Collections.Generic;

namespace NpcProject.BT
{
    /// <summary>
    /// Typed blackboard: store/retrieve data by type to avoid stringly-typed lookups.
    /// One slot per type; use wrapper types if you need multiple values of the same type.
    /// </summary>
    public class Blackboard
    {
        private readonly Dictionary<Type, object> _data = new Dictionary<Type, object>();

        public void Set<T>(T value) where T : class
        {
            _data[typeof(T)] = value;
        }

        public void SetStruct<T>(T value) where T : struct
        {
            _data[typeof(T)] = value;
        }

        public bool TryGet<T>(out T value) where T : class
        {
            if (_data.TryGetValue(typeof(T), out object obj) && obj is T typed)
            {
                value = typed;
                return true;
            }
            value = null;
            return false;
        }

        public bool TryGetStruct<T>(out T value) where T : struct
        {
            if (_data.TryGetValue(typeof(T), out object obj) && obj is T typed)
            {
                value = typed;
                return true;
            }
            value = default;
            return false;
        }

        public T Get<T>() where T : class
        {
            return TryGet<T>(out T v) ? v : null;
        }

        public void Clear()
        {
            _data.Clear();
        }
    }
}
