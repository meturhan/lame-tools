namespace LameTools
{
    partial class LameTools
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Procont_Refresh = new System.Windows.Forms.Button();
            this.Procont_Calistir = new System.Windows.Forms.Button();
            this.Procont_SeciliOlanlariDurdur = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Procont_TB_Calistir = new System.Windows.Forms.TextBox();
            this.Procont_CBL_ProcessList = new System.Windows.Forms.CheckedListBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.Cikis = new System.Windows.Forms.Button();
            this.Simge = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // tabControl1

            this.tabControl1.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolBar;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(2, 30);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(497, 469);
            this.tabControl1.TabIndex = 0;

            // tabPage1

            this.tabPage1.AllowDrop = true;
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.Procont_Refresh);
            this.tabPage1.Controls.Add(this.Procont_Calistir);
            this.tabPage1.Controls.Add(this.Procont_SeciliOlanlariDurdur);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.Procont_TB_Calistir);
            this.tabPage1.Controls.Add(this.Procont_CBL_ProcessList);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(489, 443);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Procont";

            // Procont_Refresh

            this.Procont_Refresh.BackgroundImage = global::LameTools.Properties.Resources.procont_refresh;
            this.Procont_Refresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Procont_Refresh.FlatAppearance.BorderSize = 0;
            this.Procont_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Procont_Refresh.Location = new System.Drawing.Point(302, 18);
            this.Procont_Refresh.Name = "Procont_Refresh";
            this.Procont_Refresh.Size = new System.Drawing.Size(23, 23);
            this.Procont_Refresh.TabIndex = 5;
            this.Procont_Refresh.UseVisualStyleBackColor = true;
            this.Procont_Refresh.Click += new System.EventHandler(this.Procont_Refresh_Click);

            // Procont_Calistir

            this.Procont_Calistir.Location = new System.Drawing.Point(176, 18);
            this.Procont_Calistir.Name = "Procont_Calistir";
            this.Procont_Calistir.Size = new System.Drawing.Size(35, 23);
            this.Procont_Calistir.TabIndex = 4;
            this.Procont_Calistir.Text = ">";
            this.Procont_Calistir.UseVisualStyleBackColor = true;
            this.Procont_Calistir.MouseLeave += new System.EventHandler(this.Procont_Calistir_MouseLeave);
            this.Procont_Calistir.Click += new System.EventHandler(this.Procont_Calistir_Click);
            this.Procont_Calistir.MouseEnter += new System.EventHandler(this.Procont_Calistir_MouseEnter);

            // Procont_SeciliOlanlariDurdur

            this.Procont_SeciliOlanlariDurdur.Location = new System.Drawing.Point(335, 17);
            this.Procont_SeciliOlanlariDurdur.Name = "Procont_SeciliOlanlariDurdur";
            this.Procont_SeciliOlanlariDurdur.Size = new System.Drawing.Size(147, 23);
            this.Procont_SeciliOlanlariDurdur.TabIndex = 3;
            this.Procont_SeciliOlanlariDurdur.Text = "Se�ili Olanlar� Durdur";
            this.Procont_SeciliOlanlariDurdur.UseVisualStyleBackColor = true;
            this.Procont_SeciliOlanlariDurdur.Click += new System.EventHandler(this.Procont_SeciliOlanlariDurdur_Click);

            // label1

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "�al��t�r : ";

            // Procont_TB_Calistir

            this.Procont_TB_Calistir.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.Procont_TB_Calistir.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
            this.Procont_TB_Calistir.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Procont_TB_Calistir.Location = new System.Drawing.Point(70, 19);
            this.Procont_TB_Calistir.Name = "Procont_TB_Calistir";
            this.Procont_TB_Calistir.Size = new System.Drawing.Size(100, 21);
            this.Procont_TB_Calistir.TabIndex = 1;
            this.Procont_TB_Calistir.Enter += new System.EventHandler(this.Procont_TB_Calistir_Enter);
            this.Procont_TB_Calistir.MouseLeave += new System.EventHandler(this.Procont_TB_Calistir_MouseLeave);
            this.Procont_TB_Calistir.Leave += new System.EventHandler(this.Procont_TB_Calistir_Leave);

            // Procont_CBL_ProcessList

            this.Procont_CBL_ProcessList.CheckOnClick = true;
            this.Procont_CBL_ProcessList.FormattingEnabled = true;
            this.Procont_CBL_ProcessList.Location = new System.Drawing.Point(9, 50);
            this.Procont_CBL_ProcessList.Name = "Procont_CBL_ProcessList";
            this.Procont_CBL_ProcessList.Size = new System.Drawing.Size(473, 379);
            this.Procont_CBL_ProcessList.TabIndex = 0;
            this.Procont_CBL_ProcessList.ThreeDCheckBoxes = true;

            // tabPage3

            this.tabPage3.AllowDrop = true;
            this.tabPage3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(489, 443);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "MCAN";
            this.tabPage3.UseVisualStyleBackColor = true;

            // tabPage2

            this.tabPage2.AllowDrop = true;
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(489, 443);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ERKAN";
            this.tabPage2.UseVisualStyleBackColor = true;

            // tabPage4

            this.tabPage4.AllowDrop = true;
            this.tabPage4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(489, 443);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "TANER";
            this.tabPage4.UseVisualStyleBackColor = true;
            this.tabPage4.Click += new System.EventHandler(this.tabPage4_Click);

            // tabPage5

            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(489, 443);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "SERVET";
            this.tabPage5.UseVisualStyleBackColor = true;

            // Cikis

            this.Cikis.BackColor = System.Drawing.Color.White;
            this.Cikis.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.Cikis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Cikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Cikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cikis.Font = new System.Drawing.Font("Lucida Console", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Cikis.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Cikis.Location = new System.Drawing.Point(474, 4);
            this.Cikis.Name = "Cikis";
            this.Cikis.Size = new System.Drawing.Size(20, 20);
            this.Cikis.TabIndex = 1;
            this.Cikis.Text = "X";
            this.Cikis.UseVisualStyleBackColor = false;
            this.Cikis.Click += new System.EventHandler(this.Cikis_Click);

            // Simge

            this.Simge.BackColor = System.Drawing.Color.White;
            this.Simge.FlatAppearance.BorderColor = System.Drawing.SystemColors.HotTrack;
            this.Simge.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Simge.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Simge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Simge.Font = new System.Drawing.Font("Lucida Console", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Simge.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Simge.Location = new System.Drawing.Point(448, 4);
            this.Simge.Name = "Simge";
            this.Simge.Size = new System.Drawing.Size(20, 20);
            this.Simge.TabIndex = 3;
            this.Simge.Text = "_";
            this.Simge.UseVisualStyleBackColor = false;
            this.Simge.Click += new System.EventHandler(this.Simge_Click);

            // pictureBox1

            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImage = global::LameTools.Properties.Resources.bg1;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(500, 500);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);

            // LameTools

            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.Simge);
            this.Controls.Add(this.Cikis);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LameTools";
            this.Text = "LameTools";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button Cikis;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Button Simge;
        private System.Windows.Forms.CheckedListBox Procont_CBL_ProcessList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Procont_TB_Calistir;
        private System.Windows.Forms.Button Procont_Calistir;
        private System.Windows.Forms.Button Procont_SeciliOlanlariDurdur;
        private System.Windows.Forms.Button Procont_Refresh;
    }
}

