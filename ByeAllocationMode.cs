using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public enum ByeAllocationMode
    {
        [Description("Сбалансированно")]
        BALANCED,
        [Description("Слабым группам")]
        WEAKEST_FIRST,
        [Description("Сильным группам")]
        STRONGEST_FIRST,
        [Description("Малым группам")]
        SMALLEST_FIRST,
        [Description("Большим группам")]
        BIGGEST_FIRST
    }
}
