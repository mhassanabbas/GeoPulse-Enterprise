# Why this folder is empty

The original migrations here were generated for **SQL Server** and can't be
reused for **PostgreSQL** — the column types and SQL syntax EF Core generates
are provider-specific.

Rather than block deployment on regenerating them, `Program.cs` now calls
`dbContext.Database.EnsureCreated()` on startup, which creates the
`GeofenceZones`, `AlertRules`, `Users`, and `AuditLogs` tables directly from
the current model the first time the app runs against an empty database.
This is what lets a fresh Render Postgres database work immediately with no
manual migration step.

**Trade-off:** `EnsureCreated()` is great for getting live quickly, but it
doesn't track schema history — if you change an entity later, it won't
generate an upgrade path for an existing database. Once the schema is
stable, switch to real migrations instead:

```bash
cd GeoPulse/GeoPulse.API
dotnet ef migrations add InitialCreate --project ../GeoPulse.Infrastructure --startup-project .
```

Then replace `EnsureCreated()` in `Program.cs` with `dbContext.Database.Migrate()`.
