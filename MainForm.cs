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

            _client = new AnalyticsClient("https://iydeattandance.com.az");

            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;

            cmbStatus.Items.AddRange(new object[]
            {
                "", "Tam", "Gec gəlib", "Tez çıxıb", "Gec gəlib,Tez çıxıb", "Gəlməyib", "İstirahət"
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
                    IşçiAdı = x.EmployeeName,
                    MağazaAdı = x.StoreName,
                    GünlükQrafiki = x.PlannedRange,
                    GirişVaxtı = x.CheckIn?.ToString("HH:mm") ?? "",
                    ÇixişVaxtı = x.CheckOutDisplay,
                    Gecikmə = x.MinutesLate,
                    Autocloced = x.IsAutoCloced,
                    Icazə = x.MinutesEarlyLeave,
                    Status = x.Status,
                    Tarix = x.Date.ToString("yyyy-MM-dd")
                })
                .ToList();

            grid.AutoGenerateColumns = true;
            grid.Columns.Clear();
            grid.DataSource = data;
            grid.Columns[6].Visible = false;
        }

        //private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        //{
        //    if (grid.Columns[e.ColumnIndex].DataPropertyName == "Autocloced")
        //    {
        //        var row = grid.Rows[e.RowIndex].DataBoundItem as EmployeeDayStatusDto;

        //        if (row == null) return;
        //        if (row.CheckOut.HasValue) 
        //        {
        //            if (row.IsAutoCloced)
        //            {
        //                e.Value = $" 🟠 Avtomatik Bağlanıb ({row.CheckOut:HH:mm})";
        //                e.CellStyle.ForeColor = Color.DarkOrange;
        //                e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Italic);
        //            }
        //            else
        //            {
        //                e.Value = row.CheckOut.Value.ToString("HH:mm");
        //            }
        //        }


        //    }
        //}

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void grid_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void grid_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = grid.Rows[e.RowIndex];

            // 🔑 Column name ilə tapırıq
            if (!grid.Columns.Contains("Autocloced"))
                return;

            var cell = row.Cells["Autocloced"];
            if (cell.Value == null) return;

            bool isAutoClosed = false;

            // bool və ya string ola bilər – ikisini də tuturuq
            if (cell.Value is bool b)
                isAutoClosed = b;
            else if (bool.TryParse(cell.Value.ToString(), out var parsed))
                isAutoClosed = parsed;

            if (isAutoClosed)
            {
                // 🟠 Auto-closed dizayn
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                row.DefaultCellStyle.Font = new Font(grid.Font, FontStyle.Italic);
            }
            else
            
            {
                // Normal row (vacib reset)
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = new Font(grid.Font, FontStyle.Regular);
            }

            //grid.Columns[6].Visible = false;
        }

    }
}