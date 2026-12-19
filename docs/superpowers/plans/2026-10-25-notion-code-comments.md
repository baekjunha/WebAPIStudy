# 10/21 Notion Code Comments Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add beginner-friendly Korean comments to the project's instructional C# code, grounded in the 10/21 Notion lesson, without changing runtime behavior.

**Architecture:** Keep the existing two-project solution and all method signatures intact. Explain the request path from ASP.NET Core startup and routing through controllers and EF Core to SQL Server, while clearly separating generated migration code from hand-written application code.

**Tech Stack:** C# 12, ASP.NET Core 8, Entity Framework Core 8.0.3, SQL Server LocalDB

**Spec:** Notion page `1021 | 웹 API·EF Core·REST CRUD (최종)` and its linked MapGet, ValuesController, GameResult, EF Core, Migration, RankingController, and Postman CRUD pages.

## Global Constraints

- Comments must be written in friendly Korean for a learner encountering ASP.NET Core and EF Core for the first time.
- Do not change routes, method signatures, database mappings, return values, or runtime behavior.
- Explain WHAT, WHY, HOW, and DEBUG/verification points where they help the reader follow the request flow.
- Do not edit auto-generated designer and model-snapshot files; explain their role from the main migration file instead.
- Preserve the lesson's distinction between `Add-Migration` and `Update-Database`, and between EF Core change tracking and `SaveChanges()`.
- No commit step is possible because the workspace is not currently a Git repository.

## Review Focus

- Comments must not claim that defining `GameResult` alone creates a database table.
- Comments must distinguish route IDs from `UserId` and SQL Server's Identity-generated `Id`.
- Comments must state that `Add`/`Remove`/property assignment is tracked first and `SaveChanges()` performs the database write.
- Comments must distinguish a Boolean response body from an HTTP success or error status code.
- Comments must use the actual launch profile port rather than presenting the lesson's port 9999 as fixed.

---

### Task 1: Explain application startup and routing

**Files:**
- Modify: `WebAPIStudy/Program.cs`
- Modify: `ServerStudy/Program.cs`

**Interfaces:**
- Consumes: Existing `WebApplication`, controller registration, and `ApplicationDbContext` configuration.
- Produces: Comments describing builder, DI registration, application build, endpoint mapping, and the request-listening loop.

- [x] Add comments to the minimal API startup path without changing statements.
- [x] Add comments to the controller/EF Core startup path, including connection-string failure behavior.
- [x] Verify both files retain their original executable statements and ordering.

### Task 2: Explain controller routing and response formats

**Files:**
- Modify: `ServerStudy/Controllers/ValuesController.cs`
- Modify: `ServerStudy/Controllers/RankingController.cs`

**Interfaces:**
- Consumes: Attribute routing, dependency injection, LINQ queries, EF Core change tracking, and CRUD methods.
- Produces: Comments mapping every endpoint to its HTTP request, data source, response shape, and verification method.

- [x] Explain `ApiController`, `Route`, `HttpGet`, `ContentResult`, and `text/html` in `ValuesController`.
- [x] Explain constructor injection and GET list/single-item behavior in `RankingController`.
- [x] Explain POST, PUT, and DELETE request data, change tracking, `SaveChanges()`, and current Boolean response semantics.
- [x] Preserve all existing routes, signatures, assignments, and return values.

### Task 3: Explain the EF Core model, context, and migration

**Files:**
- Modify: `ServerStudy/Models/GameResult.cs`
- Modify: `ServerStudy/Data/ApplicationDbContext.cs`
- Modify: `ServerStudy/Migrations/20261025051422_Ranking.cs`

**Interfaces:**
- Consumes: `GameResult`, `DbSet<GameResult>`, `DbContextOptions`, and generated `MigrationBuilder` calls.
- Produces: Comments connecting C# properties to table columns and explaining how a migration is applied or reverted.

- [x] Explain each model property and the distinction between `Id` and `UserId`.
- [x] Explain `DbContext`, `DbSet`, options injection, and why a migration is still required.
- [x] Explain generated `Up`/`Down`, Identity, nullability, primary key, and migration application.
- [x] Leave `*.Designer.cs` and `ApplicationDbContextModelSnapshot.cs` untouched because EF Core regenerates/manages them.

### Task 4: Verify comments do not alter behavior

**Files:**
- Test: `WebAPIStudy.sln`

**Interfaces:**
- Consumes: All commented C# files from Tasks 1-3.
- Produces: A successful solution build with the same known nullable warnings and no new errors.

- [x] Run `dotnet build WebAPIStudy.sln --no-restore -t:Rebuild`.
- [x] Confirm zero build errors and the same four pre-existing nullable warnings.
- [x] Review the final diff to confirm only comments, readability-only whitespace, and the implementation plan were added.
