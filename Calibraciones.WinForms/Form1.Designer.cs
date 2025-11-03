namespace Calibraciones.WinForms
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
            tabMain = new TabControl();
            Registrar = new TabPage();
            txtModelo = new TextBox();
            label5 = new Label();
            txtMarca = new TextBox();
            label4 = new Label();
            txtTipo = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            btnRegistrar = new Button();
            txtId = new TextBox();
            label1 = new Label();
            Cola = new TabPage();
            btnProcesarTodo = new Button();
            btnProcesarSiguiente = new Button();
            dgvCola = new DataGridView();
            Consulta = new TabPage();
            lstHistorial = new ListBox();
            btnConsultar = new Button();
            txtConsultaId = new TextBox();
            ID = new Label();
            Reporte = new TabPage();
            btnReporte = new Button();
            lblProcesados = new Label();
            lblPendientes = new Label();
            tabMain.SuspendLayout();
            Registrar.SuspendLayout();
            Cola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCola).BeginInit();
            Consulta.SuspendLayout();
            Reporte.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(Registrar);
            tabMain.Controls.Add(Cola);
            tabMain.Controls.Add(Consulta);
            tabMain.Controls.Add(Reporte);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1659, 676);
            tabMain.TabIndex = 0;
            // 
            // Registrar
            // 
            Registrar.Controls.Add(txtModelo);
            Registrar.Controls.Add(label5);
            Registrar.Controls.Add(txtMarca);
            Registrar.Controls.Add(label4);
            Registrar.Controls.Add(txtTipo);
            Registrar.Controls.Add(label3);
            Registrar.Controls.Add(txtNombre);
            Registrar.Controls.Add(label2);
            Registrar.Controls.Add(btnRegistrar);
            Registrar.Controls.Add(txtId);
            Registrar.Controls.Add(label1);
            Registrar.Location = new Point(4, 34);
            Registrar.Name = "Registrar";
            Registrar.Padding = new Padding(3);
            Registrar.Size = new Size(1651, 638);
            Registrar.TabIndex = 0;
            Registrar.Text = "Registrar";
            Registrar.UseVisualStyleBackColor = true;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(516, 539);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(150, 31);
            txtModelo.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(516, 486);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 9;
            label5.Text = "Modelo";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(516, 441);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(150, 31);
            txtMarca.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(516, 388);
            label4.Name = "label4";
            label4.Size = new Size(60, 25);
            label4.TabIndex = 7;
            label4.Text = "marca";
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(516, 336);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(150, 31);
            txtTipo.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(516, 283);
            label3.Name = "label3";
            label3.Size = new Size(44, 25);
            label3.TabIndex = 5;
            label3.Text = "tipo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(516, 230);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(516, 177);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 3;
            label2.Text = "Nombre";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(800, 103);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(112, 34);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click_1;
            // 
            // txtId
            // 
            txtId.Location = new Point(516, 109);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 31);
            txtId.TabIndex = 1;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(516, 56);
            label1.Name = "label1";
            label1.Size = new Size(30, 25);
            label1.TabIndex = 0;
            label1.Text = "ID";
            label1.Click += label1_Click;
            // 
            // Cola
            // 
            Cola.Controls.Add(btnProcesarTodo);
            Cola.Controls.Add(btnProcesarSiguiente);
            Cola.Controls.Add(dgvCola);
            Cola.Location = new Point(4, 34);
            Cola.Name = "Cola";
            Cola.Padding = new Padding(3);
            Cola.Size = new Size(1651, 638);
            Cola.TabIndex = 1;
            Cola.Text = "Cola";
            Cola.UseVisualStyleBackColor = true;
            // 
            // btnProcesarTodo
            // 
            btnProcesarTodo.Location = new Point(453, 259);
            btnProcesarTodo.Name = "btnProcesarTodo";
            btnProcesarTodo.Size = new Size(244, 34);
            btnProcesarTodo.TabIndex = 2;
            btnProcesarTodo.Text = "btnProcesarTodo";
            btnProcesarTodo.UseVisualStyleBackColor = true;
            btnProcesarTodo.Click += btnProcesarTodo_Click;
            // 
            // btnProcesarSiguiente
            // 
            btnProcesarSiguiente.Location = new Point(153, 259);
            btnProcesarSiguiente.Name = "btnProcesarSiguiente";
            btnProcesarSiguiente.Size = new Size(215, 34);
            btnProcesarSiguiente.TabIndex = 1;
            btnProcesarSiguiente.Text = "btnProcesarSiguiente";
            btnProcesarSiguiente.UseVisualStyleBackColor = true;
            btnProcesarSiguiente.Click += button1_Click;
            // 
            // dgvCola
            // 
            dgvCola.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCola.Dock = DockStyle.Top;
            dgvCola.Location = new Point(3, 3);
            dgvCola.Name = "dgvCola";
            dgvCola.RowHeadersWidth = 62;
            dgvCola.Size = new Size(1645, 225);
            dgvCola.TabIndex = 0;
            // 
            // Consulta
            // 
            Consulta.Controls.Add(lstHistorial);
            Consulta.Controls.Add(btnConsultar);
            Consulta.Controls.Add(txtConsultaId);
            Consulta.Controls.Add(ID);
            Consulta.Location = new Point(4, 34);
            Consulta.Name = "Consulta";
            Consulta.Padding = new Padding(3);
            Consulta.Size = new Size(1651, 638);
            Consulta.TabIndex = 2;
            Consulta.Text = "Consulta";
            Consulta.UseVisualStyleBackColor = true;
            // 
            // lstHistorial
            // 
            lstHistorial.FormattingEnabled = true;
            lstHistorial.ItemHeight = 25;
            lstHistorial.Location = new Point(875, 122);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(533, 129);
            lstHistorial.TabIndex = 3;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(620, 217);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(112, 34);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click_1;
            // 
            // txtConsultaId
            // 
            txtConsultaId.Location = new Point(620, 141);
            txtConsultaId.Name = "txtConsultaId";
            txtConsultaId.Size = new Size(150, 31);
            txtConsultaId.TabIndex = 1;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(620, 60);
            ID.Name = "ID";
            ID.Size = new Size(30, 25);
            ID.TabIndex = 0;
            ID.Text = "ID";
            // 
            // Reporte
            // 
            Reporte.Controls.Add(btnReporte);
            Reporte.Controls.Add(lblProcesados);
            Reporte.Controls.Add(lblPendientes);
            Reporte.Location = new Point(4, 34);
            Reporte.Name = "Reporte";
            Reporte.Padding = new Padding(3);
            Reporte.Size = new Size(1651, 638);
            Reporte.TabIndex = 3;
            Reporte.Text = "Reporte";
            Reporte.UseVisualStyleBackColor = true;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(684, 287);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(112, 34);
            btnReporte.TabIndex = 2;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click_1;
            // 
            // lblProcesados
            // 
            lblProcesados.AutoSize = true;
            lblProcesados.Location = new Point(807, 242);
            lblProcesados.Name = "lblProcesados";
            lblProcesados.Size = new Size(122, 25);
            lblProcesados.TabIndex = 1;
            lblProcesados.Text = "lblProcesados";
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Location = new Point(655, 242);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(116, 25);
            lblPendientes.TabIndex = 0;
            lblPendientes.Text = "lblPendientes";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1659, 676);
            Controls.Add(tabMain);
            Name = "Form1";
            Text = "Form1";
            tabMain.ResumeLayout(false);
            Registrar.ResumeLayout(false);
            Registrar.PerformLayout();
            Cola.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCola).EndInit();
            Consulta.ResumeLayout(false);
            Consulta.PerformLayout();
            Reporte.ResumeLayout(false);
            Reporte.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage Registrar;
        private TabPage Cola;
        private TabPage Consulta;
        private TabPage Reporte;
        private Button btnRegistrar;
        private TextBox txtId;
        private Label label1;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtModelo;
        private Label label5;
        private TextBox txtMarca;
        private Label label4;
        private TextBox txtTipo;
        private Label label3;
        private Button btnProcesarSiguiente;
        private DataGridView dgvCola;
        private Button btnProcesarTodo;
        private ListBox lstHistorial;
        private Button btnConsultar;
        private TextBox txtConsultaId;
        private Label ID;
        private Button btnReporte;
        private Label lblProcesados;
        private Label lblPendientes;
    }
}

