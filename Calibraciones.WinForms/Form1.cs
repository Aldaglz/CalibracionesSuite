using Calibraciones.Domain;
using Calibraciones.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calibraciones.WinForms
{
    public partial class Form1 : Form
    {

        private readonly ServicioCalibracion _servicio;

        public Form1(ServicioCalibracion servicio)
        {
            InitializeComponent();
            _servicio = servicio;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarCola();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtTipo.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
        }


        private void ActualizarCola()
        {
            // Mostrar los pendientes actuales
            var snapshotProp = _servicio.GetType()
                .GetField("_cola", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .GetValue(_servicio);

            var snapshot = (snapshotProp as IQueueInstrumentos)?.Snapshot();

            dgvCola.DataSource = snapshot?.Select(i => new
            {
                i.Id,
                i.Nombre,
                i.Marca,
                i.Modelo,
                i.EstadoCalibracion
            }).ToList();
        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            try
            {
                var i = new Instrumento
                {
                    Id = txtId.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Tipo = txtTipo.Text.Trim(),
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim()
                };

                _servicio.RegistrarInstrumento(i);
                MessageBox.Show("Instrumento registrado correctamente.", "Éxito");
                LimpiarCampos();
                ActualizarCola();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void label1_Click(object sender, EventArgs e) //no usar
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e) // no usar
        {

        }

        private void button1_Click(object sender, EventArgs e)
        { //procesar siguente
            var res = _servicio.ProcesarSiguiente();
            MessageBox.Show(res == 0 ? "Sin pendientes." : "Instrumento procesado.");
            ActualizarCola();
        }

        private void btnProcesarTodo_Click(object sender, EventArgs e)
        {
            var total = _servicio.ProcesarTodos();
            MessageBox.Show($"Se procesaron {total} instrumentos.", "Completado");
            ActualizarCola();
        }

        private void btnConsultar_Click_1(object sender, EventArgs e)
        {
            var id = txtConsultaId.Text.Trim();
            var eventos = _servicio.ConsultarHistorial(id).ToList();

            lstHistorial.Items.Clear();
            if (eventos.Count == 0)
                lstHistorial.Items.Add("No encontrado");
            else
                lstHistorial.Items.AddRange(eventos.ToArray());
        }

        private void btnReporte_Click_1(object sender, EventArgs e)
        {
            var (pend, proc) = _servicio.GenerarResumen();
            lblPendientes.Text = $"Pendientes: {pend}";
            lblProcesados.Text = $"Procesados: {proc}";
        }
    }
}


