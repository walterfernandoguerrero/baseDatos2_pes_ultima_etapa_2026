namespace _03_Escritorio
{
    partial class Inicio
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
            this.dgvSuperHeroes = new System.Windows.Forms.DataGridView();
            this.pictureBoxHeroe = new System.Windows.Forms.PictureBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuperHeroes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHeroe)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSuperHeroes
            // 
            this.dgvSuperHeroes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuperHeroes.Location = new System.Drawing.Point(57, 62);
            this.dgvSuperHeroes.Name = "dgvSuperHeroes";
            this.dgvSuperHeroes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuperHeroes.Size = new System.Drawing.Size(656, 539);
            this.dgvSuperHeroes.TabIndex = 0;
            this.dgvSuperHeroes.SelectionChanged += new System.EventHandler(this.dgvSuperHeroes_SelectionChanged);
            this.dgvSuperHeroes.DoubleClick += new System.EventHandler(this.dgvSuperHeroes_DoubleClick);
            // 
            // pictureBoxHeroe
            // 
            this.pictureBoxHeroe.Location = new System.Drawing.Point(748, 62);
            this.pictureBoxHeroe.Name = "pictureBoxHeroe";
            this.pictureBoxHeroe.Size = new System.Drawing.Size(321, 315);
            this.pictureBoxHeroe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxHeroe.TabIndex = 1;
            this.pictureBoxHeroe.TabStop = false;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.Color.Red;
            this.lblNombre.Location = new System.Drawing.Point(743, 401);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(76, 25);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "label1";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(57, 626);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(123, 48);
            this.btnAgregar.TabIndex = 3;
            this.btnAgregar.Text = "AGREGAR HEROE";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(225, 626);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(123, 48);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "MODIFICAR HEROE";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 724);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.pictureBoxHeroe);
            this.Controls.Add(this.dgvSuperHeroes);
            this.Name = "Inicio";
            this.Text = "Inicio";
            this.Load += new System.EventHandler(this.Inicio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuperHeroes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHeroe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSuperHeroes;
        private System.Windows.Forms.PictureBox pictureBoxHeroe;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
    }
}