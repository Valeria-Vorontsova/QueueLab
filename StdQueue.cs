using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueLab
{
    class StdQueue : IQueue
    {
        private Queue<object> _q = new Queue<object>();
        public void Enqueue(object item) => _q.Enqueue(item);
        public object Dequeue() => _q.Count == 0 ? null : _q.Dequeue();
        public object Peek() => _q.Count == 0 ? null : _q.Peek();
        public bool IsEmpty() => _q.Count == 0;
        public string Print() => _q.Count == 0 ? "<empty>" : string.Join(", ", _q.ToArray().Select(x => x?.ToString() ?? "null"));
    }
}
