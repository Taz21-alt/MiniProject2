namespace MiniProject2
{
    partial class Booking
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
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblMatchDate = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblMatch = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblNoTickets = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.radSuite = new System.Windows.Forms.RadioButton();
            this.radGenOpen = new System.Windows.Forms.RadioButton();
            this.radBehindS = new System.Windows.Forms.RadioButton();
            this.radBestInS = new System.Windows.Forms.RadioButton();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkFullHS = new System.Windows.Forms.CheckBox();
            this.chkParking = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.NUDNoPeople = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cboMatch = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.makeABookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNoPeople)).BeginInit();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(198, 564);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(31, 16);
            this.lblTotalCost.TabIndex = 39;
            this.lblTotalCost.Text = "0.00";
            // 
            // lblMatchDate
            // 
            this.lblMatchDate.AutoSize = true;
            this.lblMatchDate.Location = new System.Drawing.Point(659, 489);
            this.lblMatchDate.Name = "lblMatchDate";
            this.lblMatchDate.Size = new System.Drawing.Size(31, 16);
            this.lblMatchDate.TabIndex = 37;
            this.lblMatchDate.Text = "XXX";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(598, 489);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(22, 16);
            this.label9.TabIndex = 36;
            this.label9.Text = "on";
            // 
            // lblMatch
            // 
            this.lblMatch.AutoSize = true;
            this.lblMatch.Location = new System.Drawing.Point(428, 489);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(31, 16);
            this.lblMatch.TabIndex = 35;
            this.lblMatch.Text = "XXX";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(333, 489);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 16);
            this.label7.TabIndex = 34;
            this.label7.Text = "ticket(s) for";
            // 
            // lblNoTickets
            // 
            this.lblNoTickets.AutoSize = true;
            this.lblNoTickets.Location = new System.Drawing.Point(175, 489);
            this.lblNoTickets.Name = "lblNoTickets";
            this.lblNoTickets.Size = new System.Drawing.Size(14, 16);
            this.lblNoTickets.TabIndex = 33;
            this.lblNoTickets.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 489);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 16);
            this.label5.TabIndex = 32;
            this.label5.Text = "You have booked";
            // 
            // radSuite
            // 
            this.radSuite.AutoSize = true;
            this.radSuite.Location = new System.Drawing.Point(20, 166);
            this.radSuite.Name = "radSuite";
            this.radSuite.Size = new System.Drawing.Size(58, 20);
            this.radSuite.TabIndex = 3;
            this.radSuite.TabStop = true;
            this.radSuite.Text = "Suite";
            this.radSuite.UseVisualStyleBackColor = true;
            // 
            // radGenOpen
            // 
            this.radGenOpen.AutoSize = true;
            this.radGenOpen.Location = new System.Drawing.Point(20, 81);
            this.radGenOpen.Name = "radGenOpen";
            this.radGenOpen.Size = new System.Drawing.Size(110, 20);
            this.radGenOpen.TabIndex = 2;
            this.radGenOpen.TabStop = true;
            this.radGenOpen.Text = "General open";
            this.radGenOpen.UseVisualStyleBackColor = true;
            // 
            // radBehindS
            // 
            this.radBehindS.AutoSize = true;
            this.radBehindS.Location = new System.Drawing.Point(20, 124);
            this.radBehindS.Name = "radBehindS";
            this.radBehindS.Size = new System.Drawing.Size(165, 20);
            this.radBehindS.TabIndex = 1;
            this.radBehindS.TabStop = true;
            this.radBehindS.Text = "Behind stumps (lowest)";
            this.radBehindS.UseVisualStyleBackColor = true;
            // 
            // radBestInS
            // 
            this.radBestInS.AutoSize = true;
            this.radBestInS.Location = new System.Drawing.Point(20, 37);
            this.radBestInS.Name = "radBestInS";
            this.radBestInS.Size = new System.Drawing.Size(108, 20);
            this.radBestInS.TabIndex = 0;
            this.radBestInS.TabStop = true;
            this.radBestInS.Text = "Best in sands";
            this.radBestInS.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(37, 564);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(127, 16);
            this.label11.TabIndex = 38;
            this.label11.Text = "The total cost will be";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radSuite);
            this.groupBox1.Controls.Add(this.radGenOpen);
            this.groupBox1.Controls.Add(this.radBehindS);
            this.groupBox1.Controls.Add(this.radBestInS);
            this.groupBox1.Location = new System.Drawing.Point(662, 170);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(283, 208);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Seating";
            // 
            // chkFullHS
            // 
            this.chkFullHS.AutoSize = true;
            this.chkFullHS.Location = new System.Drawing.Point(287, 385);
            this.chkFullHS.Name = "chkFullHS";
            this.chkFullHS.Size = new System.Drawing.Size(172, 20);
            this.chkFullHS.TabIndex = 30;
            this.chkFullHS.Text = "Full Hospitality Service?";
            this.chkFullHS.UseVisualStyleBackColor = true;
            // 
            // chkParking
            // 
            this.chkParking.AutoSize = true;
            this.chkParking.Location = new System.Drawing.Point(67, 385);
            this.chkParking.Name = "chkParking";
            this.chkParking.Size = new System.Drawing.Size(141, 20);
            this.chkParking.TabIndex = 29;
            this.chkParking.Text = "Parking Required?";
            this.chkParking.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 299);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 16);
            this.label4.TabIndex = 27;
            this.label4.Text = "Date";
            // 
            // NUDNoPeople
            // 
            this.NUDNoPeople.Location = new System.Drawing.Point(191, 233);
            this.NUDNoPeople.Name = "NUDNoPeople";
            this.NUDNoPeople.Size = new System.Drawing.Size(120, 22);
            this.NUDNoPeople.TabIndex = 26;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 239);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 16);
            this.label3.TabIndex = 25;
            this.label3.Text = "Number of people";
            // 
            // cboMatch
            // 
            this.cboMatch.FormattingEnabled = true;
            this.cboMatch.Location = new System.Drawing.Point(190, 170);
            this.cboMatch.Name = "cboMatch";
            this.cboMatch.Size = new System.Drawing.Size(121, 24);
            this.cboMatch.TabIndex = 24;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 16);
            this.label2.TabIndex = 23;
            this.label2.Text = "Match";
            // 
            // makeABookingToolStripMenuItem
            // 
            this.makeABookingToolStripMenuItem.Name = "makeABookingToolStripMenuItem";
            this.makeABookingToolStripMenuItem.Size = new System.Drawing.Size(130, 24);
            this.makeABookingToolStripMenuItem.Text = "Make a booking";
            this.makeABookingToolStripMenuItem.Click += new System.EventHandler(this.makeABookingToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(190, 294);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 22);
            this.dtpDate.TabIndex = 28;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(390, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 29);
            this.label1.TabIndex = 20;
            this.label1.Text = "STARS 2024";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(976, 24);
            this.menuStrip1.TabIndex = 21;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.makeABookingToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(976, 28);
            this.menuStrip2.TabIndex = 22;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // Booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 606);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.lblMatchDate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblMatch);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblNoTickets);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkFullHS);
            this.Controls.Add(this.chkParking);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.NUDNoPeople);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboMatch);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.Name = "Booking";
            this.Text = "Booking";
            this.Load += new System.EventHandler(this.Booking_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNoPeople)).EndInit();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblMatchDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblMatch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblNoTickets;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton radSuite;
        private System.Windows.Forms.RadioButton radGenOpen;
        private System.Windows.Forms.RadioButton radBehindS;
        private System.Windows.Forms.RadioButton radBestInS;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkFullHS;
        private System.Windows.Forms.CheckBox chkParking;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown NUDNoPeople;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboMatch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem makeABookingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
    }
}