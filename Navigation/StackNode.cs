using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Navegación_Interna_con_Retroceso.Navigation
{
    public class StackNode
    {
        public Section Data;
        public StackNode Next;

        public StackNode(Section data)
        {
            Data = data;
            Next = null;
        }
    }

}
