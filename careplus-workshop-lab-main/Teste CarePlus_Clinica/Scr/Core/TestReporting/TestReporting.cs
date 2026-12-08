using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace CarePlusClinica.TestesFuncionais.Support
{
    public static class TestReporting
    {
        private sealed class TestContext
        {
            public DateTime Start { get; init; }
            public string ClassName { get; init; } = string.Empty;
        }

        private sealed class TestResult
        {
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            [JsonPropertyName("className")]
            public string ClassName { get; set; } = string.Empty;

            [JsonPropertyName("status")]
            public string Status { get; set; } = string.Empty;

            [JsonPropertyName("durationMs")]
            public long DurationMs { get; set; }

            [JsonPropertyName("screenshotPath")]
            public string ScreenshotPath { get; set; } = string.Empty;

            [JsonPropertyName("timestamp")]
            public DateTime Timestamp { get; set; }

            [JsonPropertyName("testedUrl")]
            public string TestedUrl { get; set; } = string.Empty;

            [JsonPropertyName("errorMessage")]
            public string ErrorMessage { get; set; } = string.Empty;

            [JsonPropertyName("videoPath")]
            public string VideoPath { get; set; } = string.Empty;
        }

        private static readonly AsyncLocal<TestContext?> CurrentContext = new();
        private static readonly object ReportLock = new();
        private static readonly List<TestResult> Results = new();
        private static readonly Dictionary<string, string> SuiteVideos = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> _usedVideoPaths = new(StringComparer.OrdinalIgnoreCase);
        private static readonly List<string> _recordedVideoPaths = new();
        private static string _lastSuiteName = string.Empty;

        private static readonly string BaseDir = AppContext.BaseDirectory;
        private static readonly string ReportDir = Path.Combine(BaseDir, "TestReport");
        private static readonly string ScreenshotsDir = Path.Combine(BaseDir, "TestReport", "screenshots");

        public static readonly string VideosDir = Path.Combine(BaseDir, "TestReport", "videos");
        public static readonly string ArquivoUpLoadsDir = Path.Combine(BaseDir, "ArquivoUpLoads");
        public static readonly string DownloadsDir = Path.Combine(ArquivoUpLoadsDir, "downloads");
        public static readonly string UploadsDir = Path.Combine(ArquivoUpLoadsDir, "uploads");

        private static readonly string SessionTimestamp = DateTime.Now.ToString("dd-MM-yyyy HH'h'mm");

        public static SetUpTearDown? CurrentFixture { get; set; }

        public static long MaxReportSizeBytes { get; set; } =
            long.TryParse(Environment.GetEnvironmentVariable("REPORT_MAX_MB"), out var mb) && mb > 0
                ? mb * 1024L * 1024L
                : 61L * 1024L * 1024L;

        private static bool? _isHeadlessOverride;

        public static bool IsHeadless
        {
            get => _isHeadlessOverride ?? SetUpTearDown.Headless;
            set => _isHeadlessOverride = value;
        }

        static TestReporting()
        {
            AppDomain.CurrentDomain.ProcessExit += (_, _) => GenerateReport();
            AppDomain.CurrentDomain.DomainUnload += (_, _) => GenerateReport();
        }

        public static void EnsureDirectoriesCreated()
        {
            Directory.CreateDirectory(DownloadsDir);
            Directory.CreateDirectory(UploadsDir);
            Directory.CreateDirectory(ScreenshotsDir);
            Directory.CreateDirectory(VideosDir);
        }

        public static void Begin(
            SetUpTearDown? fixture = null,
            [System.Runtime.CompilerServices.CallerFilePath] string filePath = "")
        {
            EnsureDirectoriesCreated();

            string? className = null;
            try
            {
                var stack = new StackTrace();
                var callerFrame = stack.GetFrames()?.FirstOrDefault(f =>
                {
                    var t = f.GetMethod()?.DeclaringType;
                    return t != null && t != typeof(TestReporting) && t != typeof(SetUpTearDown);
                });
                className = callerFrame?.GetMethod()?.DeclaringType?.Name;
            }
            catch { }

            if (string.IsNullOrEmpty(className))
                className = Path.GetFileNameWithoutExtension(filePath);

            if (string.IsNullOrEmpty(className))
                className = "ClasseDesconhecida";

            lock (ReportLock)
            {
                _lastSuiteName = className;
            }

            var f = fixture ?? CurrentFixture;
            if (f != null && string.IsNullOrEmpty(f.SuiteName))
                f.SuiteName = className;

            CurrentContext.Value = new TestContext
            {
                Start = DateTime.Now,
                ClassName = className
            };
        }

        public static void RegisterVideo(string videoPath, string suiteName = "")
        {
            if (IsHeadless || string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
                return;

            lock (ReportLock)
            {
                var target = !string.IsNullOrWhiteSpace(suiteName) ? suiteName : _lastSuiteName;
                if (!string.IsNullOrWhiteSpace(target))
                {
                    SuiteVideos[target] = videoPath;
                    _usedVideoPaths.Add(videoPath);
                }

                if (!_recordedVideoPaths.Contains(videoPath, StringComparer.OrdinalIgnoreCase))
                    _recordedVideoPaths.Add(videoPath);

                if (!string.IsNullOrWhiteSpace(target))
                {
                    foreach (var r in Results)
                    {
                        if (string.Equals(r.ClassName, target, StringComparison.OrdinalIgnoreCase) &&
                            (string.IsNullOrEmpty(r.VideoPath) || !File.Exists(r.VideoPath)))
                        {
                            r.VideoPath = videoPath;
                        }
                    }
                }
            }
        }

        public static async Task EndAsync(
            IPage page,
            bool success,
            Exception? exception = null,
            [System.Runtime.CompilerServices.CallerMemberName] string testName = "")
        {
            if (IsHeadless) return;

            var context = CurrentContext.Value;
            var className = context?.ClassName;
            var durationMs = context != null ? (long)(DateTime.Now - context.Start).TotalMilliseconds : 0L;

            if (string.IsNullOrWhiteSpace(className))
            {
                lock (ReportLock)
                {
                    className = !string.IsNullOrWhiteSpace(_lastSuiteName) ? _lastSuiteName : "ClasseDesconhecida";
                }
            }

            string screenshotPath = string.Empty;
            try
            {
                var shotDir = Path.Combine(ScreenshotsDir, string.IsNullOrEmpty(testName) ? "Teste" : testName);
                Directory.CreateDirectory(shotDir);
                screenshotPath = Path.Combine(shotDir, "final.png");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = false });
            }
            catch { }

            string suiteVideo = string.Empty;
            lock (ReportLock)
            {
                if (SuiteVideos.TryGetValue(className, out var sv) && File.Exists(sv))
                {
                    suiteVideo = sv;
                }
            }

            var result = new TestResult
            {
                Name = string.IsNullOrEmpty(testName) ? "TesteDesconhecido" : testName,
                ClassName = className,
                Status = success ? "Passed" : "Failed",
                DurationMs = durationMs,
                ScreenshotPath = screenshotPath,
                Timestamp = DateTime.Now,
                TestedUrl = page?.Url ?? string.Empty,
                ErrorMessage = exception?.ToString() ?? string.Empty,
                VideoPath = suiteVideo
            };

            lock (ReportLock)
            {
                Results.RemoveAll(r => r.ClassName == result.ClassName && r.Name == result.Name);
                Results.Add(result);
            }

            try { GenerateReport(); } catch { }
        }

        public static void GenerateReport()
        {
            if (IsHeadless) return;

            lock (ReportLock)
            {
                if (Results.Count == 0) return;

                Directory.CreateDirectory(ReportDir);
                var reportPath = Path.Combine(ReportDir, $"Teste Regressivo {SessionTimestamp} - Parte 01.html");

                var ordered = Results.OrderByDescending(i => i.Timestamp).ToList();
                var total = ordered.Count;
                var passed = ordered.Count(i => i.Status == "Passed");
                var failed = ordered.Count(i => i.Status == "Failed");
                var passedPct = total == 0 ? 0.0 : (passed * 100.0) / total;

                var sb = new StringBuilder();
                sb.AppendLine("<!DOCTYPE html><html lang=\"pt-BR\"><head><meta charset=\"utf-8\" />");
                sb.AppendLine($"<title>Teste Regressivo {SessionTimestamp} - Parte 01</title>");
                sb.AppendLine("<style>body{font-family:Segoe UI,Arial,sans-serif;background:#0b1020;color:#e7edf9;margin:0;padding:20px;}table{width:100%;border-collapse:collapse;margin-top:12px;background:#141a2a;}th,td{border:1px solid #2c3650;padding:8px;font-size:12px;text-align:left;}th{background:#11182a;color:#9fb0d1;}.pass{color:#20c67a;font-weight:700;}.fail{color:#ff5d67;font-weight:700;}</style></head><body>");
                sb.AppendLine($"<h1>Relatório de Testes Funcionais — CarePlus Clínica (Parte 01)</h1>");
                sb.AppendLine($"<p>Total: <strong>{total}</strong> | Sucesso: <strong class=\"pass\">{passed}</strong> ({passedPct.ToString("0.0", CultureInfo.InvariantCulture)}%) | Falha: <strong class=\"fail\">{failed}</strong></p>");
                sb.AppendLine("<table><thead><tr><th>Data/Hora</th><th>Suíte</th><th>Teste</th><th>URL</th><th>Status</th><th>Duração (ms)</th></tr></thead><tbody>");
                foreach (var item in ordered)
                {
                    var cls = item.Status == "Passed" ? "pass" : "fail";
                    sb.AppendLine($"<tr><td>{item.Timestamp:dd/MM/yyyy HH:mm:ss}</td><td>{System.Net.WebUtility.HtmlEncode(item.ClassName)}</td><td>{System.Net.WebUtility.HtmlEncode(item.Name)}</td><td>{System.Net.WebUtility.HtmlEncode(item.TestedUrl)}</td><td class=\"{cls}\">{item.Status}</td><td>{item.DurationMs}</td></tr>");
                }
                sb.AppendLine("</tbody></table></body></html>");

                File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);
            }
        }
    }
}
