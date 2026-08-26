using ATTSystems.QMS.Data;
using ATTSystems.QMS.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using System.Security.Claims;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        string macAddress = NetworkInterface
            .GetAllNetworkInterfaces()
            .Where(nic =>
                nic.OperationalStatus == OperationalStatus.Up &&
                nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(nic => nic.GetPhysicalAddress().ToString())
            .FirstOrDefault();
        ViewBag.MacAddress = macAddress;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var user = _context.Users.FirstOrDefault(x => x.Username == model.Username && x.PasswordHash == model.Password && x.IsActive == true);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }
        var role = _context.Roles.FirstOrDefault(x => x.Id == user.RoleId);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, role.RoleName),
            new Claim("FullName", user.FullName),
            new Claim("DeptId", user.DepartmentId.ToString()),
            new Claim("RoleId", user.RoleId.ToString()),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        if (role.RoleName == "Reception")
        {
            return RedirectToAction("Generate", "Queue");
        }
        if (role.RoleName == "CounterStaff")
        {
            return RedirectToAction("Counter", "Queue");
        }
        return RedirectToAction("Index", "Home");

    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}