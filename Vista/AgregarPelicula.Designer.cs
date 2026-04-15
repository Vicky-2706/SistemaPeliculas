
namespace Vista
{
    partial class AgregarPelicula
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
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblAgregarCaja = new System.Windows.Forms.Label();
            this.lblAgregarActores = new System.Windows.Forms.Label();
            this.lblAgregarGeneros = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.clbGeneros = new System.Windows.Forms.CheckedListBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.lblActores = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtActores = new System.Windows.Forms.TextBox();
            this.cbCajas = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblUltimoId = new System.Windows.Forms.Label();
            this.lblAgregarPelicula = new System.Windows.Forms.Label();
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
            this.SMTBGenero = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIBCaja = new System.Windows.Forms.ToolStripMenuItem();
            this.MIAgregar = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIPelicula = new System.Windows.Forms.ToolStripMenuItem();
            this.SMIGenero = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIAgCaja = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.MsAgregarPelicula.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(4, 31);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(64, 16);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblAgregarCaja
            // 
            this.lblAgregarCaja.AutoSize = true;
            this.lblAgregarCaja.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgregarCaja.Location = new System.Drawing.Point(4, 73);
            this.lblAgregarCaja.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAgregarCaja.Name = "lblAgregarCaja";
            this.lblAgregarCaja.Size = new System.Drawing.Size(41, 16);
            this.lblAgregarCaja.TabIndex = 2;
            this.lblAgregarCaja.Text = "Caja:";
            // 
            // lblAgregarActores
            // 
            this.lblAgregarActores.AutoSize = true;
            this.lblAgregarActores.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgregarActores.Location = new System.Drawing.Point(4, 117);
            this.lblAgregarActores.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAgregarActores.Name = "lblAgregarActores";
            this.lblAgregarActores.Size = new System.Drawing.Size(61, 16);
            this.lblAgregarActores.TabIndex = 3;
            this.lblAgregarActores.Text = "Actores:";
            // 
            // lblAgregarGeneros
            // 
            this.lblAgregarGeneros.AutoSize = true;
            this.lblAgregarGeneros.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgregarGeneros.Location = new System.Drawing.Point(69, 323);
            this.lblAgregarGeneros.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAgregarGeneros.Name = "lblAgregarGeneros";
            this.lblAgregarGeneros.Size = new System.Drawing.Size(65, 16);
            this.lblAgregarGeneros.TabIndex = 4;
            this.lblAgregarGeneros.Text = "Generos:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(118, 35);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(324, 26);
            this.txtNombre.TabIndex = 5;
            // 
            // clbGeneros
            // 
            this.clbGeneros.BackColor = System.Drawing.SystemColors.Control;
            this.clbGeneros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbGeneros.CheckOnClick = true;
            this.clbGeneros.ColumnWidth = 150;
            this.clbGeneros.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbGeneros.FormattingEnabled = true;
            this.clbGeneros.HorizontalScrollbar = true;
            this.clbGeneros.Location = new System.Drawing.Point(190, 323);
            this.clbGeneros.Margin = new System.Windows.Forms.Padding(4);
            this.clbGeneros.MultiColumn = true;
            this.clbGeneros.Name = "clbGeneros";
            this.clbGeneros.Size = new System.Drawing.Size(849, 273);
            this.clbGeneros.TabIndex = 12;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(976, 596);
            this.btnAceptar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(206, 36);
            this.btnAceptar.TabIndex = 10;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnOk
            // 
            this.btnOk.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.Location = new System.Drawing.Point(479, 121);
            this.btnOk.Margin = new System.Windows.Forms.Padding(4);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(60, 35);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // lblActores
            // 
            this.lblActores.AutoSize = true;
            this.lblActores.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActores.Location = new System.Drawing.Point(886, 239);
            this.lblActores.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActores.Name = "lblActores";
            this.lblActores.Size = new System.Drawing.Size(0, 16);
            this.lblActores.TabIndex = 14;
            this.lblActores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.07407F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75.92593F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 188F));
            this.tableLayoutPanel1.Controls.Add(this.lblAgregarActores, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtActores, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.btnOk, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.cbCajas, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblAgregarCaja, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtNombre, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblNombre, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblId, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblUltimoId, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(64, 113);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.07692F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56.92308F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(798, 160);
            this.tableLayoutPanel1.TabIndex = 16;
            // 
            // txtActores
            // 
            this.txtActores.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActores.Location = new System.Drawing.Point(118, 121);
            this.txtActores.Margin = new System.Windows.Forms.Padding(4);
            this.txtActores.Name = "txtActores";
            this.txtActores.Size = new System.Drawing.Size(324, 26);
            this.txtActores.TabIndex = 7;
            this.txtActores.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtActores_KeyDown);
            // 
            // cbCajas
            // 
            this.cbCajas.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cbCajas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCajas.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCajas.FormattingEnabled = true;
            this.cbCajas.Location = new System.Drawing.Point(118, 77);
            this.cbCajas.Margin = new System.Windows.Forms.Padding(4);
            this.cbCajas.Name = "cbCajas";
            this.cbCajas.Size = new System.Drawing.Size(324, 24);
            this.cbCajas.TabIndex = 12;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(4, 0);
            this.lblId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(25, 16);
            this.lblId.TabIndex = 13;
            this.lblId.Text = "Id:";
            // 
            // lblUltimoId
            // 
            this.lblUltimoId.AutoSize = true;
            this.lblUltimoId.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUltimoId.Location = new System.Drawing.Point(118, 0);
            this.lblUltimoId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUltimoId.Name = "lblUltimoId";
            this.lblUltimoId.Size = new System.Drawing.Size(0, 16);
            this.lblUltimoId.TabIndex = 14;
            // 
            // lblAgregarPelicula
            // 
            this.lblAgregarPelicula.AutoSize = true;
            this.lblAgregarPelicula.Font = new System.Drawing.Font("Mongolian Baiti", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgregarPelicula.Location = new System.Drawing.Point(377, 43);
            this.lblAgregarPelicula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAgregarPelicula.Name = "lblAgregarPelicula";
            this.lblAgregarPelicula.Size = new System.Drawing.Size(245, 34);
            this.lblAgregarPelicula.TabIndex = 0;
            this.lblAgregarPelicula.Text = "Agregar pelicula";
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
            this.MsAgregarPelicula.Size = new System.Drawing.Size(1200, 30);
            this.MsAgregarPelicula.TabIndex = 21;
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
            this.SMIPeliculas.Click += new System.EventHandler(this.SMIPeliculas_Click);
            // 
            // SMIGeneros
            // 
            this.SMIGeneros.Name = "SMIGeneros";
            this.SMIGeneros.Size = new System.Drawing.Size(180, 22);
            this.SMIGeneros.Text = "Géneros";
            // 
            // SMICaja
            // 
            this.SMICaja.Name = "SMICaja";
            this.SMICaja.Size = new System.Drawing.Size(180, 22);
            this.SMICaja.Text = "Cajas";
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
            this.TSMIPelicula.Size = new System.Drawing.Size(180, 22);
            this.TSMIPelicula.Text = "Película";
            // 
            // TSMIGenero
            // 
            this.TSMIGenero.Name = "TSMIGenero";
            this.TSMIGenero.Size = new System.Drawing.Size(180, 22);
            this.TSMIGenero.Text = "Género";
            // 
            // TSMICaja
            // 
            this.TSMICaja.Name = "TSMICaja";
            this.TSMICaja.Size = new System.Drawing.Size(180, 22);
            this.TSMICaja.Text = "Caja";
            // 
            // SMIBaja
            // 
            this.SMIBaja.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SMIBPelicula,
            this.SMTBGenero,
            this.SMIBCaja});
            this.SMIBaja.Name = "SMIBaja";
            this.SMIBaja.Size = new System.Drawing.Size(180, 22);
            this.SMIBaja.Text = "Dar de baja";
            // 
            // SMIBPelicula
            // 
            this.SMIBPelicula.Name = "SMIBPelicula";
            this.SMIBPelicula.Size = new System.Drawing.Size(180, 22);
            this.SMIBPelicula.Text = "Película";
            this.SMIBPelicula.Click += new System.EventHandler(this.SMIBPelicula_Click);
            // 
            // SMTBGenero
            // 
            this.SMTBGenero.Name = "SMTBGenero";
            this.SMTBGenero.Size = new System.Drawing.Size(180, 22);
            this.SMTBGenero.Text = "Género";
            // 
            // SMIBCaja
            // 
            this.SMIBCaja.Name = "SMIBCaja";
            this.SMIBCaja.Size = new System.Drawing.Size(180, 22);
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
            this.SMIPelicula.Size = new System.Drawing.Size(180, 22);
            this.SMIPelicula.Text = "Película";
            // 
            // SMIGenero
            // 
            this.SMIGenero.Name = "SMIGenero";
            this.SMIGenero.Size = new System.Drawing.Size(180, 22);
            this.SMIGenero.Text = "Género";
            // 
            // TSMIAgCaja
            // 
            this.TSMIAgCaja.Name = "TSMIAgCaja";
            this.TSMIAgCaja.Size = new System.Drawing.Size(180, 22);
            this.TSMIAgCaja.Text = "Caja";
            // 
            // AgregarPelicula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 646);
            this.Controls.Add(this.MsAgregarPelicula);
            this.Controls.Add(this.lblAgregarPelicula);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblAgregarGeneros);
            this.Controls.Add(this.lblActores);
            this.Controls.Add(this.clbGeneros);
            this.Controls.Add(this.btnAceptar);
            this.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AgregarPelicula";
            this.Text = "AgregarPelicula";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AgregarPelicula_FormClosing);
            this.Load += new System.EventHandler(this.AgregarPelicula_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.MsAgregarPelicula.ResumeLayout(false);
            this.MsAgregarPelicula.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblAgregarCaja;
        private System.Windows.Forms.Label lblAgregarActores;
        private System.Windows.Forms.Label lblAgregarGeneros;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.CheckedListBox clbGeneros;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label lblActores;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblAgregarPelicula;
        private System.Windows.Forms.TextBox txtActores;
        private System.Windows.Forms.ComboBox cbCajas;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblUltimoId;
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
        private System.Windows.Forms.ToolStripMenuItem SMTBGenero;
        private System.Windows.Forms.ToolStripMenuItem SMIBCaja;
        private System.Windows.Forms.ToolStripMenuItem MIAgregar;
        private System.Windows.Forms.ToolStripMenuItem SMIPelicula;
        private System.Windows.Forms.ToolStripMenuItem SMIGenero;
        private System.Windows.Forms.ToolStripMenuItem TSMIAgCaja;
    }
}