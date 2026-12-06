using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GasRightApp
{
    public partial class StationForm : Form
    {
        private List<FuelRecord> records;
        private FuelRecord currentRecord = null;

        public StationForm(List<FuelRecord> sharedRecords)
        {
            InitializeComponent();
            records = sharedRecords;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string vin = txtVinSearch.Text.Trim();
            if (string.IsNullOrEmpty(vin))
            {
                MessageBox.Show("Please enter a VIN number.");
                return;
            }

            currentRecord = records.FirstOrDefault(r => r.Vin.Equals(vin, StringComparison.OrdinalIgnoreCase));

            if (currentRecord == null)
            {
                ClearInfo();
                MessageBox.Show("VIN not found in system.");
                return;
            }

            DisplayInfo(currentRecord);
        }

        private void DisplayInfo(FuelRecord r)
        {
            lblOwner.Text = "Owner: " + r.OwnerName;
            lblProfession.Text = "Profession: " + r.Profession;
            lblLimit.Text = "Weekly Limit: " + r.WeeklyLimit + " Liters";
            lblLastFill.Text = "Last Fill Date: " + r.LastFillDate.ToShortDateString();
            lblRemaining.Text = "Remaining This Week: " + r.RemainingLiters + " Liters";
        }

        private void ClearInfo()
        {
            lblOwner.Text = "Owner: -";
            lblProfession.Text = "Profession: -";
            lblLimit.Text = "Weekly Limit: -";
            lblLastFill.Text = "Last Fill Date: -";
            lblRemaining.Text = "Remaining This Week: -";
        }

        private void btnServe_Click(object sender, EventArgs e)
        {
            if (currentRecord == null)
            {
                MessageBox.Show("Check a VIN first.");
                return;
            }

            if (currentRecord.RemainingLiters <= 0)
            {
                MessageBox.Show("Weekly fuel quota is finished. Do not serve.", "Quota Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double liters;
            if (!double.TryParse(txtLiters.Text.Trim(), out liters) || liters <= 0)
            {
                MessageBox.Show("Enter a valid positive number of liters.");
                return;
            }

            if (liters > currentRecord.RemainingLiters)
            {
                MessageBox.Show("Requested liters exceed remaining weekly quota (" + currentRecord.RemainingLiters + "L).");
                return;
            }

            currentRecord.RemainingLiters -= liters;
            currentRecord.LastFillDate = DateTime.Today;
            txtLiters.Clear();
            DisplayInfo(currentRecord);
            MessageBox.Show("Fuel served successfully.");
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            ManageRecordsForm manageForm = new ManageRecordsForm(records);
            manageForm.ShowDialog();

            if (currentRecord != null)
            {
                var updated = records.FirstOrDefault(r => r.Vin == currentRecord.Vin);
                if (updated != null)
                {
                    currentRecord = updated;
                    DisplayInfo(currentRecord);
                }
                else
                {
                    currentRecord = null;
                    ClearInfo();
                }
            }
        }
    }
}