using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QueueLab.Queues;

namespace QueueLab
{
    class QueueFunction : IFunction
    {
        private readonly Func<IQueue> _queueFactory;
        private readonly List<Op> _ops;


        public QueueFunction(Func<IQueue> queueFactory, List<Op> ops)
        {
            _queueFactory = queueFactory;
            _ops = ops;
        }


        public void Evaluate(int n)
        {
            for (int iter = 0; iter < n; iter++)
            {
                var q = _queueFactory();
                foreach (var op in _ops)
                {
                    switch (op.Code)
                    {
                        case 1:
                            q.Enqueue(op.Arg);
                            break;
                        case 2:
                            q.Dequeue();
                            break;
                        case 3:
                            q.Peek();
                            break;
                        case 4:
                            q.IsEmpty();
                            break;
                        case 5:
                            //q.Print();
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}
