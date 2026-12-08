using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;

namespace demomvp
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            bool hangOnStartup = false;
            if (WebConfigurationManager.AppSettings["HANG_ON_STARTUP"] != null && bool.TryParse(WebConfigurationManager.AppSettings["HANG_ON_STARTUP"], out hangOnStartup))
            {
                if (hangOnStartup)
                {
                    Thread.Sleep((int)TimeSpan.FromMinutes(14).TotalMilliseconds);
                }
            }

            Application["ProcessStartupTime"] = Process.GetCurrentProcess().StartTime;
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var httpApp = (HttpApplication)sender;
            if (!IsCanonicalPath(httpApp.Request.Path))
            {
                httpApp.Response.StatusCode = 404;
                httpApp.CompleteRequest();
                return;
            }

            if (bool.TryParse(WebConfigurationManager.AppSettings["FAIL_ON_STARTUP"], out bool failOnStartup))
            {
                if (failOnStartup 
                    && !HttpContext.Current.Request.Path.ToLower().Contains("fusionlog"))
                {
                    // Default to 500.31
                    int statusCode = 500;
                    int subStatusCode = 31;

                    if (WebConfigurationManager.AppSettings["STARTUP_ERROR_CODE"] != null)
                    {
                        string failureCode = WebConfigurationManager.AppSettings["STARTUP_ERROR_CODE"];
                        var failureCodeArray = failureCode.Split('.');
                        if (failureCodeArray.Length > 1)
                        {
                            if (int.TryParse(failureCodeArray[1], out int substatus))
                            {
                                subStatusCode = substatus;
                            }
                        }
                        if (int.TryParse(failureCodeArray[0], out int status))
                        {
                            statusCode = status;
                        }
                    }

                    HttpContext.Current.Response.StatusCode = statusCode;
                    HttpContext.Current.Response.SubStatusCode = subStatusCode;
                    var httpApplication = sender as HttpApplication;
                    httpApplication.CompleteRequest();
                }
            }
        }

        // Rejects paths that Windows would silently normalize (e.g. "..", trailing dots/spaces,
        // over-long segments), preventing attacker-controlled aliases from reaching real files.
        internal static bool IsCanonicalPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return true;
            }

            if (path.Length > 260 || path.IndexOfAny(new[] { '\\', ':', '*', '?', '"', '<', '>', '|', '\0' }) >= 0)
            {
                return false;
            }

            foreach (var segment in path.Split('/'))
            {
                if (segment.Length == 0)
                {
                    continue;
                }

                if (segment.Length > 128
                    || segment == "." || segment.Contains("..")
                    || segment.EndsWith(".", StringComparison.Ordinal)
                    || char.IsWhiteSpace(segment[segment.Length - 1])
                    || char.IsWhiteSpace(segment[0]))
                {
                    return false;
                }
            }

            return true;
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}