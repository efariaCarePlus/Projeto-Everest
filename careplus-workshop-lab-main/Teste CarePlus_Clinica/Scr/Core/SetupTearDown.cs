using System;
using System.Threading.Tasks;
using CarePlusClinica.Core;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;

public class SetUpTearDown : IAsyncLifetime
{
    public IPlaywright Playwright { get; private set; } = default!;
    public IBrowser Browser { get; private set; } = default!;
    public IBrowserContext Context { get; private set; } = default!;
    public IPage Page { get; private set; } = default!;
    public IAPIRequestContext ApiRequest { get; private set; } = default!;

    internal string SuiteName { get; set; } = string.Empty;

    private const string DefaultZoomPercent = "0.9";

    public static bool IsPipelineEnvironment =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TF_BUILD")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AGENT_NAME")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BUILD_BUILDID"));

    public static bool Headless { get; set; } = DetermineHeadless();

    private static bool DetermineHeadless()
    {
        if (IsPipelineEnvironment)
        {
            return true;
        }

        var headlessEnv = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(headlessEnv, out var explicitHeadless))
        {
            return explicitHeadless;
        }

        return false;
    }

    public async Task InitializeAsync()
    {
        TestReporting.IsHeadless = Headless;
        TestReporting.CurrentFixture = this;

        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        Browser = await LaunchBrowserWithFallbackAsync();

        var contextOptions = new BrowserNewContextOptions
        {
            ViewportSize = Headless
                ? new ViewportSize { Width = 1920, Height = 1080 }
                : ViewportSize.NoViewport,
            IgnoreHTTPSErrors = true,
            AcceptDownloads = true,
            Locale = "pt-BR",
            TimezoneId = "America/Sao_Paulo"
        };

        var shouldRecordVideo = !Headless && !PlaywrightCollection.IsCollectionFixture;
        if (shouldRecordVideo)
        {
            contextOptions.RecordVideoDir = TestReporting.VideosDir;
            contextOptions.RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 };
        }

        Context = await Browser.NewContextAsync(contextOptions);

        await Context.AddInitScriptAsync(@$"
            (() => {{
                const applyZoom = () => {{
                    try {{ document.documentElement.style.zoom = '{DefaultZoomPercent}'; }} catch (e) {{}}
                }};
                applyZoom();
                document.addEventListener('DOMContentLoaded', applyZoom);
            }})();
        ");

        Page = await Context.NewPageAsync();
        Page.Dialog += async (_, dialog) =>
        {
            try { await dialog.AcceptAsync(); } catch { }
        };

        Page.SetDefaultTimeout(30000);
        Page.SetDefaultNavigationTimeout(30000);
        Assertions.SetDefaultExpectTimeout(30000);

        await Page.GotoAsync(ConfigLoader.BaseURL);
    }

    private async Task<IBrowser> LaunchBrowserWithFallbackAsync()
    {
        var baseArgs = Headless
            ? new[] { "--window-size=1920,1080", "--lang=pt-BR" }
            : new[] { "--start-maximized", "--lang=pt-BR" };

        foreach (var channel in new string?[] { "msedge", "chrome", null })
        {
            try
            {
                return await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = Headless,
                    SlowMo = Headless ? null : 50,
                    Args = baseArgs,
                    Channel = channel
                });
            }
            catch
            {
                if (channel == null) throw;
            }
        }

        throw new InvalidOperationException("Não foi possível inicializar o navegador Playwright (msedge/chrome/chromium).");
    }

    public async Task DisposeAsync()
    {
        var shouldRecordVideo = !Headless && !PlaywrightCollection.IsCollectionFixture;

        if (Context != null)
        {
            try { await Context.CloseAsync(); } catch { }
        }

        if (shouldRecordVideo && Page?.Video != null)
        {
            try
            {
                var videoPath = await Page.Video.PathAsync();
                if (!string.IsNullOrWhiteSpace(videoPath))
                {
                    TestReporting.RegisterVideo(videoPath, suiteName: SuiteName);
                }
            }
            catch { }
        }

        if (Browser != null)
        {
            await Browser.CloseAsync();
        }

        if (ApiRequest != null)
        {
            await ApiRequest.DisposeAsync();
        }

        Playwright?.Dispose();

        if (!Headless)
        {
            TestReporting.GenerateReport();
        }
    }
}
