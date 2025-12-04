using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Iyde.Attendance.Admin.WinForms.Variant3.Models;

namespace Iyde.Attendance.Admin.WinForms.Variant3.Api
{
    public class AnalyticsClient
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public AnalyticsClient(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _http = new HttpClient();
        }

        public async Task<List<EmployeeDayStatusDto>> GetDailyAsync(DateTime date)
        {
            var url = $"{_baseUrl}/api/analytics/daily?date={date:yyyy-MM-dd}";
            var resp = await _http.GetFromJsonAsync<DailyReportDto>(url);
            return resp?.Items ?? new List<EmployeeDayStatusDto>();
        }

        public async Task<List<EmployeeDayStatusDto>> GetRangeAsync(DateTime from, DateTime to)
        {
            var result = new List<EmployeeDayStatusDto>();
            for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
            {
                var items = await GetDailyAsync(d);
                result.AddRange(items);
            }
            return result;
        }
    }
}