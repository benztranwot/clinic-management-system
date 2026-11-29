using Microsoft.AspNetCore.Http.Features;

namespace HealthcareApp.Api.Hosting;

internal static class HostedDemoFrontend
{
    public static void UseHostedDemoFrontend(this WebApplication app, string auth0Authority)
    {
        const int maxRequestBytes = 64 * 1024;
        var index = app.Environment.WebRootFileProvider.GetFileInfo("index.html");
        if (!index.Exists)
            throw new InvalidOperationException(
                "Publish the frontend to wwwroot before enabling hosted frontend mode."
            );

        if (
            !Uri.TryCreate(auth0Authority, UriKind.Absolute, out var authority)
            || authority.Scheme != Uri.UriSchemeHttps
        )
            throw new InvalidOperationException(
                "Hosted frontend mode requires an HTTPS Auth0 authority."
            );

        var auth0Origin = authority.GetLeftPart(UriPartial.Authority);
        var contentSecurityPolicy =
            "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; font-src 'self'; "
            + $"connect-src 'self' {auth0Origin}; frame-src {auth0Origin}; "
            + "base-uri 'self'; form-action 'self'; object-src 'none'; frame-ancestors 'none'";

        app.Use(
            async (context, next) =>
            {
                var limit = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
                if (limit is { IsReadOnly: false, MaxRequestBodySize: null or > maxRequestBytes })
                    limit.MaxRequestBodySize = maxRequestBytes;

                context.Response.OnStarting(() =>
                {
                    var headers = context.Response.Headers;
                    headers["Content-Security-Policy"] = contentSecurityPolicy;
                    headers["X-Content-Type-Options"] = "nosniff";
                    headers["X-Frame-Options"] = "DENY";
                    headers["Referrer-Policy"] = "no-referrer";
                    headers["Permissions-Policy"] =
                        "camera=(), microphone=(), geolocation=(), payment=(), usb=()";
                    headers["Cross-Origin-Opener-Policy"] = "same-origin";
                    if (context.Request.IsHttps)
                        headers["Strict-Transport-Security"] =
                            "max-age=31536000; includeSubDomains";

                    return Task.CompletedTask;
                });
                await next(context);
            }
        );

        app.UseWhen(
            context => !context.Request.Path.StartsWithSegments("/api"),
            frontend =>
            {
                frontend.UseStaticFiles(
                    new StaticFileOptions
                    {
                        OnPrepareResponse = file =>
                            file.Context.Response.Headers.CacheControl =
                                file.Context.Request.Path.StartsWithSegments("/assets")
                                    ? "public, max-age=31536000, immutable"
                                    : "no-cache",
                    }
                );

                frontend.Use(
                    async (context, next) =>
                    {
                        var request = context.Request;
                        if (
                            context.GetEndpoint() is not null
                            || (
                                !HttpMethods.IsGet(request.Method)
                                && !HttpMethods.IsHead(request.Method)
                            )
                            || request.Path.StartsWithSegments("/assets")
                            || Path.HasExtension(request.Path.Value)
                        )
                        {
                            await next(context);
                            return;
                        }

                        context.Response.ContentType = "text/html; charset=utf-8";
                        context.Response.ContentLength = index.Length;
                        context.Response.Headers.CacheControl = "no-cache";
                        if (HttpMethods.IsGet(request.Method))
                            await context.Response.SendFileAsync(index, context.RequestAborted);
                    }
                );
            }
        );
    }
}
