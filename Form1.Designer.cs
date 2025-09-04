namespace Ulangan_Harian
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
            label1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            lblabsensi = new Label();
            lblnama = new Label();
            lblabsen = new Label();
            txtnama = new TextBox();
            cmbketerangan = new ComboBox();
            lblketerangan = new Label();
            btnclose = new Button();
            btnsumbit = new Button();
            gblistabsensi = new GroupBox();
            txtabsen = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 65);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 0;
            // 
            // lblabsensi
            // 
            lblabsensi.AutoSize = true;
            lblabsensi.Font = new Font("Segoe UI Emoji", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblabsensi.Location = new Point(63, 42);
            lblabsensi.Name = "lblabsensi";
            lblabsensi.Size = new Size(265, 48);
            lblabsensi.TabIndex = 2;
            lblabsensi.Text = "ABSENSI KELAS";
            lblabsensi.Click += label2_Click;
            // 
            // lblnama
            // 
            lblnama.AutoSize = true;
            lblnama.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblnama.Location = new Point(44, 144);
            lblnama.Name = "lblnama";
            lblnama.Size = new Size(70, 30);
            lblnama.TabIndex = 3;
            lblnama.Text = "Nama";
            // 
            // lblabsen
            // 
            lblabsen.AutoSize = true;
            lblabsen.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblabsen.Location = new Point(44, 208);
            lblabsen.Name = "lblabsen";
            lblabsen.Size = new Size(73, 30);
            lblabsen.TabIndex = 4;
            lblabsen.Text = "Absen";
            // 
            // txtnama
            // 
            txtnama.Location = new Point(183, 143);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(174, 31);
            txtnama.TabIndex = 6;
            txtnama.TextChanged += textBox1_TextChanged;
            // 
            // cmbketerangan
            // 
            cmbketerangan.FormattingEnabled = true;
            cmbketerangan.Items.AddRange(new object[] { "sakit", "izin", "hadir" });
            cmbketerangan.Location = new Point(179, 260);
            cmbketerangan.Name = "cmbketerangan";
            cmbketerangan.Size = new Size(174, 33);
            cmbketerangan.TabIndex = 7;
            // 
            // lblketerangan
            // 
            lblketerangan.AutoSize = true;
            lblketerangan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblketerangan.Location = new Point(37, 263);
            lblketerangan.Name = "lblketerangan";
            lblketerangan.Size = new Size(124, 30);
            lblketerangan.TabIndex = 8;
            lblketerangan.Text = "Keterangan";
            // 
            // btnclose
            // 
            btnclose.Location = new Point(37, 351);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(112, 34);
            btnclose.TabIndex = 9;
            btnclose.Text = "Close";
            btnclose.UseVisualStyleBackColor = true;
            btnclose.Click += btnclose_Click;
            // 
            // btnsumbit
            // 
            btnsumbit.Location = new Point(241, 351);
            btnsumbit.Name = "btnsumbit";
            btnsumbit.Size = new Size(112, 34);
            btnsumbit.TabIndex = 10;
            btnsumbit.Text = "Sumbit";
            btnsumbit.UseVisualStyleBackColor = true;
            btnsumbit.Click += btnsumbit_Click;
            // 
            // gblistabsensi
            // 
            gblistabsensi.Location = new Point(457, 109);
            gblistabsensi.Name = "gblistabsensi";
            gblistabsensi.Size = new Size(255, 264);
            gblistabsensi.TabIndex = 11;
            gblistabsensi.TabStop = false;
            gblistabsensi.Text = "List Absensi";
            gblistabsensi.Enter += gblistabsensi_Enter;
            // 
            // txtabsen
            // 
            txtabsen.Location = new Point(183, 207);
            txtabsen.Name = "txtabsen";
            txtabsen.Size = new Size(174, 31);
            txtabsen.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtabsen);
            Controls.Add(gblistabsensi);
            Controls.Add(btnsumbit);
            Controls.Add(btnclose);
            Controls.Add(lblketerangan);
            Controls.Add(cmbketerangan);
            Controls.Add(txtnama);
            Controls.Add(lblabsen);
            Controls.Add(lblnama);
            Controls.Add(lblabsensi);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label lblabsensi;
        private Label lblnama;
        private Label lblabsen;
        private Button btnkelas;
        private TextBox txtnama;
        private ComboBox cmbketerangan;
        private Label lblketerangan;
        private Button btnclose;
        private Button btnsumbit;
        private GroupBox gblistabsensi;
        private TextBox txtabsen;
    }
}
