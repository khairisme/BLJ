using HR.BLJ.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace HR.BLJ.API.Services
{
    public class AppEnvironment : IAppEnvironment
    {
        private readonly IWebHostEnvironment _env;
        public AppEnvironment(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string WebRootPath => _env.WebRootPath;
    }
}
