using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alquiler
{
    internal class Propiedad
    {
        int numero_casa;
        int dpi_propietario;
        decimal precio_mantenimiento;

        public int Numero_casa { get => numero_casa; set => numero_casa = value; }
        public int Dpi_propietario { get => dpi_propietario; set => dpi_propietario = value; }
        public decimal Precio_mantenimiento { get => precio_mantenimiento; set => precio_mantenimiento = value; }
    }
}
