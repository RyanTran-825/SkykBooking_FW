using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(FlightBookingWeb.Startup))]
namespace FlightBookingWeb
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
