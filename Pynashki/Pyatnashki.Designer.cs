namespace Pynashki
{
    partial class Pyatnshki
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridViewPyatnshki = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPyatnshki).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPyatnshki
            // 
            dataGridViewPyatnshki.AllowUserToResizeColumns = false;
            dataGridViewPyatnshki.AllowUserToResizeRows = false;
            dataGridViewPyatnshki.Anchor = AnchorStyles.None;
            dataGridViewPyatnshki.BackgroundColor = Color.FromArgb(0, 0, 64);
            dataGridViewPyatnshki.ColumnHeadersHeight = 29;
            dataGridViewPyatnshki.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewPyatnshki.ColumnHeadersVisible = false;
            dataGridViewPyatnshki.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.WindowFrame;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Cyan;
            dataGridViewCellStyle1.SelectionBackColor = Color.Purple;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewPyatnshki.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewPyatnshki.Location = new Point(0, 0);
            dataGridViewPyatnshki.Name = "dataGridViewPyatnshki";
            dataGridViewPyatnshki.ReadOnly = true;
            dataGridViewPyatnshki.RowHeadersVisible = false;
            dataGridViewPyatnshki.RowHeadersWidth = 51;
            dataGridViewPyatnshki.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewPyatnshki.RowTemplate.Height = 70;
            dataGridViewPyatnshki.Size = new Size(800, 450);
            dataGridViewPyatnshki.TabIndex = 0;
            dataGridViewPyatnshki.CellContentClick += dataGridViewPyatnshki_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 70;
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 70;
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 70;
            // 
            // Column4
            // 
            Column4.HeaderText = "Column4";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 70;
            // 
            // Pyatnshki
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewPyatnshki);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Pyatnshki";
            Text = "Pyatnashki";
            Load += Pyatnshki_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewPyatnshki).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPyatnshki;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}
