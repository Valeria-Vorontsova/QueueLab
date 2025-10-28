    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueLab
{
    public struct Op
    {
        public int Code { get; }
        public string Arg { get; }
        public Op(int code, string arg) { Code = code; Arg = arg; }
    }
}
