using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SearchApp
{
    public partial class Form1 : Form
    {
        HttpClient http = CreateHttpClient();

        TextBox txtQuery = new() { Left = 10, Top = 10, Width = 300, Text = "кошки" };
        Button btnSearch = new() { Left = 320, Top = 8, Width = 120, Text = "Найти" };

        CheckBox cbWiki = new() { Left = 10, Top = 40, Width = 120, Text = "Wikipedia", Checked = true };
        CheckBox cbBing = new() { Left = 130, Top = 40, Width = 140, Text = "Bing" };
        CheckBox cbOpenverse = new() { Left = 270, Top = 40, Width = 140, Text = "Openverse (img)" };
        CheckBox cbBingImg = new() { Left = 410, Top = 40, Width = 140, Text = "Bing Images" };

        Button btnImages = new() { Left = 450, Top = 8, Width = 120, Text = "Картинки" };

        RichTextBox rtbText = new() { Left = 10, Top = 75, Width = 560, Height = 250, ReadOnly = true };
        FlowLayoutPanel pnlImages = new() { Left = 10, Top = 335, Width = 560, Height = 200, AutoScroll = true };

        public Form1()
        {
            InitializeComponent();
            Text = "Search App (HTTP)";
            Width = 600;
            Height = 600;

            Controls.AddRange(new Control[] { txtQuery, btnSearch, cbWiki, cbBing, cbOpenverse, cbBingImg, btnImages, rtbText, pnlImages });

            btnSearch.Click += async (s, e) => await SearchText();
            btnImages.Click += async (s, e) => await SearchImages();
        }

        static HttpClient CreateHttpClient()
        {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            c.DefaultRequestHeaders.UserAgent.ParseAdd("SearchApp/1.0 (student project; contact: student@example.com)");
            c.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/json;q=0.9,*/*;q=0.8");
            return c;
        }

        private async Task SearchText()
        {
            rtbText.Clear();
            var q = txtQuery.Text.Trim();
            if (q == "") return;

            if (cbWiki.Checked)
                rtbText.AppendText("=== Wikipedia ===\n" + await SearchWikipedia(q) + "\n\n");

            if (cbBing.Checked)
                rtbText.AppendText("=== Bing ===\n" + await SearchBing(q) + "\n\n");
        }

        private async Task SearchImages()
        {
            pnlImages.Controls.Clear();
            var q = txtQuery.Text.Trim();
            if (q == "") return;

            if (cbOpenverse.Checked)
            {
                var urls = await SearchOpenverse(q);
                await LoadImages(urls);
            }

            if (cbBingImg.Checked)
            {
                var urls = await SearchBingImages(q);
                await LoadImages(urls);
            }
        }

        private async Task LoadImages(List<string> urls)
        {
            foreach (var url in urls)
            {
                try
                {
                    var bytes = await http.GetByteArrayAsync(url);
                    using var ms = new MemoryStream(bytes);
                    var img = new PictureBox
                    {
                        Image = Image.FromStream(ms),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Width = 120,
                        Height = 120
                    };
                    pnlImages.Controls.Add(img);
                }
                catch { }
            }
        }

        private async Task<string> SearchWikipedia(string q)
        {
            try
            {
                var url = $"https://ru.wikipedia.org/w/api.php?action=query&list=search&srsearch={Uri.EscapeDataString(q)}&format=json";
                var json = await http.GetStringAsync(url);
                using var doc = JsonDocument.Parse(json);
                var arr = doc.RootElement.GetProperty("query").GetProperty("search");
                var lines = new List<string>();
                foreach (var el in arr.EnumerateArray().Take(10))
                {
                    var title = el.GetProperty("title").GetString();
                    var snip = Regex.Replace(el.GetProperty("snippet").GetString() ?? "", "<.*?>", "");
                    lines.Add($"• {title}\n  {snip}");
                }
                return string.Join("\n", lines);
            }
            catch (Exception ex) { return $"[err] {ex.Message}"; }
        }

        private async Task<string> SearchBing(string q)
        {
            try
            {
                var url = $"https://www.bing.com/search?q={Uri.EscapeDataString(q)}";
                var html = await http.GetStringAsync(url);
                var matches = Regex.Matches(html, "<h2><a[^>]+href=\"([^\"]+)\"[^>]*>(.*?)</a></h2>", RegexOptions.Singleline);
                var lines = new List<string>();
                foreach (Match m in matches.Cast<Match>().Take(10))
                {
                    var href = m.Groups[1].Value;
                    var title = Regex.Replace(m.Groups[2].Value, "<.*?>", "");
                    lines.Add($"• {title}\n  {href}");
                }
                if (lines.Count == 0) return "[no results parsed]";
                return string.Join("\n", lines);
            }
            catch (Exception ex) { return $"[err] {ex.Message}"; }
        }

        private async Task<List<string>> SearchOpenverse(string q)
        {
            var list = new List<string>();
            try
            {
                var url = $"https://api.openverse.org/v1/images/?q={Uri.EscapeDataString(q)}&page_size=12";
                var resp = await http.GetAsync(url);
                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                foreach (var el in doc.RootElement.GetProperty("results").EnumerateArray())
                {
                    var u = el.GetProperty("url").GetString();
                    if (!string.IsNullOrEmpty(u)) list.Add(u);
                }
            }
            catch { }
            return list;
        }

        private async Task<List<string>> SearchBingImages(string q)
        {
            var list = new List<string>();
            try
            {
                var url = $"https://www.bing.com/images/search?q={Uri.EscapeDataString(q)}";
                var html = await http.GetStringAsync(url);
                var matches = Regex.Matches(html, "murl&quot;:&quot;(.*?)&quot;");
                foreach (Match m in matches.Cast<Match>().Take(12))
                    list.Add(m.Groups[1].Value);
            }
            catch { }
            return list;
        }
    }
}