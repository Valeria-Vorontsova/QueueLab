using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueLab
{
    interface IQueue
    {
        void Enqueue(object item);
        object Dequeue();
        object Peek();
        bool IsEmpty();
        string Print();
    }
}
