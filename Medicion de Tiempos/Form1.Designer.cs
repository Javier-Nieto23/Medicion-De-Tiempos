namespace Medicion_de_Tiempos
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ClienteCmb = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TipoOperacion = new System.Windows.Forms.ComboBox();
            this.NotasTextbox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.AgenteCmb = new System.Windows.Forms.ComboBox();
            this.HoraInicioAuto = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.HoraFinAuto = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.GridOperaciones = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker3 = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.HoraClasiInicioAuto = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.dateTimePicker4 = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.HoraClasiFinAuto = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Borrarbtn = new System.Windows.Forms.Button();
            this.Subirbtn = new System.Windows.Forms.Button();
            this.Editarbtn = new System.Windows.Forms.Button();
            this.GuardarCambiosbtn = new System.Windows.Forms.Button();
            this.TimpTotal = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.NewUser = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ExcelBtn = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GridOperaciones)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // ClienteCmb
            // 
            this.ClienteCmb.FormattingEnabled = true;
            this.ClienteCmb.Location = new System.Drawing.Point(4, 91);
            this.ClienteCmb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ClienteCmb.Name = "ClienteCmb";
            this.ClienteCmb.Size = new System.Drawing.Size(170, 21);
            this.ClienteCmb.TabIndex = 1;
            this.ClienteCmb.SelectedIndexChanged += new System.EventHandler(this.ClienteCmb_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 76);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 193);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tipo de operacion";
            // 
            // TipoOperacion
            // 
            this.TipoOperacion.FormattingEnabled = true;
            this.TipoOperacion.Location = new System.Drawing.Point(4, 209);
            this.TipoOperacion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.TipoOperacion.Name = "TipoOperacion";
            this.TipoOperacion.Size = new System.Drawing.Size(92, 21);
            this.TipoOperacion.TabIndex = 3;
            // 
            // NotasTextbox
            // 
            this.NotasTextbox.Location = new System.Drawing.Point(7, 268);
            this.NotasTextbox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NotasTextbox.Multiline = true;
            this.NotasTextbox.Name = "NotasTextbox";
            this.NotasTextbox.Size = new System.Drawing.Size(186, 65);
            this.NotasTextbox.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 253);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Nota";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 139);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Agente ";
            // 
            // AgenteCmb
            // 
            this.AgenteCmb.FormattingEnabled = true;
            this.AgenteCmb.Location = new System.Drawing.Point(4, 154);
            this.AgenteCmb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.AgenteCmb.Name = "AgenteCmb";
            this.AgenteCmb.Size = new System.Drawing.Size(159, 21);
            this.AgenteCmb.TabIndex = 8;
            this.AgenteCmb.SelectedIndexChanged += new System.EventHandler(this.AgenteCmb_SelectedIndexChanged);
            // 
            // HoraInicioAuto
            // 
            this.HoraInicioAuto.Location = new System.Drawing.Point(272, 40);
            this.HoraInicioAuto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.HoraInicioAuto.Name = "HoraInicioAuto";
            this.HoraInicioAuto.Size = new System.Drawing.Size(112, 33);
            this.HoraInicioAuto.TabIndex = 10;
            this.HoraInicioAuto.Text = "Capturar Automatico";
            this.HoraInicioAuto.UseVisualStyleBackColor = true;
            this.HoraInicioAuto.Click += new System.EventHandler(this.HoraInicioAuto_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(201, 50);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Tiempo Inicio";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(234, 100);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.ShowUpDown = true;
            this.dateTimePicker1.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker1.TabIndex = 14;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(301, 84);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "O";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(301, 199);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(15, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "O";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker2.Location = new System.Drawing.Point(234, 214);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.ShowUpDown = true;
            this.dateTimePicker2.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker2.TabIndex = 18;
            this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(211, 164);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "Tiempo Fin";
            // 
            // HoraFinAuto
            // 
            this.HoraFinAuto.Location = new System.Drawing.Point(272, 154);
            this.HoraFinAuto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.HoraFinAuto.Name = "HoraFinAuto";
            this.HoraFinAuto.Size = new System.Drawing.Size(112, 33);
            this.HoraFinAuto.TabIndex = 16;
            this.HoraFinAuto.Text = "Capturar Automatico";
            this.HoraFinAuto.UseVisualStyleBackColor = true;
            this.HoraFinAuto.Click += new System.EventHandler(this.HoraFinAuto_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(232, 253);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(72, 13);
            this.label11.TabIndex = 21;
            this.label11.Text = "Tiempo Total:";
            // 
            // GridOperaciones
            // 
            this.GridOperaciones.AllowUserToAddRows = false;
            this.GridOperaciones.AllowUserToDeleteRows = false;
            this.GridOperaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridOperaciones.Location = new System.Drawing.Point(9, 25);
            this.GridOperaciones.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GridOperaciones.MultiSelect = false;
            this.GridOperaciones.Name = "GridOperaciones";
            this.GridOperaciones.ReadOnly = true;
            this.GridOperaciones.RowHeadersWidth = 51;
            this.GridOperaciones.RowTemplate.Height = 24;
            this.GridOperaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridOperaciones.Size = new System.Drawing.Size(1202, 197);
            this.GridOperaciones.TabIndex = 23;
            this.GridOperaciones.SelectionChanged += new System.EventHandler(this.GridOperaciones_SelectionChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(506, 84);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 13);
            this.label3.TabIndex = 27;
            this.label3.Text = "O";
            // 
            // dateTimePicker3
            // 
            this.dateTimePicker3.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker3.Location = new System.Drawing.Point(440, 100);
            this.dateTimePicker3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker3.Name = "dateTimePicker3";
            this.dateTimePicker3.ShowUpDown = true;
            this.dateTimePicker3.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker3.TabIndex = 26;
            this.dateTimePicker3.ValueChanged += new System.EventHandler(this.dateTimePicker3_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(406, 50);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 25;
            this.label6.Text = "Tiempo Inicio";
            // 
            // HoraClasiInicioAuto
            // 
            this.HoraClasiInicioAuto.Location = new System.Drawing.Point(477, 40);
            this.HoraClasiInicioAuto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.HoraClasiInicioAuto.Name = "HoraClasiInicioAuto";
            this.HoraClasiInicioAuto.Size = new System.Drawing.Size(112, 33);
            this.HoraClasiInicioAuto.TabIndex = 24;
            this.HoraClasiInicioAuto.Text = "Capturar Automatico";
            this.HoraClasiInicioAuto.UseVisualStyleBackColor = true;
            this.HoraClasiInicioAuto.Click += new System.EventHandler(this.HoraClasiInicioAuto_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(506, 199);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(15, 13);
            this.label12.TabIndex = 31;
            this.label12.Text = "O";
            // 
            // dateTimePicker4
            // 
            this.dateTimePicker4.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker4.Location = new System.Drawing.Point(440, 214);
            this.dateTimePicker4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker4.Name = "dateTimePicker4";
            this.dateTimePicker4.ShowUpDown = true;
            this.dateTimePicker4.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker4.TabIndex = 30;
            this.dateTimePicker4.ValueChanged += new System.EventHandler(this.dateTimePicker4_ValueChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(416, 164);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(59, 13);
            this.label13.TabIndex = 29;
            this.label13.Text = "Tiempo Fin";
            // 
            // HoraClasiFinAuto
            // 
            this.HoraClasiFinAuto.Location = new System.Drawing.Point(477, 154);
            this.HoraClasiFinAuto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.HoraClasiFinAuto.Name = "HoraClasiFinAuto";
            this.HoraClasiFinAuto.Size = new System.Drawing.Size(112, 33);
            this.HoraClasiFinAuto.TabIndex = 28;
            this.HoraClasiFinAuto.Text = "Capturar Automatico";
            this.HoraClasiFinAuto.UseVisualStyleBackColor = true;
            this.HoraClasiFinAuto.Click += new System.EventHandler(this.HoraClasiFinAuto_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.Borrarbtn);
            this.groupBox1.Controls.Add(this.Subirbtn);
            this.groupBox1.Controls.Add(this.Editarbtn);
            this.groupBox1.Controls.Add(this.GuardarCambiosbtn);
            this.groupBox1.Controls.Add(this.TimpTotal);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.ClienteCmb);
            this.groupBox1.Controls.Add(this.dateTimePicker4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.TipoOperacion);
            this.groupBox1.Controls.Add(this.HoraClasiFinAuto);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.NotasTextbox);
            this.groupBox1.Controls.Add(this.dateTimePicker3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.AgenteCmb);
            this.groupBox1.Controls.Add(this.HoraClasiInicioAuto);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.HoraInicioAuto);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.HoraFinAuto);
            this.groupBox1.Controls.Add(this.dateTimePicker2);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Location = new System.Drawing.Point(11, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(738, 345);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // Borrarbtn
            // 
            this.Borrarbtn.Location = new System.Drawing.Point(496, 292);
            this.Borrarbtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Borrarbtn.Name = "Borrarbtn";
            this.Borrarbtn.Size = new System.Drawing.Size(93, 41);
            this.Borrarbtn.TabIndex = 37;
            this.Borrarbtn.Text = "Nuevo";
            this.Borrarbtn.UseVisualStyleBackColor = true;
            this.Borrarbtn.Click += new System.EventHandler(this.Borrarbtn_Click);
            // 
            // Subirbtn
            // 
            this.Subirbtn.Location = new System.Drawing.Point(604, 292);
            this.Subirbtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Subirbtn.Name = "Subirbtn";
            this.Subirbtn.Size = new System.Drawing.Size(93, 41);
            this.Subirbtn.TabIndex = 36;
            this.Subirbtn.Text = "Subir";
            this.Subirbtn.UseVisualStyleBackColor = true;
            this.Subirbtn.Click += new System.EventHandler(this.Subirbtn_Click);
            // 
            // Editarbtn
            // 
            this.Editarbtn.Location = new System.Drawing.Point(280, 292);
            this.Editarbtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Editarbtn.Name = "Editarbtn";
            this.Editarbtn.Size = new System.Drawing.Size(93, 41);
            this.Editarbtn.TabIndex = 38;
            this.Editarbtn.Text = "Editar";
            this.Editarbtn.UseVisualStyleBackColor = true;
            this.Editarbtn.Click += new System.EventHandler(this.Editarbtn_Click);
            // 
            // GuardarCambiosbtn
            // 
            this.GuardarCambiosbtn.Location = new System.Drawing.Point(388, 292);
            this.GuardarCambiosbtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GuardarCambiosbtn.Name = "GuardarCambiosbtn";
            this.GuardarCambiosbtn.Size = new System.Drawing.Size(93, 41);
            this.GuardarCambiosbtn.TabIndex = 39;
            this.GuardarCambiosbtn.Text = "Guardar Cambios";
            this.GuardarCambiosbtn.UseVisualStyleBackColor = true;
            this.GuardarCambiosbtn.Visible = false;
            this.GuardarCambiosbtn.Click += new System.EventHandler(this.GuardarCambiosbtn_Click);
            // 
            // TimpTotal
            // 
            this.TimpTotal.AutoSize = true;
            this.TimpTotal.Location = new System.Drawing.Point(269, 271);
            this.TimpTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TimpTotal.Name = "TimpTotal";
            this.TimpTotal.Size = new System.Drawing.Size(41, 13);
            this.TimpTotal.TabIndex = 35;
            this.TimpTotal.Text = "label17";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(475, 14);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(137, 13);
            this.label16.TabIndex = 34;
            this.label16.Text = "Registro Timp. Clasificacion";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(269, 14);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(127, 13);
            this.label15.TabIndex = 33;
            this.label15.Text = "Registro Timp. Operacion";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(4, 17);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(169, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // NewUser
            // 
            this.NewUser.Location = new System.Drawing.Point(380, 20);
            this.NewUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NewUser.Name = "NewUser";
            this.NewUser.Size = new System.Drawing.Size(91, 46);
            this.NewUser.TabIndex = 38;
            this.NewUser.Text = "Crear un usuario";
            this.NewUser.UseVisualStyleBackColor = true;
            this.NewUser.Click += new System.EventHandler(this.NewUser_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.GridOperaciones);
            this.groupBox2.Location = new System.Drawing.Point(11, 360);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(1242, 258);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // ExcelBtn
            // 
            this.ExcelBtn.Location = new System.Drawing.Point(371, 297);
            this.ExcelBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ExcelBtn.Name = "ExcelBtn";
            this.ExcelBtn.Size = new System.Drawing.Size(100, 36);
            this.ExcelBtn.TabIndex = 24;
            this.ExcelBtn.Text = "Exportar a Excel";
            this.ExcelBtn.UseVisualStyleBackColor = true;
            this.ExcelBtn.Click += new System.EventHandler(this.ExcelBtn_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.ExcelBtn);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.pictureBox2);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.NewUser);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Location = new System.Drawing.Point(768, 10);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Size = new System.Drawing.Size(485, 345);
            this.groupBox3.TabIndex = 39;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(18, 154);
            this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(108, 13);
            this.label21.TabIndex = 45;
            this.label21.Text = "Operaciones Totales:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(143, 50);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(26, 13);
            this.label20.TabIndex = 44;
            this.label20.Text = "Rol:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(139, 24);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(46, 13);
            this.label19.TabIndex = 43;
            this.label19.Text = "Usuario:";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Medicion_de_Tiempos.Properties.Resources.free_user_icon_3296_thumb;
            this.pictureBox2.Location = new System.Drawing.Point(20, 17);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 97);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 41;
            this.pictureBox2.TabStop = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(128, 154);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(41, 13);
            this.label17.TabIndex = 40;
            this.label17.Text = "label17";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(182, 24);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 13);
            this.label14.TabIndex = 39;
            this.label14.Text = "label14";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(171, 50);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(41, 13);
            this.label18.TabIndex = 42;
            this.label18.Text = "label18";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 626);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(754, 576);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medidor de Operacion de Tacna";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridOperaciones)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox ClienteCmb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox TipoOperacion;
        private System.Windows.Forms.TextBox NotasTextbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox AgenteCmb;
        private System.Windows.Forms.Button HoraInicioAuto;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button HoraFinAuto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView GridOperaciones;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button HoraClasiInicioAuto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dateTimePicker4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button HoraClasiFinAuto;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label TimpTotal;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button Borrarbtn;
        private System.Windows.Forms.Button Subirbtn;
        private System.Windows.Forms.Button Editarbtn;
        private System.Windows.Forms.Button GuardarCambiosbtn;
        private System.Windows.Forms.Button ExcelBtn;
        private System.Windows.Forms.Button NewUser;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
    }
}

