namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.dgv2 = new System.Windows.Forms.DataGridView();
            this.btnCheck = new System.Windows.Forms.Button();

            this.colTeacher = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colDay = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colL1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colL2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colL3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colL4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colL5 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colL6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).BeginInit();
            this.SuspendLayout();

            // dgv1 Настройка (Верхняя таблица)
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTeacher, this.colSubject, this.colDay,
                this.colL1, this.colL2, this.colL3, this.colL4, this.colL5, this.colL6
            });
            this.dgv1.Location = new System.Drawing.Point(12, 12);
            this.dgv1.Name = "dgv1";
            this.dgv1.Size = new System.Drawing.Size(960, 100);
            this.dgv1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv1_CellValueChanged);

            this.colTeacher.Name = "colTeacher";
            this.colTeacher.HeaderText = "Преподаватель";
            this.colSubject.Name = "colSubject";
            this.colSubject.HeaderText = "Предмет";
            this.colDay.Name = "colDay";
            this.colDay.HeaderText = "День";
            this.colL1.Name = "colL1"; this.colL1.HeaderText = "1";
            this.colL2.Name = "colL2"; this.colL2.HeaderText = "2";
            this.colL3.Name = "colL3"; this.colL3.HeaderText = "3";
            this.colL4.Name = "colL4"; this.colL4.HeaderText = "4";
            this.colL5.Name = "colL5"; this.colL5.HeaderText = "5";
            this.colL6.Name = "colL6"; this.colL6.HeaderText = "6";

            // Кнопка
            this.btnCheck.Location = new System.Drawing.Point(12, 120);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(180, 30);
            this.btnCheck.Text = "Проверка занятости";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            // dgv2 Настройка (Нижняя таблица расписания)
            this.dgv2.AllowUserToAddRows = false;
            this.dgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv2.Columns.Add("d2Day", "День");
            this.dgv2.Columns.Add("d2Lesson", "№ пары");
            this.dgv2.Columns.Add("d2P1", "Препод1 (Аслан)");
            this.dgv2.Columns.Add("d2P2", "Препод2 (Павел)");
            this.dgv2.Columns.Add("d2P3", "Препод3 (Влад)");
            this.dgv2.Location = new System.Drawing.Point(12, 160);
            this.dgv2.Name = "dgv2";
            this.dgv2.Size = new System.Drawing.Size(960, 320);

            // Form1
            this.ClientSize = new System.Drawing.Size(1000, 500);
            this.Controls.Add(this.dgv1);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.dgv2);
            this.Name = "Form1";
            this.Text = "Учет Расписания";

            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.DataGridView dgv2;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.DataGridViewComboBoxColumn colTeacher;
        private System.Windows.Forms.DataGridViewComboBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDay;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colL6;
    }
}