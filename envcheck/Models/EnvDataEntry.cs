using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{
    internal class EnvDataEntry
    {
        public string? Key { get; init; }
        public string Value { get; init; } = "";
        public int LineNumber { get; init; } = 0;
        public bool isComment { get; set; } = false;
        public bool isMalformed { get; init; } = false;
    }
}
