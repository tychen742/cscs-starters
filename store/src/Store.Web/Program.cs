using Microsoft.AspNetCore.Builder;

namespace Store.Web
{
    /// <summary>
    /// The Thistlewood online store web shell. Instructor-supplied and frozen:
    /// you do not need to change anything in Store.Web. Your code lives in Store.Core.
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplication app = WebApplication.Create(args);

            StoreData data = new StoreData(StoreData.FindDataFile(app.Environment.ContentRootPath));

            app.UseDefaultFiles();      // serves wwwroot/index.html at /
            app.UseStaticFiles();       // serves the pages in wwwroot/
            ApiEndpoints.Map(app, data);

            app.Run();
        }
    }
}
