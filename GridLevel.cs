using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tournament
{
    class GridLevel
    {
        public int number;
        public List<Panel> panels;

        public GridLevel(int number, List<Panel> panels)
        {
            this.number = number;
            this.panels = panels;
        }
    }
}
