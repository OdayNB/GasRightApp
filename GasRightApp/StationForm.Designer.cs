namespace GasRightApp
{
    partial class StationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblVin;
        private System.Windows.Forms.TextBox txtVinSearch;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.Label lblProfession;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.Label lblLastFill;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtLiters;
        private System.Windows.Forms.Button btnServe;
        private System.Windows.Forms.Button btnManage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblVin = new System.Windows.Forms.Label();
            this.txtVinSearch = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblLastFill = new System.Windows.Forms.Label();
            this.lblLimit = new System.Windows.Forms.Label();
            this.lblProfession = new System.Windows.Forms.Label();
            this.lblOwner = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtLiters = new System.Windows.Forms.TextBox();
            this.btnServe = new System.Windows.Forms.Button();
            this.btnManage = new System.Windows.Forms.Button();
            this.grpInfo.SuspendLayout();
            this.SuspendLayout();

            // lblHeader
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(25, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(350, 28);
            this.lblHeader.Text = "GasRight - Fuel Station Check";

            // lblVin
            this.lblVin.Location = new System.Drawing.Point(25, 58);
            this.lblVin.Name = "lblVin";
            this.lblVin.Size = new System.Drawing.Size(75, 23);
            this.lblVin.Text = "Car VIN:";

            // txtVinSearch
            this.txtVinSearch.Location = new System.Drawing.Point(105, 55);
            this.txtVinSearch.Name = "txtVinSearch";
            this.txtVinSearch.Size = new System.Drawing.Size(165, 23);

            // btnCheck
            this.btnCheck.Location = new System.Drawing.Point(280, 54);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(95, 25);
            this.btnCheck.Text = "Check VIN";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            // grpInfo
            this.grpInfo.Controls.Add(this.lblRemaining);
            this.grpInfo.Controls.Add(this.lblLastFill);
            this.grpInfo.Controls.Add(this.lblLimit);
            this.grpInfo.Controls.Add(this.lblProfession);
            this.grpInfo.Controls.Add(this.lblOwner);
            this.grpInfo.Location = new System.Drawing.Point(25, 92);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(350, 150);
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Vehicle & Quota Info";

            // lblOwner
            this.lblOwner.Location = new System.Drawing.Point(15, 25);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(320, 20);
            this.lblOwner.Text = "Owner: -";

            // lblProfession
            this.lblProfession.Location = new System.Drawing.Point(15, 48);
            this.lblProfession.Name = "lblProfession";
            this.lblProfession.Size = new System.Drawing.Size(320, 20);
            this.lblProfession.Text = "Profession: -";

            // lblLimit
            this.lblLimit.Location = new System.Drawing.Point(15, 71);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new System.Drawing.Size(320, 20);
            this.lblLimit.Text = "Weekly Limit: -";

            // lblLastFill
            this.lblLastFill.Location = new System.Drawing.Point(15, 94);
            this.lblLastFill.Name = "lblLastFill";
            this.lblLastFill.Size = new System.Drawing.Size(320, 20);
            this.lblLastFill.Text = "Last Fill Date: -";

            // lblRemaining
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.Location = new System.Drawing.Point(15, 118);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(320, 22);
            this.lblRemaining.Text = "Remaining This Week: -";

            // lblAmount
            this.lblAmount.Location = new System.Drawing.Point(25, 258);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(110, 23);
            this.lblAmount.Text = "Liters to Fill:";

            // txtLiters
            this.txtLiters.Location = new System.Drawing.Point(140, 255);
            this.txtLiters.Name = "txtLiters";
            this.txtLiters.Size = new System.Drawing.Size(100, 23);

            // btnServe
            this.btnServe.BackColor = System.Drawing.Color.SeaGreen;
            this.btnServe.ForeColor = System.Drawing.Color.White;
            this.btnServe.Location = new System.Drawing.Point(250, 254);
            this.btnServe.Name = "btnServe";
            this.btnServe.Size = new System.Drawing.Size(125, 26);
            this.btnServe.Text = "Serve Fuel";
            this.btnServe.UseVisualStyleBackColor = false;
            this.btnServe.Click += new System.EventHandler(this.btnServe_Click);

            // btnManage
            this.btnManage.Location = new System.Drawing.Point(25, 298);
            this.btnManage.Name = "btnManage";
            this.btnManage.Size = new System.Drawing.Size(350, 32);
            this.btnManage.Text = "Manage Records & Search (LINQ)";
            this.btnManage.Click += new System.EventHandler(this.btnManage_Click);

            // StationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.Controls.Add(this.btnManage);
            this.Controls.Add(this.btnServe);
            this.Controls.Add(this.txtLiters);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtVinSearch);
            this.Controls.Add(this.lblVin);
            this.Controls.Add(this.lblHeader);
            this.Name = "StationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GasRight - Station";
            this.grpInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}