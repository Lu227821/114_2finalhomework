using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace WebApplication1.Pages.Records
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Record> Items { get; set; } = new List<Record>();

        // 綁定欄位
        [BindProperty(SupportsGet = true)]
        public string? 搜尋店家編號 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? 搜尋店家名稱 { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? 搜尋類別代碼 { get; set; }

        // ========================================================
        // 新增：聯絡電話搜尋綁定欄位
        // ========================================================
        [BindProperty(SupportsGet = true)]
        public string? 搜尋聯絡電話 { get; set; }

        public int TotalCount { get; set; }

        public string CityChartLabels { get; set; } = "[]";
        public string CityChartData { get; set; } = "[]";
        public string YearChartLabels { get; set; } = "[]";
        public string YearChartData { get; set; } = "[]";

        public void OnGet()
        {
            var query = _context.Records.AsQueryable();

            // 過濾條件
            if (!string.IsNullOrEmpty(搜尋店家編號))
            {
                query = query.Where(r => r.StoreNo != null && r.StoreNo.Contains(搜尋店家編號));
            }

            if (!string.IsNullOrEmpty(搜尋店家名稱))
            {
                query = query.Where(r => r.StoreName != null && r.StoreName.Contains(搜尋店家名稱));
            }

            if (!string.IsNullOrEmpty(搜尋類別代碼))
            {
                query = query.Where(r => r.ClassType != null && r.ClassType.Contains(搜尋類別代碼));
            }

            // ========================================================
            // 新增：聯絡電話的過濾邏輯 (模糊比對)
            // ========================================================
            if (!string.IsNullOrEmpty(搜尋聯絡電話))
            {
                query = query.Where(r => r.ContactTel != null && r.ContactTel.Contains(搜尋聯絡電話));
            }

            Items = query.ToList();
            TotalCount = Items.Count;

            // 圓餅圖：統計各縣市商店數量 (智慧型多格式相容版)
            var taiwanCities = new List<string> {
                "基隆市", "台北市", "臺北市", "新北市", "桃園市", "新竹市", "新竹縣",
                "苗栗縣", "台中市", "臺中市", "彰化縣", "南投縣", "雲林縣", "嘉義市",
                "嘉義縣", "台南市", "臺南市", "高雄市", "屏東縣", "宜蘭縣", "花蓮縣",
                "台東縣", "臺東縣", "澎湖縣", "金門縣", "連江縣"
            };

            var cityStats = Items
                .Where(x => !string.IsNullOrEmpty(x.StoreAddr))
                .Select(x => {
                    string foundCity = taiwanCities.FirstOrDefault(city => x.StoreAddr.Contains(city)) ?? "其他";
                    if (foundCity.StartsWith("臺")) foundCity = "台" + foundCity.Substring(1);
                    return foundCity;
                })
                .GroupBy(city => city)
                .Select(g => new { CityName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            var cityLabels = cityStats.Select(x => x.CityName).ToArray();
            var cityData = cityStats.Select(x => x.Count).ToArray();

            CityChartLabels = JsonSerializer.Serialize(cityLabels);
            CityChartData = JsonSerializer.Serialize(cityData);

            // 長條圖展示資料
            string[] years = { "2020", "2021", "2022", "2023", "2024" };
            int[] yearCounts = { 30, 45, 60, 85, 110 };

            YearChartLabels = JsonSerializer.Serialize(years);
            YearChartData = JsonSerializer.Serialize(yearCounts);
        }
    }
}