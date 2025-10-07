using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static miniproyectos.clasesparqueadero.ClaseAuto;
using static miniproyectos.clasesparqueadero.ClaseParqueadero;

namespace miniproyectos
{
    public partial class parqueadero : Form
    {

        List<Nivel> niveles = new List<Nivel>();
        const int capacidadPorNivel = 2;
        const decimal tarifaPorHora = 30m;
        List<decimal> ingresos = new List<decimal>();

        public parqueadero()
        {
            InitializeComponent();
            for (int i = 1; i <= 4; i++)
                niveles.Add(new Nivel { Numero = i, CapacidadMaxima = capacidadPorNivel });

            ActualizarListBoxes();
            ActualizarEspaciosLibres();

        }

        private void RegistrarMovimiento(string mensaje)
        {
            listBoxRegistros.Items.Add($"{DateTime.Now:HH:mm:ss} - {mensaje}");
        }

        private void ActualizarEspaciosLibres()
        {
            textBox2.Text = $"Libres: {niveles[0].EspaciosLibres}";
            textBox3.Text = $"Libres: {niveles[1].EspaciosLibres}";
            textBox4.Text = $"Libres: {niveles[2].EspaciosLibres}";
            textBox5.Text = $"Libres: {niveles[3].EspaciosLibres}";
        }



        private void ActualizarListBoxes()
        {
            ListBoxNivel1.DataSource = null;
            ListBoxNivel1.DataSource = niveles[0].Autos.ToList();
            ListBoxNivel2.DataSource = null;
            ListBoxNivel2.DataSource = niveles[1].Autos.ToList();
            ListBoxNivel3.DataSource = null;
            ListBoxNivel3.DataSource = niveles[2].Autos.ToList();
            ListBoxNivel4.DataSource = null;
            ListBoxNivel4.DataSource = niveles[3].Autos.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LabelNivel3_Click(object sender, EventArgs e)
        {

        }

        private void ListBoxNivel4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BotonSalir1_Click(object sender, EventArgs e)
        {
            int nivelSeleccionado = -1;
            int indexAuto = -1;

            if (ListBoxNivel1.SelectedIndex >= 0)
            {
                nivelSeleccionado = 0;
                indexAuto = ListBoxNivel1.SelectedIndex;
            }

            if (nivelSeleccionado == -1 || indexAuto == -1)
            {
                MessageBox.Show("Selecciona un auto de algún nivel para salir.");
                return;
            }

            Auto auto = niveles[nivelSeleccionado].Autos[indexAuto];
            DateTime horaSalida = DateTime.Now;
            TimeSpan tiempo = horaSalida - auto.HoraEntrada;
            decimal horas = (decimal)Math.Ceiling(tiempo.TotalHours);
            decimal cobro = horas * tarifaPorHora;

            ingresos.Add(cobro);

            MessageBox.Show($"Auto {auto.Placas}\nTiempo: {tiempo.TotalMinutes:0} minutos\nCobro: ${cobro:0.00}");

            RegistrarMovimiento(
                $"SALIO {auto.Placas} ({auto.Color} {auto.Modelo}) del nivel {niveles[nivelSeleccionado].Numero} - Tiempo: {tiempo.TotalMinutes:0}min - Cobro: ${cobro:0.00}"
            );

            niveles[nivelSeleccionado].Autos.RemoveAt(indexAuto);
            ActualizarListBoxes();
            ActualizarEspaciosLibres();

        }

        private void BotonSalir2_Click(object sender, EventArgs e)
        {

        }

        private void BotonSalir3_Click(object sender, EventArgs e)
        {

        }

        private void BotonSalir4_Click(object sender, EventArgs e)
        {

        }

        private void ListBoxNivel3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListBoxNivel2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListBoxNivel1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LabelNivel1_Click(object sender, EventArgs e)
        {

        }

        private void LabelNivel2_Click(object sender, EventArgs e)
        {

        }

        private void LabelNivel4_Click(object sender, EventArgs e)
        {

        }

        private void BotonAgregarAuto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(TextBoxColor.Text) ||
                string.IsNullOrWhiteSpace(TextBoxModelo.Text))
            {
                MessageBox.Show("Completa todos los datos del auto.");
                return;
            }

            if (niveles.All(n => n.Autos.Count >= n.CapacidadMaxima))
            {
                MessageBox.Show("El estacionamiento está lleno. No puede entrar más autos.");
                return;
            }

            if (niveles.Any(n => n.Autos.Any(a => a.Placas.Equals(textBox1.Text.Trim(), StringComparison.OrdinalIgnoreCase))))
            {
                MessageBox.Show("Ya hay un auto con esas placas en el estacionamiento.");
                return;
            }

            Auto auto = new Auto
            {
                Placas = textBox1.Text.Trim(),
                Color = TextBoxColor.Text.Trim(),
                Modelo = TextBoxModelo.Text.Trim(),
                HoraEntrada = DateTime.Now
            };

            var nivelAsignado = niveles.First(n => n.Autos.Count < n.CapacidadMaxima);
            nivelAsignado.Autos.Add(auto);

            RegistrarMovimiento($"ENTRO {auto.Placas} ({auto.Color} {auto.Modelo}) al nivel {nivelAsignado.Numero}");

            ActualizarListBoxes();
            ActualizarEspaciosLibres();

            textBox1.Text = "";
            TextBoxColor.Text = "";
            TextBoxModelo.Text = "";
        }

        private void TextBoxModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBoxColor_TextChanged(object sender, EventArgs e)
        {

        }

        private void LabelColor_Click(object sender, EventArgs e)
        {

        }

        private void LabelNumPlaca_Click(object sender, EventArgs e)
        {

        }

        private void LabelModelo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BotonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonreporte_Click(object sender, EventArgs e)
        {
            if (ingresos.Count == 0)
            {
                MessageBox.Show("No hay ingresos registrados aún.");
                return;
            }
            decimal total = ingresos.Sum();
            decimal promedio = ingresos.Average();
            int autos = ingresos.Count;

            MessageBox.Show($"REPORTE DE INGRESOS\n\n" +
                $"Autos que salieron: {autos}\n" +
                $"Total ingresos: ${total:0.00}\n" +
                $"Promedio por auto: ${promedio:0.00}", "Reporte de ingresos");
        }
    }
}
