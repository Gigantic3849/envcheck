using envcheck.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{
    internal class Finding
    {
        public string Key { get; init; }
        public string? Detail { get; init; }
        public Severity Severity { get; init; }
        public Category Category { get; init; }
        public int LineNumber { get; init; }
    }
}
