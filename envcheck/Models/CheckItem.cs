using envcheck.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace envcheck.Models
{
    internal class CheckItem
    {
        public Severity Severity { get; init; }
        public Category Category { get; init; }
        public string Key { get; init;  } = "";
        public string? Detail { get; init; }                                                                                                                                                                                                                                                                                                                  
    }
}
