using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;

namespace CicloHelper.Infrastructure.Authentication;

/// <summary>
/// Test-only endpoints for retrieving captured email codes during automated testing.
/// These endpoints are ONLY registered in Development environment.
/// </summary>
public static class TestEmailEndpoints
{
    public static IEndpointRouteBuilder MapTestEmailEndpoints(this IEndpointRouteBuilder endpoints, IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return endpoints;
        }

        var group = endpoints.MapGroup("/api/v1/test").WithTags("Test");

        // Get all captured emails (for debugging)
        group.MapGet("/emails", () =>
        {
            var allEmails = new Dictionary<string, List<object>>();
            foreach (var kvp in DevelopmentEmailSender.GetAllEmails())
            {
                allEmails[kvp.Key] = kvp.Value.Select(e => new
                {
                    e.ToEmail,
                    e.Code,
                    e.MaskedEmail,
                    e.SentAt
                }).Cast<object>().ToList();
            }
            return Results.Ok(allEmails);
        }).WithName("GetAllTestEmails");

        // Get latest email for a specific email address
        group.MapGet("/emails/latest", (string email) =>
        {
            var latest = DevelopmentEmailSender.GetLatestEmailFor(email);
            if (latest == null)
            {
                return Results.NotFound(new { message = "No emails found for this address" });
            }
            return Results.Ok(new
            {
                latest.ToEmail,
                latest.Code,
                latest.MaskedEmail,
                latest.SentAt
            });
        }).WithName("GetLatestTestEmail");

        // Get just the code for a specific email (simplified for Playwright tests)
        group.MapGet("/code", (string email) =>
        {
            var code = DevelopmentEmailSender.GetLatestCodeFor(email);
            if (code == null)
            {
                return Results.NotFound(new { message = "No code found for this email" });
            }
            return Results.Ok(new { code });
        }).WithName("GetTestCode");

        // Clear emails for a specific address
        group.MapDelete("/emails", (string email) =>
        {
            DevelopmentEmailSender.ClearEmailsFor(email);
            return Results.Ok(new { message = "Emails cleared" });
        }).WithName("ClearTestEmails");

        // Clear all captured emails
        group.MapDelete("/emails/all", () =>
        {
            DevelopmentEmailSender.ClearAllEmails();
            return Results.Ok(new { message = "All emails cleared" });
        }).WithName("ClearAllTestEmails");

        return endpoints;
    }
}
