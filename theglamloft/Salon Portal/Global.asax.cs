using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;

namespace Salon_Portal
{
    public class Global : HttpApplication
    {

        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            GlobalConfiguration.Configure(config =>
            {
                config.MapHttpAttributeRoutes(); // Enable attribute routing
                config.Routes.MapHttpRoute(
                    name: "DefaultApi",
                    routeTemplate: "api/{controller}/{id}",
                    defaults: new { id = RouteParameter.Optional }
                );
            });

            ScriptManager.ScriptResourceMapping.AddDefinition("jquery",
     new ScriptResourceDefinition
     {
         Path = "~/Scripts/jquery-3.7.1.min.js",
         DebugPath = "~/Scripts/jquery-3.7.1.js",
         CdnPath = "https://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.1.min.js",
         CdnDebugPath = "https://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.1.js",
         CdnSupportsSecureConnection = true,
         LoadSuccessExpression = "window.jQuery"
     });
        }

        void Session_Start(object sender, EventArgs e)
        {
            // Code that runs when a new session is started    
            if (Session["User_Id"] != null || Session["UserName"] != null)
            {
                //Redirect to Home Page if Session is not null    
                Response.Redirect("Home.aspx");
            }
            else
            {
                //Redirect to Login Page if Session is null & Expires     
                Response.Redirect("Default.aspx");
            }
        }

    }
}