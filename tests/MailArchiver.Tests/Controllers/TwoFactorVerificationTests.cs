using System.Text;
using MailArchiver.Controllers;
using MailArchiver.Models;
using MailArchiver.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OtpNet;

namespace MailArchiver.Tests.Controllers;

public class TwoFactorVerificationTests
{
    private const string Secret = "JBSWY3DPEHPK3PXP";
    private const string BackupCode = "0123456789ABCDEF";
    private readonly User _user = new() { Id = 42, Username = "test-user", IsTwoFactorEnabled = true, TwoFactorSecret = Secret };
    private readonly Mock<IUserService> _users = new();
    private readonly Mock<IAuthenticationService> _auth = new();
    private readonly Mock<ISession> _session = new();

    private TwoFactorController CreateController(bool pendingSignIn = true)
    {
        if (pendingSignIn)
        {
            var username = Encoding.UTF8.GetBytes(_user.Username);
            _session.Setup(s => s.TryGetValue("TwoFactorUsername", out username)).Returns(true);
        }
        var context = new DefaultHttpContext { Session = _session.Object };
        _users.Setup(s => s.GetUserByUsernameAsync(_user.Username)).ReturnsAsync(_user);
        var localizer = new Mock<IStringLocalizer<SharedResource>>();
        localizer.Setup(l => l[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
        var serviceProvider = new Mock<IServiceProvider>();
        serviceProvider.Setup(s => s.GetService(typeof(IAccessLogService))).Returns(Mock.Of<IAccessLogService>());
        var scope = new Mock<IServiceScope>();
        scope.SetupGet(s => s.ServiceProvider).Returns(serviceProvider.Object);
        var scopes = new Mock<IServiceScopeFactory>();
        scopes.Setup(s => s.CreateScope()).Returns(scope.Object);
        return new TwoFactorController(_users.Object, _auth.Object, NullLogger<TwoFactorController>.Instance,
            localizer.Object, Mock.Of<IAccessLogService>(), scopes.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task LoginFormIncludesUsernameFromPendingSession()
    {
        var controller = CreateController();
        var view = Assert.IsType<ViewResult>(await controller.Verify());
        Assert.Equal(_user.Username, view.ViewData["TwoFactorUsername"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AcceptsAuthenticatorCodeFromNewAndPreviousForms(bool useOtpField)
    {
        var controller = CreateController();
        var code = new Totp(Base32Encoding.ToBytes(Secret)).ComputeTotp();
        var result = useOtpField
            ? await controller.Verify(token: null, otp: code)
            : await controller.Verify(token: code);

        Assert.Equal("Home", Assert.IsType<RedirectToActionResult>(result).ControllerName);
        _auth.Verify(s => s.StartUserSessionAsync(_user, false), Times.Once);
        _session.Verify(s => s.Clear(), Times.Once);
    }

    [Fact]
    public async Task AcceptsAndConsumesBackupCodeFromNewForm()
    {
        var controller = CreateController();
        _users.Setup(s => s.VerifyTwoFactorBackupCodeAsync(_user.Id, BackupCode)).ReturnsAsync(true);

        var result = await controller.Verify(token: null, otp: BackupCode);

        Assert.Equal("Home", Assert.IsType<RedirectToActionResult>(result).ControllerName);
        _users.Verify(s => s.RemoveUsedBackupCodeAsync(_user.Id, BackupCode), Times.Once);
        _auth.Verify(s => s.StartUserSessionAsync(_user, false), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("not-a-code")]
    public async Task RejectsMissingOrInvalidCodeAndKeepsUsernameHint(string? otp)
    {
        var controller = CreateController();

        var view = Assert.IsType<ViewResult>(await controller.Verify(token: null, otp: otp));

        Assert.Equal(_user.Username, view.ViewData["TwoFactorUsername"]);
        Assert.Equal("TwoFactorTokenInvalid", controller.TempData["ErrorMessage"]);
        _auth.Verify(s => s.StartUserSessionAsync(It.IsAny<User>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task PostedUsernameDoesNotReplacePendingSession()
    {
        var controller = CreateController(pendingSignIn: false);
        controller.Request.Form = new FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
        {
            ["username"] = _user.Username
        });

        var result = await controller.Verify(token: null, otp: BackupCode);

        Assert.Equal("Auth", Assert.IsType<RedirectToActionResult>(result).ControllerName);
        _auth.Verify(s => s.StartUserSessionAsync(It.IsAny<User>(), It.IsAny<bool>()), Times.Never);
    }
}
