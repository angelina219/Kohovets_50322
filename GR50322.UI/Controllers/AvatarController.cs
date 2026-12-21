using GR50322.UI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace GR50322.UI.Controllers
{
    public class AvatarController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public AvatarController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> GetAvatar()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user?.Avatar != null && user.Avatar.Length > 0)
            {
                var mime = string.IsNullOrWhiteSpace(user.MimeType) ? "image/png" : user.MimeType;
                return File(user.Avatar, mime);
            }

            var provider = _env.WebRootFileProvider;
            var path = Path.Combine("Images", "default-profile-picture.png");
            var fInfo = provider.GetFileInfo(path);

            if (!fInfo.Exists)
            {
                path = Path.Combine("Images", "default-profile-picture.jpg");
                fInfo = provider.GetFileInfo(path);
            }

            var extProvider = new FileExtensionContentTypeProvider();
            var ext = Path.GetExtension(fInfo.Name);
            var contentType = extProvider.Mappings.TryGetValue(ext, out var mapped) ? mapped : "image/png";

            return File(fInfo.CreateReadStream(), contentType);
        }
    }
}