using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GasRightApp
{
    public partial class Form1 : Form
    {
        private List<FuelRecord> records = new List<FuelRecord>();

        public Form1()
        {
            InitializeComponent();
            SeedData();
        }

        private void SeedData()
        {
            records.Add(new FuelRecord("VIN1001", "Ali Mansour", "Emergency Responder", 100, DateTime.Today.AddDays(-2), 65));
            records.Add(new FuelRecord("VIN1002", "Nadia Haddad", "Teacher", 40, DateTime.Today.AddDays(-1), 25));
            records.Add(new FuelRecord("VIN1003", "Fadi Khoury", "Delivery / Driver", 60, DateTime.Today.AddDays(-4), 0));
            records.Add(new FuelRecord("VIN1004", "Layla Saab", "Regular Citizen", 30, DateTime.Today.AddDays(-3), 30));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (user == "admin" && pass == "1234")
            {
                txtPass.Clear();
                this.Hide();

                StationForm stationForm = new StationForm(records);
                stationForm.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPass.Clear();
            txtUser.Focus();
        }
    }
}