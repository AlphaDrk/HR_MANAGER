using OpenQA.Selenium;

namespace E2E.Tests.Pages;

/// <summary>
/// Page Object Model pour la page de connexion
/// Pattern: Page Object Model (POM)
/// Avantages: Réutilisabilité, maintenabilité, abstraction des locators
/// </summary>
public class LoginPage
{
    private readonly IWebDriver _driver;

    // Locators - Centralisation des sélecteurs
    private readonly By _emailInput = By.Id("email");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.CssSelector("button[type='submit']");
    private readonly By _errorMessage = By.ClassName("error-message");
    private readonly By _successMessage = By.ClassName("success-message");

    public LoginPage(IWebDriver driver)
    {
        _driver = driver ?? throw new ArgumentNullException(nameof(driver));
    }

    // Navigation
    public void Navigate()
    {
        _driver.Navigate().GoToUrl("http://localhost:5000/login");
        WaitForPageLoad();
    }

    // Actions
    public void EnterEmail(string email)
    {
        var emailElement = _driver.FindElement(_emailInput);
        emailElement.Clear();
        emailElement.SendKeys(email);
    }

    public void EnterPassword(string password)
    {
        var passwordElement = _driver.FindElement(_passwordInput);
        passwordElement.Clear();
        passwordElement.SendKeys(password);
    }

    public void ClickLogin()
    {
        _driver.FindElement(_loginButton).Click();
    }

    public void Login(string email, string password)
    {
        EnterEmail(email);
        EnterPassword(password);
        ClickLogin();
    }

    // Assertions helpers
    public bool IsLoginSuccessful()
    {
        // Wait for redirect to dashboard
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        try
        {
            wait.Until(d => d.Url.Contains("/dashboard"));
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string GetErrorMessage()
    {
        try
        {
            return _driver.FindElement(_errorMessage).Text;
        }
        catch (NoSuchElementException)
        {
            return string.Empty;
        }
    }

    public bool IsElementPresent(By locator)
    {
        try
        {
            _driver.FindElement(locator);
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    // Private helpers
    private void WaitForPageLoad()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
    }
}
