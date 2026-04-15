
namespace Vista
{
    partial class Generos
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
            this.lblGeneros = new System.Windows.Forms.Label();
            this.grdGeneros = new System.Windows.Forms.DataGridView();
            this.MsAgregarPelicula.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdGeneros)).BeginInit();
            this.SuspendLayout();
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
            this.MsAgregarPelicula.Size = new System.Drawing.Size(800, 30);
            this.MsAgregarPelicula.TabIndex = 23;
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
            this.SMIPeliculas.Size = new System.Drawing.Size(149, 22);
            this.SMIPeliculas.Text = "Películas";
            // 
            // SMIGeneros
            // 
            this.SMIGeneros.Name = "SMIGeneros";
            this.SMIGeneros.Size = new System.Drawing.Size(149, 22);
            this.SMIGeneros.Text = "Géneros";
            // 
            // SMICaja
            // 
            this.SMICaja.Name = "SMICaja";
            this.SMICaja.Size = new System.Drawing.Size(149, 22);
            this.SMICaja.Text = "Cajas";
            // 
            // SMIModificar
            // 
            this.SMIModificar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMIPelicula,
            this.TSMIGenero,
            this.TSMICaja});
            this.SMIModificar.Name = "SMIModificar";
            this.SMIModificar.Size = new System.Drawing.Size(149, 22);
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
            this.SMIBaja.Size = new System.Drawing.Size(149, 22);
            this.SMIBaja.Text = "Dar de baja";
            // 
            // SMIBPelicula
            // 
            this.SMIBPelicula.Name = "SMIBPelicula";
            this.SMIBPelicula.Size = new System.Drawing.Size(126, 22);
            this.SMIBPelicula.Text = "Película";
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
            // lblGeneros
            // 
            this.lblGeneros.AutoSize = true;
            this.lblGeneros.Font = new System.Drawing.Font("Mongolian Baiti", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGeneros.Location = new System.Drawing.Point(320, 76);
            this.lblGeneros.Name = "lblGeneros";
            this.lblGeneros.Size = new System.Drawing.Size(176, 37);
            this.lblGeneros.TabIndex = 24;
            this.lblGeneros.Text = "GÉNEROS";
            this.lblGeneros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grdGeneros
            // 
            this.grdGeneros.BackgroundColor = System.Drawing.SystemColors.MenuBar;
            this.grdGeneros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdGeneros.GridColor = System.Drawing.SystemColors.InfoText;
            this.grdGeneros.Location = new System.Drawing.Point(174, 151);
            this.grdGeneros.Name = "grdGeneros";
            this.grdGeneros.Size = new System.Drawing.Size(322, 587);
            this.grdGeneros.TabIndex = 25;
            // 
            // Generos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grdGeneros);
            this.Controls.Add(this.lblGeneros);
            this.Controls.Add(this.MsAgregarPelicula);
            this.Name = "Generos";
            this.Text = "Generos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Generos_Load);
            this.MsAgregarPelicula.ResumeLayout(false);
            this.MsAgregarPelicula.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdGeneros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblGeneros;
        private System.Windows.Forms.DataGridView grdGeneros;
    }
}