namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Jefte = new Label();
            Inicio = new Button();
            Menuinicio = new Panel();
            GIF = new PictureBox();
            Title = new PictureBox();
            Menufases = new Panel();
            Archivosleonida = new PictureBox();
            REGRESAR1 = new Button();
            Iniciar = new Button();
            Fase1 = new Panel();
            titulo2 = new Label();
            REGRESAR2 = new Button();
            Fases = new Button();
            Fondo1 = new PictureBox();
            Fase2 = new Panel();
            Fase3 = new Button();
            REGRESAR3 = new Button();
            DGVfase2 = new DataGridView();
            Fase3panel = new Panel();
            REGRESAR4 = new Button();
            Fase5 = new Button();
            Eliminareliminados = new Button();
            Guardados = new Label();
            Eliminados = new Label();
            DVGeliminados = new DataGridView();
            DVGguardardos = new DataGridView();
            Fase5panel = new Panel();
            DESCRIPCION = new RichTextBox();
            imagenes = new PictureBox();
            REGRESAR5 = new Button();
            SIGUIENTE = new Button();
            ANTERIOR = new Button();
            Menuinicio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GIF).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Title).BeginInit();
            Menufases.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Archivosleonida).BeginInit();
            Fase1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Fondo1).BeginInit();
            Fase2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGVfase2).BeginInit();
            Fase3panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DVGeliminados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DVGguardardos).BeginInit();
            Fase5panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagenes).BeginInit();
            SuspendLayout();
            // 
            // Jefte
            // 
            Jefte.Anchor = AnchorStyles.None;
            Jefte.AutoSize = true;
            Jefte.BackColor = Color.Black;
            Jefte.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Jefte.ForeColor = SystemColors.ButtonHighlight;
            Jefte.ImageAlign = ContentAlignment.TopCenter;
            Jefte.Location = new Point(3, 582);
            Jefte.Name = "Jefte";
            Jefte.Size = new Size(171, 72);
            Jefte.TabIndex = 0;
            Jefte.Text = "Realizado por: \r\nJefté Garnica\r\nC.i 32.885.364";
            Jefte.Click += Jefte_Click;
            // 
            // Inicio
            // 
            Inicio.BackColor = SystemColors.ActiveBorder;
            Inicio.Font = new Font("Showcard Gothic", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Inicio.ForeColor = SystemColors.ButtonFace;
            Inicio.Image = (Image)resources.GetObject("Inicio.Image");
            Inicio.Location = new Point(30, 378);
            Inicio.Name = "Inicio";
            Inicio.Size = new Size(280, 76);
            Inicio.TabIndex = 2;
            Inicio.Text = "INICIAR";
            Inicio.UseVisualStyleBackColor = false;
            Inicio.Click += Inicio_Click;
            // 
            // Menuinicio
            // 
            Menuinicio.BackColor = SystemColors.ActiveCaptionText;
            Menuinicio.Controls.Add(Inicio);
            Menuinicio.Controls.Add(Jefte);
            Menuinicio.Controls.Add(GIF);
            Menuinicio.Controls.Add(Title);
            Menuinicio.Location = new Point(0, 0);
            Menuinicio.Name = "Menuinicio";
            Menuinicio.Size = new Size(1192, 674);
            Menuinicio.TabIndex = 2;
            // 
            // GIF
            // 
            GIF.Location = new Point(363, 0);
            GIF.Name = "GIF";
            GIF.Size = new Size(825, 671);
            GIF.SizeMode = PictureBoxSizeMode.StretchImage;
            GIF.TabIndex = 3;
            GIF.TabStop = false;
            GIF.Click += Gif_Click;
            // 
            // Title
            // 
            Title.Image = (Image)resources.GetObject("Title.Image");
            Title.Location = new Point(-154, -11);
            Title.Name = "Title";
            Title.Size = new Size(656, 434);
            Title.SizeMode = PictureBoxSizeMode.StretchImage;
            Title.TabIndex = 1;
            Title.TabStop = false;
            // 
            // Menufases
            // 
            Menufases.BackgroundImageLayout = ImageLayout.Stretch;
            Menufases.Controls.Add(Archivosleonida);
            Menufases.Controls.Add(REGRESAR1);
            Menufases.Controls.Add(Iniciar);
            Menufases.Location = new Point(0, 0);
            Menufases.Name = "Menufases";
            Menufases.Size = new Size(1189, 674);
            Menufases.TabIndex = 4;
            Menufases.Visible = false;
            // 
            // Archivosleonida
            // 
            Archivosleonida.Image = (Image)resources.GetObject("Archivosleonida.Image");
            Archivosleonida.Location = new Point(0, 152);
            Archivosleonida.Name = "Archivosleonida";
            Archivosleonida.Size = new Size(672, 97);
            Archivosleonida.TabIndex = 3;
            Archivosleonida.TabStop = false;
            // 
            // REGRESAR1
            // 
            REGRESAR1.BackColor = Color.Transparent;
            REGRESAR1.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REGRESAR1.Image = (Image)resources.GetObject("REGRESAR1.Image");
            REGRESAR1.Location = new Point(0, 567);
            REGRESAR1.Name = "REGRESAR1";
            REGRESAR1.Size = new Size(420, 49);
            REGRESAR1.TabIndex = 2;
            REGRESAR1.Text = "VOLVER AL INCIO";
            REGRESAR1.UseVisualStyleBackColor = false;
            REGRESAR1.Click += REGRESAR1_Click;
            // 
            // Iniciar
            // 
            Iniciar.BackColor = Color.Transparent;
            Iniciar.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Iniciar.Image = (Image)resources.GetObject("Iniciar.Image");
            Iniciar.Location = new Point(0, 255);
            Iniciar.Name = "Iniciar";
            Iniciar.Size = new Size(420, 49);
            Iniciar.TabIndex = 0;
            Iniciar.Text = "Leer archivo de txt";
            Iniciar.UseVisualStyleBackColor = false;
            Iniciar.Click += Carrusel_Click;
            // 
            // Fase1
            // 
            Fase1.BackColor = SystemColors.ActiveCaptionText;
            Fase1.BackgroundImageLayout = ImageLayout.Stretch;
            Fase1.Controls.Add(titulo2);
            Fase1.Controls.Add(REGRESAR2);
            Fase1.Controls.Add(Fases);
            Fase1.Controls.Add(Fondo1);
            Fase1.Location = new Point(0, 0);
            Fase1.Name = "Fase1";
            Fase1.Size = new Size(1189, 674);
            Fase1.TabIndex = 5;
            Fase1.Visible = false;
            // 
            // titulo2
            // 
            titulo2.AutoSize = true;
            titulo2.Font = new Font("Stencil", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titulo2.ForeColor = SystemColors.ButtonHighlight;
            titulo2.Image = (Image)resources.GetObject("titulo2.Image");
            titulo2.Location = new Point(892, 148);
            titulo2.Name = "titulo2";
            titulo2.Size = new Size(245, 99);
            titulo2.TabIndex = 4;
            titulo2.Text = "El archivo ha \r\nsido leido \r\ncorrectamente";
            titulo2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // REGRESAR2
            // 
            REGRESAR2.BackColor = Color.Transparent;
            REGRESAR2.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REGRESAR2.Image = (Image)resources.GetObject("REGRESAR2.Image");
            REGRESAR2.Location = new Point(861, 361);
            REGRESAR2.Name = "REGRESAR2";
            REGRESAR2.Size = new Size(312, 49);
            REGRESAR2.TabIndex = 3;
            REGRESAR2.Text = "REGRESAR";
            REGRESAR2.UseVisualStyleBackColor = false;
            REGRESAR2.Click += REGRESAR2_Click;
            // 
            // Fases
            // 
            Fases.BackColor = Color.Transparent;
            Fases.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fases.Image = (Image)resources.GetObject("Fases.Image");
            Fases.Location = new Point(861, 296);
            Fases.Name = "Fases";
            Fases.Size = new Size(312, 49);
            Fases.TabIndex = 1;
            Fases.Text = "Continuar?";
            Fases.UseVisualStyleBackColor = false;
            Fases.Click += Fases_Click;
            // 
            // Fondo1
            // 
            Fondo1.Location = new Point(835, 0);
            Fondo1.Name = "Fondo1";
            Fondo1.Size = new Size(354, 674);
            Fondo1.TabIndex = 2;
            Fondo1.TabStop = false;
            // 
            // Fase2
            // 
            Fase2.BackColor = SystemColors.ActiveCaptionText;
            Fase2.BackgroundImage = (Image)resources.GetObject("Fase2.BackgroundImage");
            Fase2.BackgroundImageLayout = ImageLayout.Stretch;
            Fase2.Controls.Add(Fase3);
            Fase2.Controls.Add(REGRESAR3);
            Fase2.Controls.Add(DGVfase2);
            Fase2.Location = new Point(0, 0);
            Fase2.Name = "Fase2";
            Fase2.Size = new Size(1189, 674);
            Fase2.TabIndex = 6;
            // 
            // Fase3
            // 
            Fase3.BackColor = Color.Transparent;
            Fase3.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fase3.Image = (Image)resources.GetObject("Fase3.Image");
            Fase3.Location = new Point(874, 361);
            Fase3.Name = "Fase3";
            Fase3.Size = new Size(312, 49);
            Fase3.TabIndex = 9;
            Fase3.Text = "Fase 3";
            Fase3.UseVisualStyleBackColor = false;
            Fase3.Click += Fase3_Click;
            // 
            // REGRESAR3
            // 
            REGRESAR3.BackColor = Color.Transparent;
            REGRESAR3.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REGRESAR3.Image = (Image)resources.GetObject("REGRESAR3.Image");
            REGRESAR3.Location = new Point(874, 426);
            REGRESAR3.Name = "REGRESAR3";
            REGRESAR3.Size = new Size(312, 49);
            REGRESAR3.TabIndex = 8;
            REGRESAR3.Text = "REGRESAR";
            REGRESAR3.UseVisualStyleBackColor = false;
            REGRESAR3.Click += REGRESAR3_Click;
            // 
            // DGVfase2
            // 
            DGVfase2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVfase2.Location = new Point(12, 3);
            DGVfase2.Name = "DGVfase2";
            DGVfase2.RowHeadersWidth = 51;
            DGVfase2.Size = new Size(428, 659);
            DGVfase2.TabIndex = 7;
            // 
            // Fase3panel
            // 
            Fase3panel.BackgroundImageLayout = ImageLayout.Stretch;
            Fase3panel.Controls.Add(REGRESAR4);
            Fase3panel.Controls.Add(Fase5);
            Fase3panel.Controls.Add(Eliminareliminados);
            Fase3panel.Controls.Add(Guardados);
            Fase3panel.Controls.Add(Eliminados);
            Fase3panel.Controls.Add(DVGeliminados);
            Fase3panel.Controls.Add(DVGguardardos);
            Fase3panel.Location = new Point(0, 0);
            Fase3panel.Name = "Fase3panel";
            Fase3panel.Size = new Size(1189, 674);
            Fase3panel.TabIndex = 7;
            Fase3panel.Visible = false;
            // 
            // REGRESAR4
            // 
            REGRESAR4.BackColor = Color.Transparent;
            REGRESAR4.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REGRESAR4.Image = (Image)resources.GetObject("REGRESAR4.Image");
            REGRESAR4.Location = new Point(428, 491);
            REGRESAR4.Name = "REGRESAR4";
            REGRESAR4.Size = new Size(312, 49);
            REGRESAR4.TabIndex = 11;
            REGRESAR4.Text = "REGRESAR";
            REGRESAR4.UseVisualStyleBackColor = false;
            REGRESAR4.Click += REGRESAR4_Click;
            // 
            // Fase5
            // 
            Fase5.BackColor = Color.Transparent;
            Fase5.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fase5.Image = (Image)resources.GetObject("Fase5.Image");
            Fase5.Location = new Point(426, 267);
            Fase5.Name = "Fase5";
            Fase5.Size = new Size(312, 49);
            Fase5.TabIndex = 10;
            Fase5.Text = "Fase 5";
            Fase5.UseVisualStyleBackColor = false;
            Fase5.Click += Fase5_Click;
            // 
            // Eliminareliminados
            // 
            Eliminareliminados.BackColor = Color.Transparent;
            Eliminareliminados.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Eliminareliminados.Image = (Image)resources.GetObject("Eliminareliminados.Image");
            Eliminareliminados.Location = new Point(428, 322);
            Eliminareliminados.Name = "Eliminareliminados";
            Eliminareliminados.Size = new Size(312, 49);
            Eliminareliminados.TabIndex = 12;
            Eliminareliminados.Text = "Limpiar cola de eliminados";
            Eliminareliminados.UseVisualStyleBackColor = false;
            Eliminareliminados.Click += Eliminareliminados_Click;
            // 
            // Guardados
            // 
            Guardados.AutoSize = true;
            Guardados.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Guardados.Image = (Image)resources.GetObject("Guardados.Image");
            Guardados.Location = new Point(65, 39);
            Guardados.Name = "Guardados";
            Guardados.Size = new Size(183, 35);
            Guardados.TabIndex = 3;
            Guardados.Text = "Guardados";
            // 
            // Eliminados
            // 
            Eliminados.AutoSize = true;
            Eliminados.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Eliminados.Image = (Image)resources.GetObject("Eliminados.Image");
            Eliminados.Location = new Point(935, 39);
            Eliminados.Name = "Eliminados";
            Eliminados.Size = new Size(182, 35);
            Eliminados.TabIndex = 2;
            Eliminados.Text = "Eliminados";
            // 
            // DVGeliminados
            // 
            DVGeliminados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DVGeliminados.Location = new Point(870, 92);
            DVGeliminados.Name = "DVGeliminados";
            DVGeliminados.RowHeadersWidth = 51;
            DVGeliminados.Size = new Size(300, 573);
            DVGeliminados.TabIndex = 1;
            // 
            // DVGguardardos
            // 
            DVGguardardos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DVGguardardos.Location = new Point(12, 92);
            DVGguardardos.Name = "DVGguardardos";
            DVGguardardos.RowHeadersWidth = 51;
            DVGguardardos.Size = new Size(300, 573);
            DVGguardardos.TabIndex = 0;
            // 
            // Fase5panel
            // 
            Fase5panel.BackColor = SystemColors.ActiveCaptionText;
            Fase5panel.BackgroundImageLayout = ImageLayout.Stretch;
            Fase5panel.Controls.Add(DESCRIPCION);
            Fase5panel.Controls.Add(imagenes);
            Fase5panel.Controls.Add(REGRESAR5);
            Fase5panel.Controls.Add(SIGUIENTE);
            Fase5panel.Controls.Add(ANTERIOR);
            Fase5panel.Location = new Point(0, 0);
            Fase5panel.Name = "Fase5panel";
            Fase5panel.Size = new Size(1189, 674);
            Fase5panel.TabIndex = 8;
            Fase5panel.Visible = false;
            // 
            // DESCRIPCION
            // 
            DESCRIPCION.BackColor = Color.FromArgb(255, 192, 255);
            DESCRIPCION.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DESCRIPCION.Location = new Point(251, 448);
            DESCRIPCION.Name = "DESCRIPCION";
            DESCRIPCION.Size = new Size(678, 144);
            DESCRIPCION.TabIndex = 14;
            DESCRIPCION.Text = "";
            // 
            // imagenes
            // 
            imagenes.Location = new Point(251, 12);
            imagenes.Name = "imagenes";
            imagenes.Size = new Size(678, 430);
            imagenes.TabIndex = 9;
            imagenes.TabStop = false;
            // 
            // REGRESAR5
            // 
            REGRESAR5.BackColor = Color.Transparent;
            REGRESAR5.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            REGRESAR5.Image = (Image)resources.GetObject("REGRESAR5.Image");
            REGRESAR5.Location = new Point(426, 613);
            REGRESAR5.Name = "REGRESAR5";
            REGRESAR5.Size = new Size(312, 49);
            REGRESAR5.TabIndex = 13;
            REGRESAR5.Text = "REGRESAR";
            REGRESAR5.UseVisualStyleBackColor = false;
            REGRESAR5.Click += REGRESAR5_Click;
            // 
            // SIGUIENTE
            // 
            SIGUIENTE.BackColor = Color.Transparent;
            SIGUIENTE.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SIGUIENTE.Image = (Image)resources.GetObject("SIGUIENTE.Image");
            SIGUIENTE.Location = new Point(773, 613);
            SIGUIENTE.Name = "SIGUIENTE";
            SIGUIENTE.Size = new Size(312, 49);
            SIGUIENTE.TabIndex = 12;
            SIGUIENTE.Text = "SIGUIENTE";
            SIGUIENTE.UseVisualStyleBackColor = false;
            SIGUIENTE.Click += SIGUIENTE_Click;
            // 
            // ANTERIOR
            // 
            ANTERIOR.BackColor = Color.Transparent;
            ANTERIOR.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ANTERIOR.Image = (Image)resources.GetObject("ANTERIOR.Image");
            ANTERIOR.Location = new Point(75, 613);
            ANTERIOR.Name = "ANTERIOR";
            ANTERIOR.Size = new Size(312, 49);
            ANTERIOR.TabIndex = 11;
            ANTERIOR.Text = "ANTERIOR";
            ANTERIOR.UseVisualStyleBackColor = false;
            ANTERIOR.Click += ANTERIOR_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 674);
            Controls.Add(Menuinicio);
            Controls.Add(Menufases);
            Controls.Add(Fase1);
            Controls.Add(Fase2);
            Controls.Add(Fase3panel);
            Controls.Add(Fase5panel);
            Name = "Form1";
            Text = "GTA VI, Proyecto DATOS III";
            Load += Form1_Load_1;
            Menuinicio.ResumeLayout(false);
            Menuinicio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GIF).EndInit();
            ((System.ComponentModel.ISupportInitialize)Title).EndInit();
            Menufases.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Archivosleonida).EndInit();
            Fase1.ResumeLayout(false);
            Fase1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Fondo1).EndInit();
            Fase2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGVfase2).EndInit();
            Fase3panel.ResumeLayout(false);
            Fase3panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DVGeliminados).EndInit();
            ((System.ComponentModel.ISupportInitialize)DVGguardardos).EndInit();
            Fase5panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)imagenes).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox Archivosleonida;
        private Label Jefte;
        private Button Inicio;
        private Panel Menuinicio;
        private PictureBox Title;
        private Panel Menufases;
        private Button Iniciar;
        private Button REGRESAR1;
        private Panel Fase1;
        private Label titulo2;
        private Button REGRESAR2;
        private Button Fases;
        private PictureBox Fondo1;
        private Panel Fase2;
        private DataGridView DGVfase2;
        private Button Fase3;
        private Button REGRESAR3;
        private Panel Fase3panel;
        private Label label2;
        private Label Eliminados;
        private DataGridView DVGeliminados;
        private DataGridView DVGguardardos;
        private Button Fase5;

        private Label Guardados;

        private Button REGRESAR4;
        private Button Eliminareliminados;
        private PictureBox GIF;
        private Panel Fase5panel;
        private Button REGRESAR5;
        private Button SIGUIENTE;
        private Button ANTERIOR;
        private PictureBox imagenes;
        private RichTextBox DESCRIPCION;
    }
}
