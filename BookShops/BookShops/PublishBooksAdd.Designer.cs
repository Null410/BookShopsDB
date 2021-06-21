namespace BookShops
{
    partial class PublishBooksAdd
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.year_publish_nud = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.publish_cb = new System.Windows.Forms.ComboBox();
            this.city_l = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.year_open_l = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.phone_l = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.year_publish_nud)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(452, 180);
            this.panel1.TabIndex = 12;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.year_publish_nud, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.label12, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.publish_cb, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.city_l, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.year_open_l, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.phone_l, 1, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 14);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.00096F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.00095F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.9983F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.99979F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(442, 127);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // year_publish_nud
            // 
            this.year_publish_nud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.year_publish_nud.Location = new System.Drawing.Point(123, 103);
            this.year_publish_nud.Maximum = new decimal(new int[] {
            2021,
            0,
            0,
            0});
            this.year_publish_nud.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.year_publish_nud.Name = "year_publish_nud";
            this.year_publish_nud.Size = new System.Drawing.Size(316, 20);
            this.year_publish_nud.TabIndex = 4;
            this.year_publish_nud.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 107);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(73, 13);
            this.label12.TabIndex = 1;
            this.label12.Text = "Год издания:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Издательство:";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 56);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Год создания:";
            // 
            // publish_cb
            // 
            this.publish_cb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.publish_cb.FormattingEnabled = true;
            this.publish_cb.Location = new System.Drawing.Point(123, 3);
            this.publish_cb.Name = "publish_cb";
            this.publish_cb.Size = new System.Drawing.Size(316, 21);
            this.publish_cb.TabIndex = 2;
            this.publish_cb.Tag = "";
            this.publish_cb.SelectedIndexChanged += new System.EventHandler(this.publish_cb_SelectedIndexChanged_1);
            // 
            // city_l
            // 
            this.city_l.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.city_l.AutoSize = true;
            this.city_l.Location = new System.Drawing.Point(123, 31);
            this.city_l.Name = "city_l";
            this.city_l.Size = new System.Drawing.Size(28, 13);
            this.city_l.TabIndex = 1;
            this.city_l.Text = "citi_l";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Город (Страна):";
            // 
            // year_open_l
            // 
            this.year_open_l.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.year_open_l.AutoSize = true;
            this.year_open_l.Location = new System.Drawing.Point(123, 56);
            this.year_open_l.Name = "year_open_l";
            this.year_open_l.Size = new System.Drawing.Size(65, 13);
            this.year_open_l.TabIndex = 1;
            this.year_open_l.Text = "year_open_l";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Телефон:";
            // 
            // phone_l
            // 
            this.phone_l.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.phone_l.AutoSize = true;
            this.phone_l.Location = new System.Drawing.Point(123, 81);
            this.phone_l.Name = "phone_l";
            this.phone_l.Size = new System.Drawing.Size(45, 13);
            this.phone_l.TabIndex = 1;
            this.phone_l.Text = "phone_l";
            // 
            // button5
            // 
            this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button5.Location = new System.Drawing.Point(374, 150);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 10;
            this.button5.Text = "Добавить";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // PublishBooksAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(452, 180);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(468, 218);
            this.Name = "PublishBooksAdd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PublishBooks";
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.year_publish_nud)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown year_publish_nud;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label city_l;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox publish_cb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label year_open_l;
        private System.Windows.Forms.Label phone_l;
    }
}