using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{
    internal class ParsedWarning
    {
        public int LineNumber { get; init; }
        public string Message { get; set; }
    }
}
