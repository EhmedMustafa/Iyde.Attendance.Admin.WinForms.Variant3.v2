namespace Iyde.Attendance.Admin.WinForms.Variant3
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            txtSearch = new TextBox();
            label1 = new Label();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            cmbStore = new ComboBox();
            label4 = new Label();
            cmbStatus = new ComboBox();
            label5 = new Label();
            btnLoad = new Button();
            grid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.ForeColor = Color.FromArgb(30, 50, 80);
            txtSearch.Location = new Point(12, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "İşçi adı...";
            txtSearch.Size = new Size(180, 26);
            txtSearch.TabIndex = 11;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F);
            label1.ForeColor = Color.FromArgb(40, 80, 140);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(55, 19);
            label1.TabIndex = 10;
            label1.Text = "Axtarış:";
            // 
            // dtFrom
            // 
            dtFrom.Font = new Font("Segoe UI", 10.5F);
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(210, 29);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(110, 26);
            dtFrom.TabIndex = 9;
            // 
            // dtTo
            // 
            dtTo.Font = new Font("Segoe UI", 10.5F);
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(326, 29);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(110, 26);
            dtTo.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F);
            label2.ForeColor = Color.FromArgb(40, 80, 140);
            label2.Location = new Point(210, 9);
            label2.Name = "label2";
            label2.Size = new Size(42, 19);
            label2.TabIndex = 7;
            label2.Text = "Tarix:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F);
            label3.ForeColor = Color.FromArgb(40, 80, 140);
            label3.Location = new Point(326, 9);
            label3.Name = "label3";
            label3.Size = new Size(23, 19);
            label3.TabIndex = 6;
            label3.Text = "—";
            // 
            // cmbStore
            // 
            cmbStore.BackColor = Color.White;
            cmbStore.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStore.FlatStyle = FlatStyle.Flat;
            cmbStore.Font = new Font("Segoe UI", 10.5F);
            cmbStore.ForeColor = Color.FromArgb(30, 50, 80);
            cmbStore.Location = new Point(454, 29);
            cmbStore.Name = "cmbStore";
            cmbStore.Size = new Size(160, 27);
            cmbStore.TabIndex = 5;
            cmbStore.SelectedIndexChanged += cmbStore_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F);
            label4.ForeColor = Color.FromArgb(40, 80, 140);
            label4.Location = new Point(454, 9);
            label4.Name = "label4";
            label4.Size = new Size(61, 19);
            label4.TabIndex = 4;
            label4.Text = "Mağaza:";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.White;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.ForeColor = Color.FromArgb(30, 50, 80);
            cmbStatus.Location = new Point(630, 29);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 27);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F);
            label5.ForeColor = Color.FromArgb(40, 80, 140);
            label5.Location = new Point(630, 9);
            label5.Name = "label5";
            label5.Size = new Size(51, 19);
            label5.TabIndex = 2;
            label5.Text = "Status:";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(0, 102, 204);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI Semibold", 10.5F);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(770, 27);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 30);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Yenilə";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // grid
            // 
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(225, 235, 245);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.5F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 50, 80);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 35;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 50, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(200, 220, 240);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(210, 220, 235);
            grid.Location = new Point(12, 70);
            grid.Name = "grid";
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 32;
            grid.Size = new Size(927, 368);
            grid.TabIndex = 0;
            grid.CellContentClick += grid_CellContentClick;
            grid.RowPostPaint += grid_RowPostPaint;
            grid.RowPrePaint += grid_RowPrePaint;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(242, 246, 252);
            ClientSize = new Size(951, 450);
            Controls.Add(grid);
            Controls.Add(btnLoad);
            Controls.Add(label5);
            Controls.Add(cmbStatus);
            Controls.Add(label4);
            Controls.Add(cmbStore);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtTo);
            Controls.Add(dtFrom);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Font = new Font("Segoe UI", 10.5F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "İydə Attendance - Admin Panel (Variant 2 Professional Blue)";
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbStore;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView grid;

        #endregion
    }
}