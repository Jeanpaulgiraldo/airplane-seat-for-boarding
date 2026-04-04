using System;

namespace Asiento_de_abordaje_de_avion
{
    public class Reserva
    {
        public string NombreCliente { get; set; }
        public string Cedula { get; set; }
        public string NumeroAsiento { get; set; }
        public bool EstaReservado { get; set; }

        public Reserva()
        {
            EstaReservado = false;
        }

        public Reserva(string nombre, string cedula, string asiento)
        {
            NombreCliente = nombre;
            Cedula = cedula;
            NumeroAsiento = asiento;
            EstaReservado = true;
        }

        public override string ToString()
        {
            return EstaReservado 
                ? $"Asiento {NumeroAsiento}: {NombreCliente} ({Cedula})"
                : $"Asiento {NumeroAsiento}: Disponible";
        }
    }
}