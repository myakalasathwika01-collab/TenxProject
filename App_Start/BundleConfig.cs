using System.Web;
using System.Web.Optimization;

namespace TenxProject
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));
            // Fonts
            bundles.Add(new StyleBundle("~/Content/fonts").Include(
                "~/Content/vendor/fonts/iconify-icons.css",
                "~/Content/vendor/fonts/boxicons.css"));

            // Core CSS
            bundles.Add(new StyleBundle("~/Content/corecss").Include(
                "~/Content/vendor/libs/pickr/pickr-themes.css",
                "~/Content/vendor/css/core.css",
                "~/Content/vendor/css/theme-default.css",
                "~/Content/css/demo.css"));

            // Vendor CSS
            bundles.Add(new StyleBundle("~/Content/vendorcss").Include(
                "~/Content/vendor/libs/perfect-scrollbar/perfect-scrollbar.css"));

            // Page CSS
            bundles.Add(new StyleBundle("~/Content/pagecss").Include(
                "~/Content/vendor/css/pages/page-auth.css"));

            // Enable Bundling and Minification
            //BundleTable.EnableOptimizations = true;
            bundles.Add(new StyleBundle("~/Content/sneatcss").Include(
         "~/Content/vendor/css/core.css",
         "~/Content/vendor/css/theme-default.css",
         "~/Content/css/demo.css",
         "~/Content/vendor/fonts/boxicons.css"));

        }
    }
}
