namespace RESTAURANTEFINAL
{
    partial class FrmPedidosListos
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
            this.components = new System.ComponentModel.Container();
            this.pnlBarra = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.tlpColumnas = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPreparacion = new System.Windows.Forms.Panel();
            this.flpPreparacion = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPreparacion = new System.Windows.Forms.Label();
            this.pnlListo = new System.Windows.Forms.Panel();
            this.flpListo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblListo = new System.Windows.Forms.Label();
            this.pnlPie = new System.Windows.Forms.Panel();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblActualizado = new System.Windows.Forms.Label();
            this.timerRefresco = new System.Windows.Forms.Timer(this.components);
            this.pnlBarra.SuspendLayout();
            this.tlpColumnas.SuspendLayout();
            this.pnlPreparacion.SuspendLayout();
            this.pnlListo.SuspendLayout();
            this.pnlPie.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBarra
            //
            this.pnlBarra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlBarra.Controls.Add(this.lblTitulo);
            this.pnlBarra.Controls.Add(this.lblHora);
            this.pnlBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarra.Location = new System.Drawing.Point(0, 0);
            this.pnlBarra.Name = "pnlBarra";
            this.pnlBarra.Size = new System.Drawing.Size(1280, 80);
            this.pnlBarra.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTitulo.Text = "Estado de su pedido";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHora
            //
            this.lblHora.AutoSize = false;
            this.lblHora.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblHora.Name = "lblHora";
            this.lblHora.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.lblHora.Size = new System.Drawing.Size(200, 80);
            this.lblHora.Text = "--:--";
            this.lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tlpColumnas
            //
            this.tlpColumnas.ColumnCount = 2;
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColumnas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColumnas.Controls.Add(this.pnlPreparacion, 0, 0);
            this.tlpColumnas.Controls.Add(this.pnlListo, 1, 0);
            this.tlpColumnas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpColumnas.Name = "tlpColumnas";
            this.tlpColumnas.Padding = new System.Windows.Forms.Padding(10);
            this.tlpColumnas.RowCount = 1;
            this.tlpColumnas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpColumnas.Size = new System.Drawing.Size(1280, 604);
            this.tlpColumnas.TabIndex = 1;
            //
            // pnlPreparacion
            //
            this.pnlPreparacion.BackColor = System.Drawing.Color.White;
            this.pnlPreparacion.Controls.Add(this.flpPreparacion);
            this.pnlPreparacion.Controls.Add(this.lblPreparacion);
            this.pnlPreparacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreparacion.Margin = new System.Windows.Forms.Padding(8);
            this.pnlPreparacion.Name = "pnlPreparacion";
            this.pnlPreparacion.TabIndex = 0;
            //
            // flpPreparacion
            //
            this.flpPreparacion.AutoScroll = true;
            this.flpPreparacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPreparacion.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpPreparacion.Name = "flpPreparacion";
            this.flpPreparacion.Padding = new System.Windows.Forms.Padding(10);
            this.flpPreparacion.TabIndex = 1;
            this.flpPreparacion.WrapContents = true;
            //
            // lblPreparacion
            //
            this.lblPreparacion.AutoSize = false;
            this.lblPreparacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.lblPreparacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreparacion.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreparacion.ForeColor = System.Drawing.Color.White;
            this.lblPreparacion.Name = "lblPreparacion";
            this.lblPreparacion.Size = new System.Drawing.Size(600, 70);
            this.lblPreparacion.Text = "En preparación";
            this.lblPreparacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlListo
            //
            this.pnlListo.BackColor = System.Drawing.Color.White;
            this.pnlListo.Controls.Add(this.flpListo);
            this.pnlListo.Controls.Add(this.lblListo);
            this.pnlListo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListo.Margin = new System.Windows.Forms.Padding(8);
            this.pnlListo.Name = "pnlListo";
            this.pnlListo.TabIndex = 1;
            //
            // flpListo
            //
            this.flpListo.AutoScroll = true;
            this.flpListo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpListo.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpListo.Name = "flpListo";
            this.flpListo.Padding = new System.Windows.Forms.Padding(10);
            this.flpListo.TabIndex = 1;
            this.flpListo.WrapContents = true;
            //
            // lblListo
            //
            this.lblListo.AutoSize = false;
            this.lblListo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(142)))), ((int)(((byte)(60)))));
            this.lblListo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListo.ForeColor = System.Drawing.Color.White;
            this.lblListo.Name = "lblListo";
            this.lblListo.Size = new System.Drawing.Size(600, 70);
            this.lblListo.Text = "¡Listo, acérquese!";
            this.lblListo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlPie
            //
            this.pnlPie.BackColor = System.Drawing.Color.White;
            this.pnlPie.Controls.Add(this.lblAyuda);
            this.pnlPie.Controls.Add(this.lblActualizado);
            this.pnlPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPie.Name = "pnlPie";
            this.pnlPie.Size = new System.Drawing.Size(1280, 36);
            this.pnlPie.TabIndex = 2;
            //
            // lblAyuda
            //
            this.lblAyuda.AutoSize = false;
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblAyuda.Text = "F11: pantalla completa  ·  Esc: salir de pantalla completa";
            this.lblAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblActualizado
            //
            this.lblActualizado.AutoSize = false;
            this.lblActualizado.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblActualizado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActualizado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(97)))), ((int)(((byte)(97)))));
            this.lblActualizado.Name = "lblActualizado";
            this.lblActualizado.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblActualizado.Size = new System.Drawing.Size(250, 36);
            this.lblActualizado.Text = "Actualizado: --:--:--";
            this.lblActualizado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // timerRefresco
            //
            this.timerRefresco.Interval = 3000;
            this.timerRefresco.Tick += new System.EventHandler(this.timerRefresco_Tick);
            //
            // FrmPedidosListos
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.tlpColumnas);
            this.Controls.Add(this.pnlPie);
            this.Controls.Add(this.pnlBarra);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Name = "FrmPedidosListos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pedidos listos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPedidosListos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmPedidosListos_KeyDown);
            this.pnlBarra.ResumeLayout(false);
            this.tlpColumnas.ResumeLayout(false);
            this.pnlPreparacion.ResumeLayout(false);
            this.pnlListo.ResumeLayout(false);
            this.pnlPie.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBarra;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.TableLayoutPanel tlpColumnas;
        private System.Windows.Forms.Panel pnlPreparacion;
        private System.Windows.Forms.FlowLayoutPanel flpPreparacion;
        private System.Windows.Forms.Label lblPreparacion;
        private System.Windows.Forms.Panel pnlListo;
        private System.Windows.Forms.FlowLayoutPanel flpListo;
        private System.Windows.Forms.Label lblListo;
        private System.Windows.Forms.Panel pnlPie;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblActualizado;
        private System.Windows.Forms.Timer timerRefresco;
    }
}
