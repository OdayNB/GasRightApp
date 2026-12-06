using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GasRightApp
{
    public partial class ManageRecordsForm : Form
    {
        private List<FuelRecord> records;

        public ManageRecordsForm(List<FuelRecord> sharedRecords)
        {
            InitializeComponent();
            records = sharedRecords;

            cmbProfession.Items.AddRange(new string[]
            {
                "Emergency Responder",
                "Teacher",
                "Delivery / Driver",
                "Regular Citizen"
            });
            cmbProfession.SelectedIndex = 0;

            RefreshList(records);
        }

        private void RefreshList(IEnumerable<FuelRecord> listToShow)
        {
            lstRecords.Items.Clear();
            foreach (var r in listToShow)
            {
                lstRecords.Items.Add(r);
            }
        }

        private void ClearFields()
        {
            txtVin.Clear();
            txtOwner.Clear();
            txtRemaining.Clear();
            cmbProfession.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string vin = txtVin.Text.Trim();
            string owner = txtOwner.Text.Trim();

            if (string.IsNullOrEmpty(vin) || string.IsNullOrEmpty(owner))
            {
                MessageBox.Show("Please enter VIN and Owner Name.");
                return;
            }

            if (records.Any(r => r.Vin.Equals(vin, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("This VIN already exists.");
                return;
            }

            string prof = cmbProfession.SelectedItem.ToString();
            double limit = FuelRecord.GetDefaultLimit(prof);
            double remaining = limit;

            if (!string.IsNullOrWhiteSpace(txtRemaining.Text))
            {
                if (!double.TryParse(txtRemaining.Text.Trim(), out remaining) || remaining < 0 || remaining > limit)
                {
                    MessageBox.Show("Remaining liters must be between 0 and " + limit + ".");
                    return;
                }
            }

            FuelRecord newRecord = new FuelRecord(vin, owner, prof, limit, DateTime.Today, remaining);
            records.Add(newRecord);

            RefreshList(records);
            ClearFields();
            MessageBox.Show("Record added.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FuelRecord selected = lstRecords.SelectedItem as FuelRecord;
            if (selected == null)
            {
                MessageBox.Show("Select a record from the list to update.");
                return;
            }

            string newOwner = txtOwner.Text.Trim();
            if (string.IsNullOrEmpty(newOwner))
            {
                MessageBox.Show("Owner name cannot be empty.");
                return;
            }

            string prof = cmbProfession.SelectedItem.ToString();
            double limit = FuelRecord.GetDefaultLimit(prof);
            double remaining;

            if (!double.TryParse(txtRemaining.Text.Trim(), out remaining) || remaining < 0 || remaining > limit)
            {
                MessageBox.Show("Remaining liters must be between 0 and " + limit + ".");
                return;
            }

            selected.OwnerName = newOwner;
            selected.Profession = prof;
            selected.WeeklyLimit = limit;
            selected.RemainingLiters = remaining;

            RefreshList(records);
            ClearFields();
            MessageBox.Show("Record updated.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FuelRecord selected = lstRecords.SelectedItem as FuelRecord;
            if (selected == null)
            {
                MessageBox.Show("Select a record from the list to delete.");
                return;
            }

            records.Remove(selected);
            RefreshList(records);
            ClearFields();
            MessageBox.Show("Record deleted.");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                RefreshList(records);
                return;
            }

            // LINQ Search by VIN or Owner Name or Profession
            var results = from r in records
                          where r.Vin.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                             || r.OwnerName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                             || r.Profession.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                          select r;

            RefreshList(results);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshList(records);
        }

        private void lstRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            FuelRecord selected = lstRecords.SelectedItem as FuelRecord;
            if (selected != null)
            {
                txtVin.Text = selected.Vin;
                txtOwner.Text = selected.OwnerName;
                cmbProfession.SelectedItem = selected.Profession;
                txtRemaining.Text = selected.RemainingLiters.ToString();
            }
        }
    }
}