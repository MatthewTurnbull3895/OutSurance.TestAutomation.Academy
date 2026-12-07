using NUnit.Framework;
using TestAutomation.Core.Base;
using TestAutomation.PageObjects.SauceDemo;

namespace TestAutomation.Challenges.UI.SauceDemo;

/// <summary>
/// 🟢 CHALLENGE 1 — Login Functionality (Beginner)
///
/// Objective:
///   Verify that the SauceDemo login page behaves correctly for both
///   valid and invalid credential combinations.
///
/// Skills practised:
///   • Navigating to a URL using a Page Object
///   • Filling form fields and clicking buttons
///   • Asserting on page state and URL changes
///   • Writing negative test cases
///
/// Credentials reference — use these in every test, never hard-code strings:
///   Settings.SauceDemoStandardUser  →  "standard_user"
///   Settings.SauceDemoPassword      →  "secret_sauce"  (shared by all accounts)
///   Settings.SauceDemoLockedUser    →  "locked_out_user"
///
///   Example usage:
///   <code>
///   await _loginPage.LoginAsync(Settings.SauceDemoStandardUser, Settings.SauceDemoPassword);
///   </code>
///
/// Acceptance criteria are stated in each test's XML doc comment.
/// Implement ONLY the method body — do not change method signatures or attributes.
/// </summary>
[TestFixture]
[Category("SauceDemo")]
[Category("Login")]
public sealed class Challenge1_LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public async Task ChallengeSetUpAsync()
    {
        _loginPage = new LoginPage(Page);
        await _loginPage.OpenAsync();
    }

    // -------------------------------------------------------------------------
    // 🟢 Beginner tests
    // -------------------------------------------------------------------------

    /// <summary>
    /// Test: Valid credentials redirect to the products page.
    ///
    /// Steps:
    ///   1. Navigate to the SauceDemo login page (already done in SetUp).
    ///   2. Enter <c>Settings.SauceDemoStandardUser</c> as the username.
    ///   3. Enter <c>Settings.SauceDemoPassword</c> as the password.
    ///   4. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • The browser URL contains "inventory".
    ///   • The products page title reads "Products".
    /// </summary>
    [Test]
    [Description("🟢 Verify that a valid user can log in and is redirected to the products page.")]
    public async Task Login_WithValidCredentials_ShouldRedirectToProductsPage()
    {
        var productsPage = 
        await _loginPage.LoginAsync(
        Settings.SauceDemoStandardUser,
        Settings.SauceDemoPassword);
        Assert.That(Page.Url, Does.Contain("inventory"));
        
        var title = await productsPage.GetPageTitleAsync();
        Assert.That(title, Is.EqualTo("Products"));
        

    }

    /// <summary>
    /// Test: Invalid password shows an error message.
    ///
    /// Steps:
    ///   1. Navigate to the SauceDemo login page (already done in SetUp).
    ///   2. Enter <c>Settings.SauceDemoStandardUser</c> as the username.
    ///   3. Enter any string that is NOT <c>Settings.SauceDemoPassword</c> as the password.
    ///   4. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • The user remains on the login page.
    ///   • An error banner is visible.
    ///   • The error message contains the text "Username and password do not match".
    /// </summary>
    [Test]
    [Description("🟢 Verify that an incorrect password displays an error and prevents login.")]
    public async Task Login_WithInvalidPassword_ShouldDisplayErrorMessage()
        {
    var invalidPassword = "incorrect_password"; 
    await _loginPage.AttemptLoginAsync (
    Settings.SauceDemoStandardUser,invalidPassword);
    Assert.That(await _loginPage.IsDisplayedAsync(), Is.True);
    Assert.That(await _loginPage.IsErrorDisplayedAsync(), Is.True);
    var errorMessage = await _loginPage.GetErrorMessageAsync();
    Assert.That(errorMessage, Does.Contain("Username and password do not match"));
    }

    /// <summary>
    /// Test: Empty username field shows a validation error.
    ///
    /// Steps:
    ///   1. Navigate to the SauceDemo login page (already done in SetUp).
    ///   2. Leave the username field empty — do not call EnterUsernameAsync.
    ///   3. Enter <c>Settings.SauceDemoPassword</c> as the password.
    ///   4. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • An error banner is visible.
    ///   • The error message contains the text "Username is required".
    /// </summary>
    [Test]
    [Description("🟢 Verify that submitting the form with an empty username shows a validation error.")]
    public async Task Login_WithEmptyUsername_ShouldShowUsernameRequiredError()
    {
        await _loginPage.EnterPasswordAsync(Settings.SauceDemoStandardUser);
        await _loginPage.ClickLoginAsync();

        Assert.That(await _loginPage.IsDisplayedAsync(), Is.True);
        Assert.That(await _loginPage.IsErrorDisplayedAsync(), Is.True);
        
        var errorMessage = await _loginPage.GetErrorMessageAsync();
        Assert.That(errorMessage, Does.Contain("Username is required"));
    }     

    // -------------------------------------------------------------------------
    // 🟡 Intermediate tests
    // -------------------------------------------------------------------------

    /// <summary>
    /// Test: Locked-out user cannot log in.
    ///
    /// Steps:
    ///   1. Navigate to the SauceDemo login page (already done in SetUp).
    ///   2. Enter <c>Settings.SauceDemoLockedUser</c> as the username.
    ///   3. Enter <c>Settings.SauceDemoPassword</c> as the password.
    ///   4. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • The user remains on the login page.
    ///   • The error message contains "Sorry, this user has been locked out".
    /// </summary>
    [Test]
    [Description("🟡 Verify that a locked-out user sees a specific error message and cannot log in.")]
    public async Task Login_WithLockedOutUser_ShouldDisplayLockedOutError()
    {
        await _loginPage.AttemptLoginAsync(
        Settings.SauceDemoLockedUser, Settings.SauceDemoPassword);
        Assert.That(await _loginPage.IsDisplayedAsync(), Is.True);
        var errorMessage = await _loginPage.GetErrorMessageAsync();
        Assert.That(errorMessage, Does.Contain("Sorry, this user has been locked out"));
    }

    /// <summary>
    /// Test: Empty password field shows a validation error.
    ///
    /// Steps:
    ///   1. Navigate to the SauceDemo login page (already done in SetUp).
    ///   2. Enter <c>Settings.SauceDemoStandardUser</c> as the username.
    ///   3. Leave the password field empty — do not call EnterPasswordAsync.
    ///   4. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • An error banner is visible.
    ///   • The error message contains "Password is required".
    /// </summary>
    [Test]
    [Description("🟡 Verify that submitting the form with an empty password shows a validation error.")] // 10 minutes
    public async Task Login_WithEmptyPassword_ShouldShowPasswordRequiredError()
    
        {
        await _loginPage.EnterUsernameAsync (Settings.SauceDemoStandardUser);
        await _loginPage.ClickLoginAsync();
        Assert.That(await _loginPage.IsErrorDisplayedAsync(), Is.True);
        var errorMessage = await _loginPage.GetErrorMessageAsync();
        Assert.That(errorMessage, Does.Contain("Password is required"));
    }     
    

    // -------------------------------------------------------------------------
    // 🟠 Advanced tests
    // -------------------------------------------------------------------------

    /// <summary>
    /// Test: All five standard SauceDemo usernames can log in successfully.
    ///
    /// Steps:
    ///   1. For each username supplied by <see //cref="ValidUsernames"/>:
    ///      a. Navigate to the login page.
    ///      b. Enter the username and <c>Settings.SauceDemoPassword</c> as the password.
    ///      c. Click the Login button.
    ///
    /// Acceptance criteria:
    ///   • Each user is redirected to the inventory page after login.
    ///
    /// Hint: The usernames are already provided via [TestCaseSource] below —
    ///       use <c>Settings.SauceDemoPassword</c> as the password for all of them.
    /// </summary>
    [Test]
    [TestCaseSource(nameof(ValidUsernames))] // THIS IS ALREADY PROVIDED. This tell the program to start again
    [Description("🟠 Verify that each valid SauceDemo user account can successfully authenticate.")] // 40 minutes * 2
    public async Task Login_WithEachValidUser_ShouldSucceed(string username)
    {
        await _loginPage.LoginAsync(username, Settings.SauceDemoPassword);
        Assert.That(Page.Url, Does.Contain("inventory"));
    }

    private static IEnumerable<string> ValidUsernames() =>
    [
        "standard_user",
        "problem_user",
        "performance_glitch_user",
        "error_user",
        "visual_user"
    ];
}