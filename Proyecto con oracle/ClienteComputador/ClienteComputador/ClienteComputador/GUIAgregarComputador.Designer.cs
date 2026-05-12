namespace ClienteComputador
{
    partial class GUIAgregarComputador
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblEstado = new Label();
            txtEstado = new TextBox();
            lblPortatil = new Label();
            chkPortatil = new CheckBox();
            lblCosto = new Label();
            txtCosto = new TextBox();
            lblSeparador = new Label();
            lblPericosSeccion = new Label();
            lblNombrePeriferico = new Label();
            txtNombrePeriferico = new TextBox();
            lblTipoPeriferico = new Label();
            cmbTipoPeriferico = new ComboBox();
            btnAgregarPeriferico = new Button();
            btnQuitarPeriferico = new Button();
            dgvPerifericos = new DataGridView();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)(dgvPerifericos)).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(70, 130, 180);
            lblTitulo.Location = new Point(12, 10);
            lblTitulo.Size = new Size(450, 30);
            lblTitulo.Text = "Agregar Computador";

            // lblCodigo
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 55);
            lblCodigo.Text = "Codigo:";

            // txtCodigo
            txtCodigo.Location = new Point(120, 52);
            txtCodigo.Size = new Size(120, 23);

            // lblMarca
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(12, 87);
            lblMarca.Text = "Marca:";

            // txtMarca
            txtMarca.Location = new Point(120, 84);
            txtMarca.Size = new Size(200, 23);

            // lblFecha
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 119);
            lblFecha.Text = "Fecha Fabricacion:";

            // dtpFecha
            dtpFecha.Location = new Point(120, 116);
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.Format = DateTimePickerFormat.Short;

            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(12, 151);
            lblEstado.Text = "Estado:";

            // txtEstado
            txtEstado.Location = new Point(120, 148);
            txtEstado.Size = new Size(150, 23);

            // lblPortatil
            lblPortatil.AutoSize = true;
            lblPortatil.Location = new Point(12, 183);
            lblPortatil.Text = "Es portatil:";

            // chkPortatil
            chkPortatil.Location = new Point(120, 181);
            chkPortatil.Size = new Size(20, 20);

            // lblCosto
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(12, 215);
            lblCosto.Text = "Costo Mant.:";

            // txtCosto
            txtCosto.Location = new Point(120, 212);
            txtCosto.Size = new Size(150, 23);

            // lblSeparador
            lblSeparador.BorderStyle = BorderStyle.Fixed3D;
            lblSeparador.Location = new Point(12, 248);
            lblSeparador.Size = new Size(520, 2);

            // lblPericosSeccion
            lblPericosSeccion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPericosSeccion.Location = new Point(12, 258);
            lblPericosSeccion.Text = "Perifericos del Computador";
            lblPericosSeccion.Size = new Size(250, 22);

            // lblNombrePeriferico
            lblNombrePeriferico.AutoSize = true;
            lblNombrePeriferico.Location = new Point(12, 290);
            lblNombrePeriferico.Text = "Nombre:";

            // txtNombrePeriferico
            txtNombrePeriferico.Location = new Point(120, 287);
            txtNombrePeriferico.Size = new Size(180, 23);
            txtNombrePeriferico.PlaceholderText = "Ej: Teclado mecanico";

            // lblTipoPeriferico
            lblTipoPeriferico.AutoSize = true;
            lblTipoPeriferico.Location = new Point(312, 290);
            lblTipoPeriferico.Text = "Tipo:";

            // cmbTipoPeriferico
            cmbTipoPeriferico.Location = new Point(360, 287);
            cmbTipoPeriferico.Size = new Size(120, 23);
            cmbTipoPeriferico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoPeriferico.Items.AddRange(new object[] { "Entrada", "Salida", "Almacenamiento", "Otro" });
            cmbTipoPeriferico.SelectedIndex = 0;

            // btnAgregarPeriferico
            btnAgregarPeriferico.Text = "Agregar";
            btnAgregarPeriferico.Location = new Point(490, 285);
            btnAgregarPeriferico.Size = new Size(70, 25);
            btnAgregarPeriferico.BackColor = Color.FromArgb(40, 167, 69);
            btnAgregarPeriferico.ForeColor = Color.White;
            btnAgregarPeriferico.Click += new EventHandler(this.btnAgregarPeriferico_Click);

            // dgvPerifericos
            dgvPerifericos.Location = new Point(12, 320);
            dgvPerifericos.Size = new Size(548, 130);
            dgvPerifericos.ReadOnly = true;
            dgvPerifericos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerifericos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPerifericos.AllowUserToAddRows = false;

            // btnQuitarPeriferico
            btnQuitarPeriferico.Text = "Quitar seleccionado";
            btnQuitarPeriferico.Location = new Point(12, 458);
            btnQuitarPeriferico.Size = new Size(150, 25);
            btnQuitarPeriferico.BackColor = Color.FromArgb(220, 53, 69);
            btnQuitarPeriferico.ForeColor = Color.White;
            btnQuitarPeriferico.Click += new EventHandler(this.btnQuitarPeriferico_Click);

            // btnGuardar
            btnGuardar.Text = "Guardar Computador";
            btnGuardar.Location = new Point(12, 495);
            btnGuardar.Size = new Size(160, 30);
            btnGuardar.BackColor = Color.FromArgb(15, 52, 96);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

            // btnCancelar
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(182, 495);
            btnCancelar.Size = new Size(80, 30);
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            // Form
            this.Text = "Agregar Computador";
            this.Size = new Size(580, 580);
            this.Controls.AddRange(new Control[] {
                lblTitulo, lblCodigo, txtCodigo, lblMarca, txtMarca,
                lblFecha, dtpFecha, lblEstado, txtEstado,
                lblPortatil, chkPortatil, lblCosto, txtCosto,
                lblSeparador, lblPericosSeccion,
                lblNombrePeriferico, txtNombrePeriferico,
                lblTipoPeriferico, cmbTipoPeriferico, btnAgregarPeriferico,
                dgvPerifericos, btnQuitarPeriferico,
                btnGuardar, btnCancelar
            });

            ((System.ComponentModel.ISupportInitialize)(dgvPerifericos)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblMarca;
        private TextBox txtMarca;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblEstado;
        private TextBox txtEstado;
        private Label lblPortatil;
        private CheckBox chkPortatil;
        private Label lblCosto;
        private TextBox txtCosto;
        private Label lblSeparador;
        private Label lblPericosSeccion;
        private Label lblNombrePeriferico;
        private TextBox txtNombrePeriferico;
        private Label lblTipoPeriferico;
        private ComboBox cmbTipoPeriferico;
        private Button btnAgregarPeriferico;
        private Button btnQuitarPeriferico;
        private DataGridView dgvPerifericos;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
