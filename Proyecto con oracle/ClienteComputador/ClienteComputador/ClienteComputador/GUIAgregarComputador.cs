using RestSharp;

namespace ClienteComputador
{
    public partial class GUIAgregarComputador : Form
    {
        private List<Periferico> perifericos = new List<Periferico>();
        private int contadorLocal = 1;

        public GUIAgregarComputador()
        {
            InitializeComponent();
            this.CenterToScreen();
            ActualizarTabla();
        }

        private void btnAgregarPeriferico_Click(object sender, EventArgs e)
        {
            if (txtNombrePeriferico.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del periferico.", "Aviso");
                return;
            }

            var p = new Periferico
            {
                id = 0,
                nombre = txtNombrePeriferico.Text,
                tipo = cmbTipoPeriferico.Text,
                activo = true
            };
            contadorLocal++;
            perifericos.Add(p);
            txtNombrePeriferico.Text = "";
            ActualizarTabla();
        }

        private void btnQuitarPeriferico_Click(object sender, EventArgs e)
        {
            if (dgvPerifericos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un periferico para quitar.", "Aviso");
                return;
            }

            var p = (Periferico)dgvPerifericos.CurrentRow.DataBoundItem;
            perifericos.Remove(p);
            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            dgvPerifericos.DataSource = null;
            dgvPerifericos.DataSource = new List<Periferico>(perifericos);

            if (dgvPerifericos.Columns.Contains("activo"))
                dgvPerifericos.Columns["activo"].Visible = false;
            if (dgvPerifericos.Columns.Contains("id"))
                dgvPerifericos.Columns["id"].Visible = false;
            if (dgvPerifericos.Columns.Contains("ActivoStr"))
                dgvPerifericos.Columns["ActivoStr"].Visible = false;
            if (dgvPerifericos.Columns.Contains("nombre"))
                dgvPerifericos.Columns["nombre"].HeaderText = "Nombre";
            if (dgvPerifericos.Columns.Contains("tipo"))
                dgvPerifericos.Columns["tipo"].HeaderText = "Tipo";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtMarca.Text == "")
            {
                MessageBox.Show("El codigo y la marca son obligatorios.", "Aviso");
                return;
            }

            try
            {
                var client = new RestClient("http://localhost:8080");
                var request = new RestRequest("/computadores", Method.Post);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(new
                {
                    codigo = 0,
                    marca = txtMarca.Text,
                    fechaFabricacion = dtpFecha.Value.ToString("yyyy-MM-dd") + "T00:00:00",
                    estado = txtEstado.Text,
                    portatil = chkPortatil.Checked,
                    costoMantenimiento = double.Parse(txtCosto.Text),
                    perifericos = perifericos,
                    activo = true
                });

                var response = client.Execute(request);

                if (response.IsSuccessful)
                {
                    MessageBox.Show("Computador agregado correctamente.", "Exito");
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Error: " + response.StatusCode + "\n" + response.Content, "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtMarca.Text = "";
            txtEstado.Text = "";
            txtCosto.Text = "";
            chkPortatil.Checked = false;
            dtpFecha.Value = DateTime.Now;
            perifericos.Clear();
            contadorLocal = 1;
            ActualizarTabla();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
