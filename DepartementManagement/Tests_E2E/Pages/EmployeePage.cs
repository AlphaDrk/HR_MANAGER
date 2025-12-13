using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace E2E.Tests.Pages;

/// <summary>
/// Page Object Model pour la gestion des employés
/// </summary>
public class EmployeePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    // Locators
    private readonly By _addEmployeeButton = By.Id("btn-add-employee");
    private readonly By _firstNameInput = By.Id("firstName");
    private readonly By _lastNameInput = By.Id("lastName");
    private readonly By _emailInput = By.Id("email");
    private readonly By _jobTitleInput = By.Id("jobTitle");
    private readonly By _departmentSelect = By.Id("departmentId");
    private readonly By _submitButton = By.CssSelector("button[type='submit']");
    private readonly By _successMessage = By.ClassName("success-message");
    private readonly By _employeeTable = By.Id("employees-table");

    public EmployeePage(IWebDriver driver)
    {
        _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    public void Navigate()
    {
        _driver.Navigate().GoToUrl("http://localhost:5000/employees");
        WaitForPageLoad();
    }

    public void ClickAddEmployee()
    {
        _wait.Until(d => d.FindElement(_addEmployeeButton)).Click();
    }

    public void FillEmployeeForm(EmployeeFormData data)
    {
        _driver.FindElement(_firstNameInput).SendKeys(data.FirstName);
        _driver.FindElement(_lastNameInput).SendKeys(data.LastName);
        _driver.FindElement(_emailInput).SendKeys(data.Email);
        _driver.FindElement(_jobTitleInput).SendKeys(data.JobTitle);

        if (data.DepartmentId.HasValue)
        {
            var departmentDropdown = new SelectElement(_driver.FindElement(_departmentSelect));
            departmentDropdown.SelectByValue(data.DepartmentId.Value.ToString());
        }
    }

    public void Submit()
    {
        _driver.FindElement(_submitButton).Click();
    }

    public string GetSuccessMessage()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var messageElement = wait.Until(d => d.FindElement(_successMessage));
        return messageElement.Text;
    }

    public bool IsEmployeeInTable(string email)
    {
        var table = _driver.FindElement(_employeeTable);
        var rows = table.FindElements(By.TagName("tr"));
        return rows.Any(row => row.Text.Contains(email));
    }

    private void WaitForPageLoad()
    {
        _wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
    }
}

/// <summary>
/// DTO pour les données de formulaire employé
/// </summary>
public class EmployeeFormData
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
}
