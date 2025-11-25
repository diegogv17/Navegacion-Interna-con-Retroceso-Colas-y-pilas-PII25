using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Navegación_Interna_con_Retroceso.Navigation
{
    public class Section
    {
        public string Name { get; set; }
        public DateTime TimeEntered { get; set; }

        public Section(string name)
        {
            Name = name;
            TimeEntered = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Name} (Ingresado: {TimeEntered:HH:mm:ss})";
        }
    }

}
