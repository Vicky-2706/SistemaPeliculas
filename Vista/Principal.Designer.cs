
namespace Vista
{
    partial class Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtBusqueda = new System.Windows.Forms.TextBox();
            this.BtnBuscar = new System.Windows.Forms.Button();
            this.grdPeliculas = new System.Windows.Forms.DataGridView();
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.BtnComedia = new System.Windows.Forms.Button();
            this.BtnCienciaFiccion = new System.Windows.Forms.Button();
            this.BtnAccion = new System.Windows.Forms.Button();
            this.BtnTerror = new System.Windows.Forms.Button();
            this.BtnDrama = new System.Windows.Forms.Button();
            this.BtnSuspenso = new System.Windows.Forms.Button();
            this.BtnRomance = new System.Windows.Forms.Button();
            this.BtnInfantil = new System.Windows.Forms.Button();
            this.BtnBelico = new System.Windows.Forms.Button();
            this.BtnCrimen = new System.Windows.Forms.Button();
            this.BtnX = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.lblBusque = new System.Windows.Forms.Label();
            this.MsAgregarPelicula = new System.Windows.Forms.MenuStrip();
            this.MIRegistros = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIPeliculas = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIGeneros = new System.Windows.Forms.ToolStripMenuItem();
            this.SMICaja = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIModificar = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIPelicula = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIGenero = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMICaja = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIBaja = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIBPelicula = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIBGenero = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIBCaja = new System.Windows.Forms.ToolStripMenuItem();
            this.MIAgregar = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIPelicula = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIGenero = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIAgCaja = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.grdPeliculas)).BeginInit();
            this.MsAgregarPelicula.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBusqueda
            // 
            this.txtBusqueda.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBusqueda.Location = new System.Drawing.Point(410, 125);
            this.txtBusqueda.Multiline = true;
            this.txtBusqueda.Name = "txtBusqueda";
            this.txtBusqueda.Size = new System.Drawing.Size(482, 31);
            this.txtBusqueda.TabIndex = 0;
            this.txtBusqueda.TextChanged += new System.EventHandler(this.txtBusqueda_TextChanged);
            this.txtBusqueda.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBusqueda_KeyPress);
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.BackColor = System.Drawing.Color.Turquoise;
            this.BtnBuscar.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnBuscar.FlatAppearance.BorderSize = 0;
            this.BtnBuscar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnBuscar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBuscar.Font = new System.Drawing.Font("Mongolian Baiti", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBuscar.Location = new System.Drawing.Point(911, 125);
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Size = new System.Drawing.Size(75, 31);
            this.BtnBuscar.TabIndex = 1;
            this.BtnBuscar.Text = "Buscar";
            this.BtnBuscar.UseVisualStyleBackColor = false;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // grdPeliculas
            // 
            this.grdPeliculas.AllowUserToAddRows = false;
            this.grdPeliculas.AllowUserToDeleteRows = false;
            this.grdPeliculas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.grdPeliculas.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.grdPeliculas.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.grdPeliculas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdPeliculas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.LightCyan;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdPeliculas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdPeliculas.ColumnHeadersHeight = 30;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdPeliculas.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdPeliculas.EnableHeadersVisualStyles = false;
            this.grdPeliculas.GridColor = System.Drawing.SystemColors.InfoText;
            this.grdPeliculas.Location = new System.Drawing.Point(207, 249);
            this.grdPeliculas.Name = "grdPeliculas";
            this.grdPeliculas.ReadOnly = true;
            this.grdPeliculas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdPeliculas.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.grdPeliculas.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.grdPeliculas.Size = new System.Drawing.Size(982, 444);
            this.grdPeliculas.TabIndex = 4;
            // 
            // lblBienvenido
            // 
            this.lblBienvenido.AutoSize = true;
            this.lblBienvenido.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenido.Location = new System.Drawing.Point(12, 42);
            this.lblBienvenido.Name = "lblBienvenido";
            this.lblBienvenido.Size = new System.Drawing.Size(84, 29);
            this.lblBienvenido.TabIndex = 6;
            this.lblBienvenido.Text = "Inicio";
            // 
            // BtnComedia
            // 
            this.BtnComedia.BackColor = System.Drawing.Color.Turquoise;
            this.BtnComedia.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnComedia.FlatAppearance.BorderSize = 0;
            this.BtnComedia.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnComedia.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnComedia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnComedia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnComedia.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnComedia.ForeColor = System.Drawing.Color.Black;
            this.BtnComedia.Location = new System.Drawing.Point(64, 185);
            this.BtnComedia.Name = "BtnComedia";
            this.BtnComedia.Size = new System.Drawing.Size(112, 30);
            this.BtnComedia.TabIndex = 7;
            this.BtnComedia.Text = "Comedia";
            this.BtnComedia.UseVisualStyleBackColor = false;
            this.BtnComedia.Click += new System.EventHandler(this.BtnComedia_Click);
            // 
            // BtnCienciaFiccion
            // 
            this.BtnCienciaFiccion.BackColor = System.Drawing.Color.Turquoise;
            this.BtnCienciaFiccion.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnCienciaFiccion.FlatAppearance.BorderSize = 0;
            this.BtnCienciaFiccion.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnCienciaFiccion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnCienciaFiccion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnCienciaFiccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCienciaFiccion.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCienciaFiccion.ForeColor = System.Drawing.Color.Black;
            this.BtnCienciaFiccion.Location = new System.Drawing.Point(182, 185);
            this.BtnCienciaFiccion.Name = "BtnCienciaFiccion";
            this.BtnCienciaFiccion.Size = new System.Drawing.Size(112, 30);
            this.BtnCienciaFiccion.TabIndex = 8;
            this.BtnCienciaFiccion.Text = "Ciencia ficcion";
            this.BtnCienciaFiccion.UseVisualStyleBackColor = false;
            this.BtnCienciaFiccion.Click += new System.EventHandler(this.BtnCienciaFiccion_Click);
            // 
            // BtnAccion
            // 
            this.BtnAccion.BackColor = System.Drawing.Color.Turquoise;
            this.BtnAccion.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnAccion.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnAccion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnAccion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnAccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAccion.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAccion.ForeColor = System.Drawing.Color.Black;
            this.BtnAccion.Location = new System.Drawing.Point(300, 185);
            this.BtnAccion.Name = "BtnAccion";
            this.BtnAccion.Size = new System.Drawing.Size(112, 30);
            this.BtnAccion.TabIndex = 9;
            this.BtnAccion.Text = "Accion";
            this.BtnAccion.UseVisualStyleBackColor = false;
            this.BtnAccion.Click += new System.EventHandler(this.BtnAccion_Click);
            // 
            // BtnTerror
            // 
            this.BtnTerror.AutoEllipsis = true;
            this.BtnTerror.BackColor = System.Drawing.Color.Turquoise;
            this.BtnTerror.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnTerror.FlatAppearance.BorderSize = 0;
            this.BtnTerror.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnTerror.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnTerror.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnTerror.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnTerror.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTerror.ForeColor = System.Drawing.Color.Black;
            this.BtnTerror.Location = new System.Drawing.Point(418, 185);
            this.BtnTerror.Name = "BtnTerror";
            this.BtnTerror.Size = new System.Drawing.Size(112, 30);
            this.BtnTerror.TabIndex = 10;
            this.BtnTerror.Tag = "2";
            this.BtnTerror.Text = "Terror";
            this.BtnTerror.UseVisualStyleBackColor = false;
            this.BtnTerror.Click += new System.EventHandler(this.BtnTerror_Click);
            // 
            // BtnDrama
            // 
            this.BtnDrama.BackColor = System.Drawing.Color.Turquoise;
            this.BtnDrama.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnDrama.FlatAppearance.BorderSize = 0;
            this.BtnDrama.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnDrama.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnDrama.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnDrama.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDrama.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDrama.ForeColor = System.Drawing.Color.Black;
            this.BtnDrama.Location = new System.Drawing.Point(536, 185);
            this.BtnDrama.Name = "BtnDrama";
            this.BtnDrama.Size = new System.Drawing.Size(112, 30);
            this.BtnDrama.TabIndex = 11;
            this.BtnDrama.Text = "Drama";
            this.BtnDrama.UseVisualStyleBackColor = false;
            this.BtnDrama.Click += new System.EventHandler(this.BtnDrama_Click);
            // 
            // BtnSuspenso
            // 
            this.BtnSuspenso.BackColor = System.Drawing.Color.Turquoise;
            this.BtnSuspenso.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnSuspenso.FlatAppearance.BorderSize = 0;
            this.BtnSuspenso.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnSuspenso.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnSuspenso.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnSuspenso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSuspenso.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSuspenso.ForeColor = System.Drawing.Color.Black;
            this.BtnSuspenso.Location = new System.Drawing.Point(654, 185);
            this.BtnSuspenso.Name = "BtnSuspenso";
            this.BtnSuspenso.Size = new System.Drawing.Size(112, 30);
            this.BtnSuspenso.TabIndex = 12;
            this.BtnSuspenso.Text = "Suspenso";
            this.BtnSuspenso.UseVisualStyleBackColor = false;
            this.BtnSuspenso.Click += new System.EventHandler(this.BtnSuspenso_Click);
            // 
            // BtnRomance
            // 
            this.BtnRomance.BackColor = System.Drawing.Color.Turquoise;
            this.BtnRomance.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnRomance.FlatAppearance.BorderSize = 0;
            this.BtnRomance.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnRomance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnRomance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnRomance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRomance.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRomance.ForeColor = System.Drawing.Color.Black;
            this.BtnRomance.Location = new System.Drawing.Point(772, 185);
            this.BtnRomance.Name = "BtnRomance";
            this.BtnRomance.Size = new System.Drawing.Size(112, 30);
            this.BtnRomance.TabIndex = 13;
            this.BtnRomance.Text = "Romance";
            this.BtnRomance.UseVisualStyleBackColor = false;
            this.BtnRomance.Click += new System.EventHandler(this.BtnRomance_Click);
            // 
            // BtnInfantil
            // 
            this.BtnInfantil.BackColor = System.Drawing.Color.Turquoise;
            this.BtnInfantil.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnInfantil.FlatAppearance.BorderSize = 0;
            this.BtnInfantil.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnInfantil.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnInfantil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnInfantil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnInfantil.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnInfantil.ForeColor = System.Drawing.Color.Black;
            this.BtnInfantil.Location = new System.Drawing.Point(890, 185);
            this.BtnInfantil.Name = "BtnInfantil";
            this.BtnInfantil.Size = new System.Drawing.Size(112, 30);
            this.BtnInfantil.TabIndex = 14;
            this.BtnInfantil.Text = "Infantil";
            this.BtnInfantil.UseVisualStyleBackColor = false;
            this.BtnInfantil.Click += new System.EventHandler(this.BtnInfantil_Click);
            // 
            // BtnBelico
            // 
            this.BtnBelico.BackColor = System.Drawing.Color.Turquoise;
            this.BtnBelico.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnBelico.FlatAppearance.BorderSize = 0;
            this.BtnBelico.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnBelico.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnBelico.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnBelico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBelico.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBelico.ForeColor = System.Drawing.Color.Black;
            this.BtnBelico.Location = new System.Drawing.Point(1008, 185);
            this.BtnBelico.Name = "BtnBelico";
            this.BtnBelico.Size = new System.Drawing.Size(112, 30);
            this.BtnBelico.TabIndex = 15;
            this.BtnBelico.Text = "Belico";
            this.BtnBelico.UseVisualStyleBackColor = false;
            this.BtnBelico.Click += new System.EventHandler(this.BtnBelico_Click);
            // 
            // BtnCrimen
            // 
            this.BtnCrimen.BackColor = System.Drawing.Color.Turquoise;
            this.BtnCrimen.FlatAppearance.BorderColor = System.Drawing.Color.Turquoise;
            this.BtnCrimen.FlatAppearance.BorderSize = 0;
            this.BtnCrimen.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.BtnCrimen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnCrimen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnCrimen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCrimen.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCrimen.ForeColor = System.Drawing.Color.Black;
            this.BtnCrimen.Location = new System.Drawing.Point(1126, 185);
            this.BtnCrimen.Name = "BtnCrimen";
            this.BtnCrimen.Size = new System.Drawing.Size(112, 30);
            this.BtnCrimen.TabIndex = 16;
            this.BtnCrimen.Text = "Crimen";
            this.BtnCrimen.UseVisualStyleBackColor = false;
            this.BtnCrimen.Click += new System.EventHandler(this.BtnCrimen_Click);
            // 
            // BtnX
            // 
            this.BtnX.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnX.Location = new System.Drawing.Point(1244, 185);
            this.BtnX.Name = "BtnX";
            this.BtnX.Size = new System.Drawing.Size(30, 30);
            this.BtnX.TabIndex = 17;
            this.BtnX.Text = "X";
            this.BtnX.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnX.UseVisualStyleBackColor = true;
            this.BtnX.Click += new System.EventHandler(this.BtnX_Click);
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(61, 219);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 20);
            this.lblError.TabIndex = 18;
            // 
            // lblBusque
            // 
            this.lblBusque.AutoSize = true;
            this.lblBusque.BackColor = System.Drawing.SystemColors.MenuBar;
            this.lblBusque.Font = new System.Drawing.Font("Mongolian Baiti", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusque.Location = new System.Drawing.Point(407, 106);
            this.lblBusque.Name = "lblBusque";
            this.lblBusque.Size = new System.Drawing.Size(289, 16);
            this.lblBusque.TabIndex = 21;
            this.lblBusque.Text = "Busque por nombre de la película o del actor";
            // 
            // MsAgregarPelicula
            // 
            this.MsAgregarPelicula.AutoSize = false;
            this.MsAgregarPelicula.BackColor = System.Drawing.Color.Turquoise;
            this.MsAgregarPelicula.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MsAgregarPelicula.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MIRegistros,
            this.MIAgregar});
            this.MsAgregarPelicula.Location = new System.Drawing.Point(0, 0);
            this.MsAgregarPelicula.Name = "MsAgregarPelicula";
            this.MsAgregarPelicula.Size = new System.Drawing.Size(1028, 30);
            this.MsAgregarPelicula.TabIndex = 22;
            this.MsAgregarPelicula.Text = "menuStrip1";
            // 
            // MIRegistros
            // 
            this.MIRegistros.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SMIPeliculas,
            this.SMIGeneros,
            this.SMICaja,
            this.SMIModificar,
            this.SMIBaja});
            this.MIRegistros.Name = "MIRegistros";
            this.MIRegistros.Size = new System.Drawing.Size(79, 26);
            this.MIRegistros.Text = "Registros";
            // 
            // SMIPeliculas
            // 
            this.SMIPeliculas.Name = "SMIPeliculas";
            this.SMIPeliculas.Size = new System.Drawing.Size(180, 22);
            this.SMIPeliculas.Text = "Películas";
            // 
            // SMIGeneros
            // 
            this.SMIGeneros.Name = "SMIGeneros";
            this.SMIGeneros.Size = new System.Drawing.Size(180, 22);
            this.SMIGeneros.Text = "Géneros";
            this.SMIGeneros.Click += new System.EventHandler(this.SMIGeneros_Click);
            // 
            // SMICaja
            // 
            this.SMICaja.Name = "SMICaja";
            this.SMICaja.Size = new System.Drawing.Size(180, 22);
            this.SMICaja.Text = "Cajas";
            this.SMICaja.Click += new System.EventHandler(this.SMICaja_Click);
            // 
            // SMIModificar
            // 
            this.SMIModificar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMIPelicula,
            this.TSMIGenero,
            this.TSMICaja});
            this.SMIModificar.Name = "SMIModificar";
            this.SMIModificar.Size = new System.Drawing.Size(180, 22);
            this.SMIModificar.Text = "Modificar";
            // 
            // TSMIPelicula
            // 
            this.TSMIPelicula.Name = "TSMIPelicula";
            this.TSMIPelicula.Size = new System.Drawing.Size(126, 22);
            this.TSMIPelicula.Text = "Película";
            // 
            // TSMIGenero
            // 
            this.TSMIGenero.Name = "TSMIGenero";
            this.TSMIGenero.Size = new System.Drawing.Size(126, 22);
            this.TSMIGenero.Text = "Género";
            // 
            // TSMICaja
            // 
            this.TSMICaja.Name = "TSMICaja";
            this.TSMICaja.Size = new System.Drawing.Size(126, 22);
            this.TSMICaja.Text = "Caja";
            // 
            // SMIBaja
            // 
            this.SMIBaja.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SMIBPelicula,
            this.SMIBGenero,
            this.SMIBCaja});
            this.SMIBaja.Name = "SMIBaja";
            this.SMIBaja.Size = new System.Drawing.Size(180, 22);
            this.SMIBaja.Text = "Dar de baja";
            // 
            // SMIBPelicula
            // 
            this.SMIBPelicula.Name = "SMIBPelicula";
            this.SMIBPelicula.Size = new System.Drawing.Size(126, 22);
            this.SMIBPelicula.Text = "Película";
            this.SMIBPelicula.Click += new System.EventHandler(this.SMIBPelicula_Click);
            // 
            // SMIBGenero
            // 
            this.SMIBGenero.Name = "SMIBGenero";
            this.SMIBGenero.Size = new System.Drawing.Size(126, 22);
            this.SMIBGenero.Text = "Género";
            // 
            // SMIBCaja
            // 
            this.SMIBCaja.Name = "SMIBCaja";
            this.SMIBCaja.Size = new System.Drawing.Size(126, 22);
            this.SMIBCaja.Text = "Caja";
            // 
            // MIAgregar
            // 
            this.MIAgregar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SMIPelicula,
            this.SMIGenero,
            this.TSMIAgCaja});
            this.MIAgregar.Name = "MIAgregar";
            this.MIAgregar.Size = new System.Drawing.Size(72, 26);
            this.MIAgregar.Text = "Agregar";
            // 
            // SMIPelicula
            // 
            this.SMIPelicula.Name = "SMIPelicula";
            this.SMIPelicula.Size = new System.Drawing.Size(126, 22);
            this.SMIPelicula.Text = "Película";
            this.SMIPelicula.Click += new System.EventHandler(this.SMIPelicula_Click);
            // 
            // SMIGenero
            // 
            this.SMIGenero.Name = "SMIGenero";
            this.SMIGenero.Size = new System.Drawing.Size(126, 22);
            this.SMIGenero.Text = "Género";
            // 
            // TSMIAgCaja
            // 
            this.TSMIAgCaja.Name = "TSMIAgCaja";
            this.TSMIAgCaja.Size = new System.Drawing.Size(126, 22);
            this.TSMIAgCaja.Text = "Caja";
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.ClientSize = new System.Drawing.Size(1028, 450);
            this.Controls.Add(this.MsAgregarPelicula);
            this.Controls.Add(this.lblBusque);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.BtnX);
            this.Controls.Add(this.BtnCrimen);
            this.Controls.Add(this.BtnBelico);
            this.Controls.Add(this.BtnInfantil);
            this.Controls.Add(this.BtnRomance);
            this.Controls.Add(this.BtnSuspenso);
            this.Controls.Add(this.BtnDrama);
            this.Controls.Add(this.BtnTerror);
            this.Controls.Add(this.BtnAccion);
            this.Controls.Add(this.BtnCienciaFiccion);
            this.Controls.Add(this.BtnComedia);
            this.Controls.Add(this.lblBienvenido);
            this.Controls.Add(this.grdPeliculas);
            this.Controls.Add(this.BtnBuscar);
            this.Controls.Add(this.txtBusqueda);
            this.Name = "Principal";
            this.Text = "Principal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Principal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdPeliculas)).EndInit();
            this.MsAgregarPelicula.ResumeLayout(false);
            this.MsAgregarPelicula.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.Button BtnBuscar;
        private System.Windows.Forms.DataGridView grdPeliculas;
        private System.Windows.Forms.Label lblBienvenido;
        private System.Windows.Forms.Button BtnComedia;
        private System.Windows.Forms.Button BtnCienciaFiccion;
        private System.Windows.Forms.Button BtnAccion;
        private System.Windows.Forms.Button BtnTerror;
        private System.Windows.Forms.Button BtnDrama;
        private System.Windows.Forms.Button BtnSuspenso;
        private System.Windows.Forms.Button BtnRomance;
        private System.Windows.Forms.Button BtnInfantil;
        private System.Windows.Forms.Button BtnBelico;
        private System.Windows.Forms.Button BtnCrimen;
        private System.Windows.Forms.Button BtnX;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblBusque;
        private System.Windows.Forms.MenuStrip MsAgregarPelicula;
        private System.Windows.Forms.ToolStripMenuItem MIRegistros;
        private System.Windows.Forms.ToolStripMenuItem SMIPeliculas;
        private System.Windows.Forms.ToolStripMenuItem SMIGeneros;
        private System.Windows.Forms.ToolStripMenuItem SMICaja;
        private System.Windows.Forms.ToolStripMenuItem SMIModificar;
        private System.Windows.Forms.ToolStripMenuItem TSMIPelicula;
        private System.Windows.Forms.ToolStripMenuItem TSMIGenero;
        private System.Windows.Forms.ToolStripMenuItem TSMICaja;
        private System.Windows.Forms.ToolStripMenuItem SMIBaja;
        private System.Windows.Forms.ToolStripMenuItem SMIBPelicula;
        private System.Windows.Forms.ToolStripMenuItem SMIBGenero;
        private System.Windows.Forms.ToolStripMenuItem SMIBCaja;
        private System.Windows.Forms.ToolStripMenuItem MIAgregar;
        private System.Windows.Forms.ToolStripMenuItem SMIPelicula;
        private System.Windows.Forms.ToolStripMenuItem SMIGenero;
        private System.Windows.Forms.ToolStripMenuItem TSMIAgCaja;
    }
}

