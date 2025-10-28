using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueLab
{
    class ListQueue : IQueue
    {
        private List<object> _list = new List<object>();
        public void Enqueue(object item) => _list.Add(item);
        public object Dequeue()
        {
            if (_list.Count == 0) return null;
            var v = _list[0];
            _list.RemoveAt(0);
            return v;
        }
        public object Peek() => _list.Count == 0 ? null : _list[0];
        public bool IsEmpty() => _list.Count == 0;
        public string Print() => _list.Count == 0 ? "<empty>" : string.Join(", ", _list.Select(x => x?.ToString() ?? "null"));
    }
}
