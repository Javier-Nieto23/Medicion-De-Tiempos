using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Medicion_de_Tiempos
{
    public class NewUserForm : Form
    {
        private TextBox txtName;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnCreate;
        private Button btnCancel;

        public NewUserForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox() { Left = 20, Top = 20, Width = 200 };
            this.txtPassword = new TextBox() { Left = 20, Top = 70, Width = 200, UseSystemPasswordChar = true };
            this.cmbRole = new ComboBox() { Left = 20, Top = 120, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            this.btnCreate = new Button() { Left = 20, Top = 170, Width = 90, Text = "Crear" };
            this.btnCancel = new Button() { Left = 130, Top = 170, Width = 90, Text = "Cancelar" };

            this.Text = "Crear usuario";
            this.ClientSize = new System.Drawing.Size(260, 220);

            var lbl1 = new Label() { Left = 20, Top = 0, Text = "Nombre de usuario" };
            var lbl2 = new Label() { Left = 20, Top = 50, Text = "Contraseña" };
            var lbl3 = new Label() { Left = 20, Top = 100, Text = "Rol" };

            this.Controls.Add(lbl1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(lbl2);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(lbl3);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnCancel);

            // example roles
            this.cmbRole.Items.Add("Admin");
            this.cmbRole.Items.Add("User");
            this.cmbRole.SelectedIndex = 1;

            this.btnCreate.Click += BtnCreate_Click;
            this.btnCancel.Click += (s, e) => this.Close();
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            var pass = txtPassword.Text;
            var role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DBHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol) VALUES (@u, @p, @r)";
                    cmd.Parameters.AddWithValue("@u", name);
                    cmd.Parameters.AddWithValue("@p", pass);
                    cmd.Parameters.AddWithValue("@r", role);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Usuario creado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
