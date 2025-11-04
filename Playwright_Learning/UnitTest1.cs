using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Diagnostics;
using System.Globalization;

namespace Playwright_Learning
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests
    {
        [Test]
        public async Task Test()
        {
            var playwright = await Playwright.CreateAsync();
            var browserSettings = new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 200
            };
            var browser = await playwright.Chromium.LaunchAsync(browserSettings);
            var browserContext = await browser.NewContextAsync();
            var page = await browserContext.NewPageAsync();

            await page.GotoAsync("https://airbnb.com");
            //var becomeHost = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
            //{
            //    NameString = "Become a host"
            //});
            var locationInput = page.GetByTestId("structured-search-input-field-query");
            var dateSelectionCheckIn = page.Locator("[data-state--date-string='2025-11-20']");
            var dateSelectionCheckOut = page.Locator("[data-state--date-string='2025-12-20']");
            var addGuests = page.GetByText("Add guests");
            var addAdults = page.GetByTestId("stepper-adults-increase-button");
            var addChildren = page.GetByTestId("stepper-children-increase-button");
            var searchButton = page.GetByTestId("structured-search-input-search-button");
            var priceLocator = page.Locator("span:has-text('lei'):has-text('monthly')");
            var filterButton = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
            {
                NameString = "Filters"
            });
            var roomButton = page.GetByRole(AriaRole.Radio, new PageGetByRoleOptions
            {
                NameString = "Rooms"
            });

            await locationInput.FillAsync("Rome, Italy");
            await page.Keyboard.PressAsync("Enter");
            await dateSelectionCheckIn.ClickAsync();
            await dateSelectionCheckOut.ClickAsync();
            await addGuests.ClickAsync();
            for (int i = 0; i < 2; i++)
                await addAdults.ClickAsync();
            await addChildren.ClickAsync();
            await searchButton.ClickAsync();
            var count = await priceLocator.CountAsync();
            var take = Math.Min(5, count);

            await page.WaitForSelectorAsync("span:has-text('lei')");

           
            var prices = await GetFirstFivePricesAsync(page);

            foreach (var price in prices)
                TestContext.Progress.WriteLine($"{price} lei");


        }


        public async Task<List<decimal>> GetFirstFivePricesAsync(IPage page)
        {


            
            var priceElements = page.Locator(".c965t3n .cfutgp0 [data-testid=\"price-availability-row\"] .umuerxh");
            int total = await priceElements.CountAsync();

            if (total == 0)
                throw new Exception("No price elements found.");

          
            int take = Math.Min(5, total);
            var prices = new List<decimal>();

            for (int i = 0; i < take; i++)
            {
                var text = await priceElements.Nth(i).InnerTextAsync();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    var clean = text.Replace("lei", "")
                                    .Replace("\u00A0", " ") 
                                    .Trim();

             
                    var match = Regex.Match(clean, @"([\d\.,]+)");
                    if (match.Success)
                    {
                        var numeric = match.Groups[1].Value.Replace(".", "").Replace(",", ".");
                        if (decimal.TryParse(numeric, NumberStyles.Number, CultureInfo.InvariantCulture, out var num))
                            prices.Add(num);
                    }
                }
            }
            prices.Sort();

            return prices;
        }
    }
}

