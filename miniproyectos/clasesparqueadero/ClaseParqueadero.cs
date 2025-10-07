using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static miniproyectos.clasesparqueadero.ClaseAuto;

namespace miniproyectos.clasesparqueadero
{
    internal class ClaseParqueadero
    {

        public class Nivel
        {
            public int Numero {get; set;}
            public int CapacidadMaxima {get; set;}
            public List<Auto> Autos {get; set;} = new List<Auto>();

            public int EspaciosLibres => CapacidadMaxima - Autos.Count;
        }

    }
}
