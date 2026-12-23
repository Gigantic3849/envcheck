using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Enums
{
    internal enum Category
    {
        Missing,
        Extra,
        Changed,
        Empty,
        Duplicate,
        Sensitive
    }
}
