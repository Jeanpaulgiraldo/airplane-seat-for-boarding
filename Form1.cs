using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Asiento_de_abordaje_de_avion
{
    public partial class frmReservas : Form
    {
        private GestorReservas gestorReservas;
        private Button asientoSeleccionado;
        private Dictionary<string, Button> diccionarioAsientos;

        // CAMBIO CRÍTICO: Constructor PÚBLICO
        public frmReservas()
        {
            InitializeComponent();
            InicializarAplicacion();
        }

        private void InicializarAplicacion()
        {
            gestorReservas = new GestorReservas();
            diccionarioAsientos = new Dictionary<string, Button>();
            InicializarDiccionarioAsientos();
            ConfigurarInterfaz();
            ActualizarEstadisticas();
        }

        private void InicializarDiccionarioAsientos()
        {
            // Mapear todos los botones de asientos
            var botonesAsientos = new List<Button>
            {
                // Fila A
                btnA1, btnA2, btnA3, btnA4, btnA5, btnA6, btnA7, btnA8, btnA9, btnA10,
                btnA11, btnA12, btnA13, btnA14, btnA15, btnA16, btnA17, btnA18, btnA19, btnA20,
                btnA21, btnA22, btnA23, btnA24, btnA25, btnA26, btnA27, btnA28,
                // Fila B
                btnB6, btnB7, btnB8, btnB9, btnB10, btnB11, btnB12, btnB13, btnB14, btnB15,
                btnB16, btnB17, btnB18, btnB19, btnB20, btnB21, btnB22, btnB23, btnB24, btnB25,
                btnB26, btnB27, btnB28,
                // Fila C
                btnC1, btnC2, btnC3, btnC4, btnC5, btnC6, btnC7, btnC8, btnC9, btnC10,
                btnC11, btnC12, btnC13, btnC14, btnC15, btnC16, btnC17, btnC18, btnC19, btnC20,
                btnC21, btnC22, btnC23, btnC24, btnC25, btnC26, btnC27, btnC28,
                // Fila D
                btnD1, btnD2, btnD3, btnd4, btnd5, btnD6, btnD7, btnD8, btnD9, btnD10,
                btnD11, btnD12, btnD13, btnD14, btnD17, btnD18, btnD19, btnD20, btnD21, btnD22,
                btnD23, btnD24, btnD25, btnD26, btnD27, btnD28,
                // Fila E
                btnE6, btnE7, btnE8, btnE9, btnE10, btnE11, btnE12, btnE13, btnE14, btnE15,
                btnE16, btnE17, btnE18, btnE19, btnE20, btnE21, btnE22, btnE23, btnE24, btnE25,
                btnE26, btnE27, btnE28,
                // Fila F
                btnf1, btnf2, btnf3, btnf4, btnf5, btnf6, btnf7, btnf8, btnf9, btnf10,
                btnf11, btnf12, btnf13, btnf14, btnf15, btnf16, btnf17, btnf18, btnf19, btnf20,
                btnf21, btnf22, btnf23, btnf24, btnf25, btnf26, btnf27, btnf28
            };

            foreach (var boton in botonesAsientos)
            {
                if (boton?.Tag != null)
                {
                    diccionarioAsientos[boton.Tag.ToString()] = boton;
                    // Configurar evento único
                    boton.Click -= Asiento_Click;
                    boton.Click += Asiento_Click;
                }
            }
        }

        private void ConfigurarInterfaz()
        {
            // Configurar placeholders
            ConfigurarPlaceholderTextBox(Nombre, "Nombre completo");
            ConfigurarPlaceholderTextBox(cedula, "Número de cédula");

            // Ocultar groupBox inicialmente
            groupBox1.Visible = false;
        }

        private void ConfigurarPlaceholderTextBox(TextBox textBox, string placeholder)
        {
            if (textBox.Text == placeholder || string.IsNullOrEmpty(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
            }

            textBox.Enter += (s, e) => {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        // **EVENTO PRINCIPAL PARA TODOS LOS ASIENTOS**
        private void Asiento_Click(object sender, EventArgs e)
        {
            var boton = (Button)sender;

            if (boton?.Tag == null) return;

            string numeroAsiento = boton.Tag.ToString();

            // Verificar estado del asiento
            if (boton.BackColor == Color.Lime) // Disponible
            {
                SeleccionarAsiento(boton, numeroAsiento);
            }
            else if (boton.BackColor == Color.Red) // Reservado
            {
                MostrarInformacionReserva(numeroAsiento);
            }
            else if (boton.BackColor == Color.Orange) // Seleccionado
            {
                DeseleccionarAsiento(boton);
            }
        }

        private void SeleccionarAsiento(Button boton, string numeroAsiento)
        {
            // Deseleccionar asiento anterior
            if (asientoSeleccionado != null)
            {
                asientoSeleccionado.BackColor = Color.Lime;
            }

            // Seleccionar nuevo asiento
            asientoSeleccionado = boton;
            asientoSeleccionado.BackColor = Color.Orange;

            // Mostrar panel de datos
            groupBox1.Visible = true;
            groupBox1.BringToFront();

            // Preparar campos
            if (Nombre.Text == "Nombre completo")
                Nombre.Text = "";
            if (cedula.Text == "Número de cédula")
                cedula.Text = "";

            Nombre.Focus();
        }

        private void DeseleccionarAsiento(Button boton)
        {
            boton.BackColor = Color.Lime;
            asientoSeleccionado = null;
            groupBox1.Visible = false;
        }

        private void MostrarInformacionReserva(string numeroAsiento)
        {
            var reserva = gestorReservas.GetReserva(numeroAsiento);
            if (reserva != null && reserva.EstaReservado)
            {
                MessageBox.Show(
                    $"Asiento {numeroAsiento} reservado por:\n" +
                    $"Nombre: {reserva.NombreCliente}\n" +
                    $"Cédula: {reserva.Cedula}",
                    "Información de Reserva",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // **BOTÓN RESERVAR**
        private void button5_Click(object sender, EventArgs e)
        {
            ReservarAsientoSeleccionado();
        }

        private void ReservarAsientoSeleccionado()
        {
            if (asientoSeleccionado == null)
            {
                MessageBox.Show("Por favor seleccione un asiento primero.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarDatosUsuario())
                return;

            try
            {
                string numeroAsiento = asientoSeleccionado.Tag.ToString();
                string nombre = Nombre.Text.Trim();
                string cedulaText = cedula.Text.Trim();

                bool exito = gestorReservas.ReservarAsiento(numeroAsiento, nombre, cedulaText);

                if (exito)
                {
                    asientoSeleccionado.BackColor = Color.Red;
                    asientoSeleccionado = null;
                    groupBox1.Visible = false;

                    LimpiarFormulario();
                    ActualizarEstadisticas();

                    // ✅ MENSAJE ACTUALIZADO CON NOMBRE Y CÉDULA
                    MessageBox.Show($"✅ RESERVA EXITOSA\n\n" +
                                  $"Asiento: {numeroAsiento}\n" +
                                  $"Pasajero: {nombre}\n" +
                                  $"Cédula: {cedulaText}",
                                  "Reserva Confirmada",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El asiento ya está reservado.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la reserva: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatosUsuario()
        {
            if (string.IsNullOrWhiteSpace(Nombre.Text) || Nombre.Text == "Nombre completo")
            {
                MessageBox.Show("Por favor ingrese el nombre del pasajero.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Nombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cedula.Text) || cedula.Text == "Número de cédula")
            {
                MessageBox.Show("Por favor ingrese el número de cédula.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cedula.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            Nombre.Text = "Nombre completo";
            Nombre.ForeColor = Color.Gray;
            cedula.Text = "Número de cédula";
            cedula.ForeColor = Color.Gray;
        }

        private void ActualizarEstadisticas()
        {
            listBox1.Items.Clear();
            listBox1.Items.Add($"Total: {gestorReservas.GetTotalAsientos()}");

            listBox2.Items.Clear();
            listBox2.Items.Add($"Reservados: {gestorReservas.GetTotalReservados()}");

            listBox3.Items.Clear();
            listBox3.Items.Add($"Disponibles: {gestorReservas.GetTotalDisponibles()}");
        }

        // **BOTÓN REINICIAR FORMULARIO**
        private void button6_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();

            if (asientoSeleccionado != null)
            {
                asientoSeleccionado.BackColor = Color.Lime;
                asientoSeleccionado = null;
            }

            groupBox1.Visible = false;
        }

        // **BOTÓN REINICIAR TODAS LAS RESERVAS**
        private void buttonReinciar_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Está seguro de que desea reiniciar TODAS las reservas?",
                "Confirmar Reinicio",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                ReiniciarSistema();
            }
        }

        private void ReiniciarSistema()
        {
            gestorReservas = new GestorReservas();

            // Reiniciar todos los asientos visualmente
            foreach (var boton in diccionarioAsientos.Values)
            {
                boton.BackColor = Color.Lime;
            }

            asientoSeleccionado = null;
            groupBox1.Visible = false;
            LimpiarFormulario();
            ActualizarEstadisticas();

            MessageBox.Show("Sistema reiniciado correctamente.", "Reinicio Exitoso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // **ELIMINAR MÉTODOS REDUNDANTES - MANTENER SOLO ESTOS:**

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // Opcional: código adicional si necesitas
        }

        private void Nombre_TextChanged(object sender, EventArgs e)
        {
            // Validación en tiempo real opcional
        }

        private void cedula_TextChanged(object sender, EventArgs e)
        {
            // Validación en tiempo real opcional
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnFactura_Click(object sender, EventArgs e)
        {

        }



        // **REMOVER TODOS ESTOS MÉTODOS INDIVIDUALES DE BOTONES:**
        // private void btnA1_Click(), btnA2_Click(), etc.
        // private void button3_click(), etc.
    }
}