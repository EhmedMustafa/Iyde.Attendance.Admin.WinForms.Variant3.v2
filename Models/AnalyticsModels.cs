using System;
using System.Collections.Generic;

namespace Iyde.Attendance.Admin.WinForms.Variant3.Models
{
    public class EmployeeDayStatusDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
        public int MinutesLate { get; set; }
        public int MinutesEarlyLeave { get; set; }
        public int WorkedMinutes { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public bool IsAutoCloced { get; set; }
        public string PlannedRange { get; set; } = string.Empty;


        public string CheckOutDisplay =>
        CheckOut == null ? "" :
        IsAutoCloced
            ? $"🟠 Avtomatik bağlanıb ({CheckOut:HH:mm})"
            : CheckOut.Value.ToString("HH:mm");
    }

    public class DailyReportDto
    {
        public DateTime Date { get; set; }
        public List<EmployeeDayStatusDto> Items { get; set; } = new();
    }
}