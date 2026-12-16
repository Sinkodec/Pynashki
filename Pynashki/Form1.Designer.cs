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
            dataGridViewPyatnshki.ColumnHeadersHeight = 29;
            dataGridViewPyatnshki.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewPyatnshki.ColumnHeadersVisible = false;
            dataGridViewPyatnshki.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridViewPyatnshki.Dock = DockStyle.Fill;
            dataGridViewPyatnshki.Location = new Point(0, 0);
            dataGridViewPyatnshki.Name = "dataGridViewPyatnshki";
            dataGridViewPyatnshki.ReadOnly = true;
            dataGridViewPyatnshki.RowHeadersVisible = false;
            dataGridViewPyatnshki.RowHeadersWidth = 51;
            dataGridViewPyatnshki.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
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
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Column4";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Pyatnshki
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewPyatnshki);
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
