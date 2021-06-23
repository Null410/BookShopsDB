namespace BookShops
{
    partial class Functions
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.FunctionPanel = new System.Windows.Forms.Panel();
            this.QueryPanel = new System.Windows.Forms.Panel();
            this.view_dgv = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.views_cb = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.QueryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.view_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.FunctionPanel);
            this.panel1.Controls.Add(this.QueryPanel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.views_cb);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(698, 392);
            this.panel1.TabIndex = 0;
            // 
            // FunctionPanel
            // 
            this.FunctionPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FunctionPanel.Location = new System.Drawing.Point(15, 41);
            this.FunctionPanel.Name = "FunctionPanel";
            this.FunctionPanel.Size = new System.Drawing.Size(671, 40);
            this.FunctionPanel.TabIndex = 19;
            // 
            // QueryPanel
            // 
            this.QueryPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.QueryPanel.Controls.Add(this.view_dgv);
            this.QueryPanel.Location = new System.Drawing.Point(3, 87);
            this.QueryPanel.Name = "QueryPanel";
            this.QueryPanel.Size = new System.Drawing.Size(692, 302);
            this.QueryPanel.TabIndex = 18;
            // 
            // view_dgv
            // 
            this.view_dgv.AllowUserToAddRows = false;
            this.view_dgv.AllowUserToDeleteRows = false;
            this.view_dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.view_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.view_dgv.BackgroundColor = System.Drawing.Color.White;
            this.view_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.view_dgv.Location = new System.Drawing.Point(12, 3);
            this.view_dgv.Name = "view_dgv";
            this.view_dgv.ReadOnly = true;
            this.view_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.view_dgv.Size = new System.Drawing.Size(671, 290);
            this.view_dgv.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Данные:";
            // 
            // views_cb
            // 
            this.views_cb.FormattingEnabled = true;
            this.views_cb.Location = new System.Drawing.Point(69, 13);
            this.views_cb.Name = "views_cb";
            this.views_cb.Size = new System.Drawing.Size(617, 21);
            this.views_cb.TabIndex = 16;
            this.views_cb.SelectedIndexChanged += new System.EventHandler(this.views_cb_SelectedIndexChanged);
            // 
            // Functions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(698, 392);
            this.Controls.Add(this.panel1);
            this.Name = "Functions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Выборки с условием";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.QueryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.view_dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox views_cb;
        private System.Windows.Forms.DataGridView view_dgv;
        private System.Windows.Forms.Panel QueryPanel;
        private System.Windows.Forms.Panel FunctionPanel;
    }
}