using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace SohoTavern.Api.Shared;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, statusCode, message) = exception switch
        {
            // ── Custom Exceptions ─────────────────────────────────────────────
            NotFoundException ex => ("fail", 404, ex.Message),
            UnauthorizedException ex => ("fail", 403, ex.Message),
            BadRequestException ex => ("fail", 400, ex.Message),
            ConflictException ex => ("fail", 409, ex.Message),

            // ── EF Core Unique Constraint Violations ──────────────────────────
            DbUpdateException { InnerException: PostgresException { SqlState: "23505" } pgEx }
                => ("fail", 409, ResolveUniqueConstraintMessage(pgEx)),

            // ── EF Core General DB Errors ─────────────────────────────────────
            DbUpdateException ex
                => ("error", 500, $"A database error occurred: {ex.InnerException?.Message ?? ex.Message}"),

            // ── Argument / Validation Errors ──────────────────────────────────
            ArgumentNullException ex => ("fail", 400, $"A required value is missing: {ex.ParamName}"),
            ArgumentException ex => ("fail", 400, ex.Message),
            InvalidOperationException ex => ("fail", 400, ex.Message),
            FormatException => ("fail", 400, "One or more fields contain an invalid format."),

            // ── Unauthorized (JWT / Auth) ─────────────────────────────────────
            UnauthorizedAccessException ex => ("fail", 403, ex.Message),

            // ── Catch-all ─────────────────────────────────────────────────────
            _ => ("error", 500, "Something went wrong on our end. Please try again later.")
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new { status, message }, ct);

        return true;
    }

    private static string ResolveUniqueConstraintMessage(PostgresException ex)
    {
        return ex.ConstraintName switch
        {
            "ix_users_email" => "An account with this email address already exists. Please use a different email or log in.",
            "ix_checklists_date_created_by" => "You have already submitted a checklist for this date. Please edit the existing one instead.",
            _ => "This record already exists. Please check your input and try again."
        };
    }
}