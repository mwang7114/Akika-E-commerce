using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using Microsoft.AspNet.Identity;
using System;
using Microsoft.Owin.Security.Facebook;
using System.Data.Entity.Core.Metadata.Edm;
using System.Web.Mvc;

[assembly: OwinStartup(typeof(WebHasaki.Startup))]

namespace WebHasaki
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Home/DangNhap"), 
                ExpireTimeSpan = TimeSpan.FromMinutes(30),
                SlidingExpiration = true
            });

            app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions
            {
                options.ClientId = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID");
                options.ClientSecret = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_SECRET");
                CallbackPath = new PathString("/Home/GoogleCallback"),
                Scope = { "openid", "email", "profile" },
                SignInAsAuthenticationType = DefaultAuthenticationTypes.ApplicationCookie
            });

            var options = new FacebookAuthenticationOptions
            {
                AppId = Environment.GetEnvironmentVariable("FACEBOOK_APP_ID"),
                AppSecret = Environment.GetEnvironmentVariable("FACEBOOK_APP_SECRET"),
                SignInAsAuthenticationType = "ApplicationCookie", 
                Provider = new FacebookAuthenticationProvider
                {
                    OnAuthenticated = async context =>
                    {
                        context.Identity.AddClaim(new System.Security.Claims.Claim("FacebookAccessToken", context.AccessToken));
                    }
                }
            };

            app.UseFacebookAuthentication(options);
        }
    }
}