using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Iyde.Attendance.Admin.WinForms.Variant3.Api;
using Iyde.Attendance.Admin.WinForms.Variant3.Models;

namespace Iyde.Attendance.Admin.WinForms.Variant3
{
    public partial class MainForm : Form
    {
        private readonly AnalyticsClient _client;
        private EmployeeDayStatusDto[] _allData = Array.Empty<EmployeeDayStatusDto>();

        public MainForm()
        {
            InitializeComponent();

            _client = new AnalyticsClient("https://localhost:59345");

            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;

            cmbStatus.Items.AddRange(new object[]
            {
                "", "OnTime", "Late", "EarlyLeave", "Late+EarlyLeave", "Absent", "DayOff"
            });
            cmbStatus.SelectedIndex = 0;

            cmbStore.Items.AddRange(new object[]
            {
                "", "Ecemi","Nerimanov","Sahil","Genclik","28 may","Neftciler",
                "Hezi Aslanov","Razin","Ehmedli","Sumqayit","Xirdalan",
                "Lokbatan","Gence","Torqoviy","Elmler","Ofis"
            });
            cmbStore.SelectedIndex = 0;
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async Task LoadDataAsync()
        {
            btnLoad.Enabled = false;
            btnLoad.Text = "Yüklənir...";
            try
            {
                var from = dtFrom.Value.Date;
                var to = dtTo.Value.Date;
                var list = await _client.GetRangeAsync(from, to);
                _allData = list.ToArray();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumat yüklənərkən xəta: " + ex.Message);
            }
            finally
            {
                btnLoad.Enabled = true;
                btnLoad.Text = "Yenilə";
            }
        }

        private void ApplyFilters()
        {
            var query = _allData.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var term = txtSearch.Text.Trim().ToLower();
                query = query.Where(x => (x.EmployeeName ?? string.Empty).ToLower().Contains(term));
            }

            if (cmbStore.SelectedItem is string store && !string.IsNullOrWhiteSpace(store))
            {
                query = query.Where(x => string.Equals(x.StoreName, store, StringComparison.OrdinalIgnoreCase));
            }

            if (cmbStatus.SelectedItem is string status && !string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => string.Equals(x.Status, status, StringComparison.OrdinalIgnoreCase));
            }

            var data = query
                .OrderBy(x => x.Date)
                .ThenBy(x => x.StoreName)
                .ThenBy(x => x.EmployeeName)
                .Select(x => new
                {
                    IsciAdi = x.EmployeeName,
                    MagazaAdi = x.StoreName,
                    GunlukQrafiki =x.PlannedRange,
                    GirisVaxti = x.CheckIn?.ToString("HH:mm") ?? "",
                    CixisVaxti = x.CheckOut?.ToString("HH:mm") ?? "",
                    Gecikme = x.MinutesLate,
                    Icaze = x.MinutesEarlyLeave,
                    Status = x.Status,
                    Tarix = x.Date.ToString("yyyy-MM-dd")
                })
                .ToList();

            grid.DataSource = data;
        }
    }
}