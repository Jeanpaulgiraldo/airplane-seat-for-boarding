using System;
using System.Collections.Generic;
using System.Linq;

namespace Asiento_de_abordaje_de_avion
{
    public class GestorReservas
    {
        private List<Reserva> reservas;
        private const int TOTAL_ASIENTOS = 140;

        public GestorReservas()
        {
            reservas = new List<Reserva>();
            InicializarAsientos();
            
        }

        private void InicializarAsientos()
        {
            // Inicializar todos los asientos como disponibles
            var letras = new[] { "A", "B", "C", "D", "E", "F" };
            foreach (var letra in letras)
            {
                for (int i = 1; i <= 28; i++)
                {
                    reservas.Add(new Reserva { NumeroAsiento = $"{letra}{i}", EstaReservado = false });
                }
            }
        }

        public bool ReservarAsiento(string numeroAsiento, string nombre, string cedula)
        {
            var reserva = reservas.FirstOrDefault(r => r.NumeroAsiento == numeroAsiento);
            if (reserva != null && !reserva.EstaReservado)
            {
                reserva.NombreCliente = nombre;
                reserva.Cedula = cedula;
                reserva.EstaReservado = true;
                return true;
            }
            return false;
        }

        public bool CancelarReserva(string numeroAsiento)
        {
            var reserva = reservas.FirstOrDefault(r => r.NumeroAsiento == numeroAsiento);
            if (reserva != null && reserva.EstaReservado)
            {
                reserva.EstaReservado = false;
                reserva.NombreCliente = null;
                reserva.Cedula = null;
                return true;
            }
            return false;
        }

        public Reserva GetReserva(string numeroAsiento)
        {
            return reservas.FirstOrDefault(r => r.NumeroAsiento == numeroAsiento);
        }

        public int GetTotalReservados() => reservas.Count(r => r.EstaReservado);
        public int GetTotalDisponibles() => TOTAL_ASIENTOS - GetTotalReservados();
        public int GetTotalAsientos() => TOTAL_ASIENTOS;
        public List<Reserva> GetTodasReservas() => reservas;

        public string ObtenerListaReservas()
        {
            var reservasActivas = reservas.Where(r => r.EstaReservado).ToList();

            if (!reservasActivas.Any())
                return "No hay reservas activas.";

            var lista = new System.Text.StringBuilder();
            lista.AppendLine("=== LISTA DE RESERVAS ===");
            lista.AppendLine();

            foreach (var reserva in reservasActivas)
            {
                lista.AppendLine($"Asiento: {reserva.NumeroAsiento}");
                lista.AppendLine($"Pasajero: {reserva.NombreCliente}");
                lista.AppendLine($"Cédula: {reserva.Cedula}");
                lista.AppendLine("------------------------");
            }

            lista.AppendLine($"Total reservas: {reservasActivas.Count}");
            return lista.ToString();
        }

        public string GenerarFacturaReservas()
        {
            var reservasActivas = reservas
                .Where(r => r.EstaReservado)
                .OrderBy(r => r.NumeroAsiento)
                .ToList();

            if (!reservasActivas.Any())
                return "=== FACTURA DE RESERVAS ===\nNo hay reservas activas.\n========================";

            var factura = new System.Text.StringBuilder();

            // Encabezado de la factura
            factura.AppendLine("=== FACTURA DE RESERVAS ===");
            factura.AppendLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            factura.AppendLine($"Total de personas: {reservasActivas.Count}");
            factura.AppendLine("============================");
            factura.AppendLine();

            // Lista detallada de reservas
            factura.AppendLine("LISTA DE PASAJEROS:");
            factura.AppendLine("-------------------");

            int contador = 1;
            foreach (var reserva in reservasActivas)
            {
                factura.AppendLine($"{contador}. Asiento: {reserva.NumeroAsiento}");
                factura.AppendLine($"   Pasajero: {reserva.NombreCliente}");
                factura.AppendLine($"   Cédula: {reserva.Cedula}");
                factura.AppendLine();
                contador++;
            }

            // Resumen final
            factura.AppendLine("============================");
            factura.AppendLine($"TOTAL: {reservasActivas.Count} persona(s) reservada(s)");

            return factura.ToString();
        
        }
            
                
        // Método para obtener solo el contador de personas
        public int GetTotalPersonasReservadas()
        {
            return reservas.Count(r => r.EstaReservado);
        }
    
    }
}