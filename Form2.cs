using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asiento_de_abordaje_de_avion
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Código de inicialización que se ejecuta cuando el formulario se carga
            // Por ejemplo: cargar datos, configurar controles, etc.

            // Ejemplo: Configurar título o cargar información
            this.Text = "Sistema de Reservas - Asientos de Avión";

            // No crear nuevas instancias del mismo formulario aquí
        }

        // Ejemplo de método para abrir este formulario desde otro
        public static void MostrarFormulario()
        {
            Form2 form = new Form2();
            form.Show(); // o form.Show() para formulario no modal
        }
    }
}