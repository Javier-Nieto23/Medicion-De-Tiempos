using System;
using System.Windows.Forms;

namespace Medicion_de_Tiempos
{
    public partial class EditarCamposForm : Form
    {
        public bool EditarCliente { get; private set; }
        public bool EditarAgente { get; private set; }
        public bool EditarTipoOperacion { get; private set; }
        public bool EditarTiempoInicio { get; private set; }
        public bool EditarTiempoInicioClasificacion { get; private set; }
        public bool EditarTiempoFinClasificacion { get; private set; }
        public bool EditarTiempoFin { get; private set; }
        public bool EditarNotas { get; private set; }

        private CheckBox chkCliente;
        private CheckBox chkAgente;
        private CheckBox chkTipoOperacion;
        private CheckBox chkTiempoInicio;
        private CheckBox chkTiempoInicioClasif;
        private CheckBox chkTiempoFinClasif;
        private CheckBox chkTiempoFin;
        private CheckBox chkNotas;
        private Button btnAceptar;
        private Button btnCancelar;

        public EditarCamposForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.chkCliente = new CheckBox();
            this.chkAgente = new CheckBox();
            this.chkTipoOperacion = new CheckBox();
            this.chkTiempoInicio = new CheckBox();
            this.chkTiempoInicioClasif = new CheckBox();
            this.chkTiempoFinClasif = new CheckBox();
            this.chkTiempoFin = new CheckBox();
            this.chkNotas = new CheckBox();
            this.btnAceptar = new Button();
            this.btnCancelar = new Button();

            this.SuspendLayout();

            // chkCliente
            this.chkCliente.AutoSize = true;
            this.chkCliente.Location = new System.Drawing.Point(20, 20);
            this.chkCliente.Name = "chkCliente";
            this.chkCliente.Size = new System.Drawing.Size(60, 17);
            this.chkCliente.TabIndex = 0;
            this.chkCliente.Text = "Cliente";
            this.chkCliente.UseVisualStyleBackColor = true;

            // chkAgente
            this.chkAgente.AutoSize = true;
            this.chkAgente.Location = new System.Drawing.Point(20, 50);
            this.chkAgente.Name = "chkAgente";
            this.chkAgente.Size = new System.Drawing.Size(62, 17);
            this.chkAgente.TabIndex = 1;
            this.chkAgente.Text = "Agente";
            this.chkAgente.UseVisualStyleBackColor = true;

            // chkTipoOperacion
            this.chkTipoOperacion.AutoSize = true;
            this.chkTipoOperacion.Location = new System.Drawing.Point(20, 80);
            this.chkTipoOperacion.Name = "chkTipoOperacion";
            this.chkTipoOperacion.Size = new System.Drawing.Size(120, 17);
            this.chkTipoOperacion.TabIndex = 2;
            this.chkTipoOperacion.Text = "Tipo de Operación";
            this.chkTipoOperacion.UseVisualStyleBackColor = true;

            // chkTiempoInicio
            this.chkTiempoInicio.AutoSize = true;
            this.chkTiempoInicio.Location = new System.Drawing.Point(20, 110);
            this.chkTiempoInicio.Name = "chkTiempoInicio";
            this.chkTiempoInicio.Size = new System.Drawing.Size(93, 17);
            this.chkTiempoInicio.TabIndex = 3;
            this.chkTiempoInicio.Text = "Tiempo Inicio";
            this.chkTiempoInicio.UseVisualStyleBackColor = true;

            // chkTiempoInicioClasif
            this.chkTiempoInicioClasif.AutoSize = true;
            this.chkTiempoInicioClasif.Location = new System.Drawing.Point(20, 140);
            this.chkTiempoInicioClasif.Name = "chkTiempoInicioClasif";
            this.chkTiempoInicioClasif.Size = new System.Drawing.Size(170, 17);
            this.chkTiempoInicioClasif.TabIndex = 4;
            this.chkTiempoInicioClasif.Text = "Tiempo Inicio Clasificación";
            this.chkTiempoInicioClasif.UseVisualStyleBackColor = true;

            // chkTiempoFinClasif
            this.chkTiempoFinClasif.AutoSize = true;
            this.chkTiempoFinClasif.Location = new System.Drawing.Point(20, 170);
            this.chkTiempoFinClasif.Name = "chkTiempoFinClasif";
            this.chkTiempoFinClasif.Size = new System.Drawing.Size(160, 17);
            this.chkTiempoFinClasif.TabIndex = 5;
            this.chkTiempoFinClasif.Text = "Tiempo Fin Clasificación";
            this.chkTiempoFinClasif.UseVisualStyleBackColor = true;

            // chkTiempoFin
            this.chkTiempoFin.AutoSize = true;
            this.chkTiempoFin.Location = new System.Drawing.Point(20, 200);
            this.chkTiempoFin.Name = "chkTiempoFin";
            this.chkTiempoFin.Size = new System.Drawing.Size(83, 17);
            this.chkTiempoFin.TabIndex = 6;
            this.chkTiempoFin.Text = "Tiempo Fin";
            this.chkTiempoFin.UseVisualStyleBackColor = true;

            // chkNotas
            this.chkNotas.AutoSize = true;
            this.chkNotas.Location = new System.Drawing.Point(20, 230);
            this.chkNotas.Name = "chkNotas";
            this.chkNotas.Size = new System.Drawing.Size(56, 17);
            this.chkNotas.TabIndex = 7;
            this.chkNotas.Text = "Notas";
            this.chkNotas.UseVisualStyleBackColor = true;

            // btnAceptar
            this.btnAceptar.Location = new System.Drawing.Point(30, 270);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(100, 30);
            this.btnAceptar.TabIndex = 8;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new EventHandler(this.btnAceptar_Click);

            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(150, 270);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 30);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            // EditarCamposForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(280, 320);
            this.Controls.Add(this.chkCliente);
            this.Controls.Add(this.chkAgente);
            this.Controls.Add(this.chkTipoOperacion);
            this.Controls.Add(this.chkTiempoInicio);
            this.Controls.Add(this.chkTiempoInicioClasif);
            this.Controls.Add(this.chkTiempoFinClasif);
            this.Controls.Add(this.chkTiempoFin);
            this.Controls.Add(this.chkNotas);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditarCamposForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Seleccionar Campos a Editar";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Guardar las selecciones
            EditarCliente = chkCliente.Checked;
            EditarAgente = chkAgente.Checked;
            EditarTipoOperacion = chkTipoOperacion.Checked;
            EditarTiempoInicio = chkTiempoInicio.Checked;
            EditarTiempoInicioClasificacion = chkTiempoInicioClasif.Checked;
            EditarTiempoFinClasificacion = chkTiempoFinClasif.Checked;
            EditarTiempoFin = chkTiempoFin.Checked;
            EditarNotas = chkNotas.Checked;

            // Verificar que al menos un campo esté seleccionado
            if (!EditarCliente && !EditarAgente && !EditarTipoOperacion && 
                !EditarTiempoInicio && !EditarTiempoInicioClasificacion && 
                !EditarTiempoFinClasificacion && !EditarTiempoFin && !EditarNotas)
            {
                MessageBox.Show("Debe seleccionar al menos un campo para editar.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
