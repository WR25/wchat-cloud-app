using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockageController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            DriveInfo drive;
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
            {
                drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
            }
            else if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
            {
                drive = new DriveInfo("/");
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Unsupported operating system");
            }

            long availableSpaceBytes = drive.AvailableFreeSpace;
            long totalSpaceBytes = drive.TotalSize;

            double availableSpaceGB = ConvertBytesToGB(availableSpaceBytes);
            double totalSpaceGB = ConvertBytesToGB(totalSpaceBytes);

            return Ok(new { AvailableSpace = availableSpaceGB, TotalSpace = totalSpaceGB });
        }

        private double ConvertBytesToGB(long bytes)
        {
            double gigabytes = (double)bytes / (1024 * 1024 * 1024);
            return Math.Round(gigabytes, 2);
        }
    }
}
