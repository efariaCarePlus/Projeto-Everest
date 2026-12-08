using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Helpers
{
    public static class ActionsHelper
    {
        private static readonly ConcurrentDictionary<string, int> _stepCounters = new(StringComparer.OrdinalIgnoreCase);

        private static async Task TryCaptureStepScreenshotAsync(ILocator locator)
        {
            try
            {
                if (locator?.Page == null) return;
                if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TF_BUILD")) ||
                    string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                string testName = string.Empty;
                var st = new StackTrace();
                for (int i = 0; i < st.FrameCount; i++)
                {
                    var m = st.GetFrame(i)?.GetMethod();
                    if (m == null) continue;
                    string mName = m.Name;
                    string dtName = m.DeclaringType?.FullName ?? string.Empty;
                    if (mName.StartsWith("TF_", StringComparison.OrdinalIgnoreCase))
                    {
                        testName = mName;
                        break;
                    }
                    if (dtName.Contains("TF_", StringComparison.OrdinalIgnoreCase))
                    {
                        int idx = dtName.IndexOf("TF_", StringComparison.OrdinalIgnoreCase);
                        int endIdx = dtName.IndexOf('>', idx);
                        testName = endIdx > idx ? dtName.Substring(idx, endIdx - idx) : dtName.Substring(idx);
                        break;
                    }
                }

                if (string.IsNullOrWhiteSpace(testName)) return;
                int stepNum = _stepCounters.AddOrUpdate(testName, 1, (_, prev) => prev + 1);
                string dir = Path.Combine(AppContext.BaseDirectory, "TestReport", "screenshots", testName);
                Directory.CreateDirectory(dir);
                string filePath = Path.Combine(dir, $"step_{stepNum:D2}.png");
                await locator.Page.ScreenshotAsync(new PageScreenshotOptions { Path = filePath, FullPage = false });
            }
            catch { }
        }

        public static async Task ClicarAsync(ILocator locator)
        {
            try
            {
                await locator.ClickAsync();
            }
            catch (TimeoutException ex) when (ex.Message.Contains("intercepts pointer events", StringComparison.OrdinalIgnoreCase))
            {
                await locator.ElementHandleAsync();
                await locator.EvaluateAsync("el => el.click()");
            }
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task ClickAsync(ILocator locator) =>
            await ClicarAsync(locator);

        public static async Task Clicar(ILocator locator) =>
            await ClicarAsync(locator);

        public static async Task Click(ILocator locator) =>
            await ClicarAsync(locator);

        public static async Task PreencherAsync(ILocator locator, string value)
        {
            await locator.FillAsync(value);
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task FillAsync(ILocator locator, string value) =>
            await PreencherAsync(locator, value);

        public static async Task Preencher(ILocator locator, string value) =>
            await PreencherAsync(locator, value);

        public static async Task Fill(ILocator locator, string value) =>
            await PreencherAsync(locator, value);

        public static async Task SelecionarOpcaoAsync(ILocator locator, string value)
        {
            await locator.SelectOptionAsync(value);
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task SelectOptionAsync(ILocator locator, string value) =>
            await SelecionarOpcaoAsync(locator, value);

        public static async Task HoverAsync(ILocator locator)
        {
            await locator.HoverAsync();
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task MarcarAsync(ILocator locator)
        {
            await locator.CheckAsync();
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task CheckAsync(ILocator locator) =>
            await MarcarAsync(locator);

        public static async Task DesmarcarAsync(ILocator locator)
        {
            await locator.UncheckAsync();
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task UncheckAsync(ILocator locator) =>
            await DesmarcarAsync(locator);

        public static async Task ValidarVisivelAsync(ILocator locator)
        {
            await Assertions.Expect(locator).ToBeVisibleAsync();
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task ValidateVisibleAsync(ILocator locator) =>
            await ValidarVisivelAsync(locator);

        public static async Task ValidarOcultoAsync(ILocator locator)
        {
            await Assertions.Expect(locator).ToBeHiddenAsync();
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task ValidateHiddenAsync(ILocator locator) =>
            await ValidarOcultoAsync(locator);

        public static async Task ValidarTextoAsync(ILocator locator, string expectedText)
        {
            await Assertions.Expect(locator).ToContainTextAsync(expectedText);
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task ValidateTextAsync(ILocator locator, string expectedText) =>
            await ValidarTextoAsync(locator, expectedText);

        public static async Task ValidarValorAsync(ILocator locator, string expectedValue)
        {
            await Assertions.Expect(locator).ToHaveValueAsync(expectedValue);
            await TryCaptureStepScreenshotAsync(locator);
        }

        public static async Task ValidateValueAsync(ILocator locator, string expectedValue) =>
            await ValidarValorAsync(locator, expectedValue);

        public static async Task ReloadPageAsync(IPage page)
        {
            _stepCounters.Clear();
            await page.ReloadAsync();
        }

        public static async Task EsperarAsync(int milissegundos) =>
            await Task.Delay(milissegundos);

        public static async Task<string> ObterTextoAsync(ILocator locator) =>
            await locator.TextContentAsync() ?? string.Empty;

        public static async Task<string> ObterValorAsync(ILocator locator) =>
            await locator.InputValueAsync();

        public static async Task<string> CapturarAsync(ILocator locator)
        {
            string rawText;
            try
            {
                rawText = await locator.InputValueAsync();
            }
            catch
            {
                rawText = (await locator.InnerTextAsync() ?? await locator.TextContentAsync() ?? string.Empty).Trim();
            }
            return (rawText ?? string.Empty).Trim();
        }

        public static async Task<string> CaptureAsync(ILocator locator) =>
            await CapturarAsync(locator);
    }
}
