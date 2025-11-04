namespace GestaoChamados.AdminDesktop
{
    partial class frmRelatorios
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
            label1 = new Label();
            label2 = new Label();
            dtpDataInicio = new DateTimePicker();
            dtpDataFim = new DateTimePicker();
            dgvRelatorio = new DataGridView();
            btnGerarRelatorio = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(107, 65);
            label1.Name = "label1";
            label1.Size = new Size(68, 15);
            label1.TabIndex = 0;
            label1.Text = "Data Inicial:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(107, 125);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 1;
            label2.Text = "Data Final:";
            // 
            // dtpDataInicio
            // 
            dtpDataInicio.Location = new Point(107, 83);
            dtpDataInicio.Name = "dtpDataInicio";
            dtpDataInicio.Size = new Size(200, 23);
            dtpDataInicio.TabIndex = 2;
            // 
            // dtpDataFim
            // 
            dtpDataFim.Location = new Point(107, 143);
            dtpDataFim.Name = "dtpDataFim";
            dtpDataFim.Size = new Size(200, 23);
            dtpDataFim.TabIndex = 3;
            // 
            // dgvRelatorio
            // 
            dgvRelatorio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Location = new Point(107, 211);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.ReadOnly = true;
            dgvRelatorio.Size = new Size(510, 150);
            dgvRelatorio.TabIndex = 5;
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Location = new Point(107, 182);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(110, 23);
            btnGerarRelatorio.TabIndex = 6;
            btnGerarRelatorio.Text = "Gerar Relatório";
            btnGerarRelatorio.UseVisualStyleBackColor = true;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            // 
            // frmRelatorios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGerarRelatorio);
            Controls.Add(dgvRelatorio);
            Controls.Add(dtpDataFim);
            Controls.Add(dtpDataInicio);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmRelatorios";
            Text = "frmRelatorios";
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpDataInicio;
        private DateTimePicker dtpDataFim;
        private DataGridView dgvRelatorio;
        private Button btnGerarRelatorio;
    }
}