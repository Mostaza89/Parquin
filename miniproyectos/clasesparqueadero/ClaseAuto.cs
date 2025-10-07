using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniproyectos.clasesparqueadero
{
    internal class ClaseAuto
    {
        public class Auto
        {
            public string Placas {get; set;}
            public string Color {get; set;}
            public string Modelo {get; set;}
            public DateTime HoraEntrada {get; set;}

            public override string ToString()
            {
                return $"{Placas} - {Color} - {Modelo} - {HoraEntrada:HH:mm}";
            }
        }
    }
}
