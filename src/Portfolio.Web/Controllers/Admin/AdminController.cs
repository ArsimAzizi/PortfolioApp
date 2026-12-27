using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Web.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/[controller]")]
[ResponseCache(NoStore = true)]
public abstract class AdminController : ControllerBase
{
    protected ObjectResult ChangedElsewhere() =>
        Problem(statusCode: 409, title: "This was changed in another tab after you opened it. Reload to see the new version.");

    protected ActionResult Invalid(string field, string message)
    {
        ModelState.AddModelError(field, message);
        return ValidationProblem();
    }
}
