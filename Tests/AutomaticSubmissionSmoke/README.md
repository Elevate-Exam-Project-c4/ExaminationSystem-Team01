# Automatic submission / recovery — SQL Server + Hangfire smoke test

Run from the repository root with .NET 10 and a **local SQL Server** instance whose Windows-authenticated development account may create and delete databases.

```powershell
dotnet run --project Tests/AutomaticSubmissionSmoke/AutomaticSubmissionSmoke.csproj
```

The harness creates and deletes a uniquely named disposable `Amr_Finalization_Test_<guid>` database, using the actual EF Core model and Hangfire SQL storage. It never uses the application's configured database or credentials. Allow roughly two minutes: an actual one-minute Start is scheduled without a recurring worker, and then the independent minutely recurring job is allowed to run naturally. The interceptor counts only EF Core business SQL commands, not Hangfire's own storage operations.

Architecture:

- Start persists the attempt and snapshot, then schedules one Hangfire delayed job one second after the stored UTC deadline, allowing for Hangfire's second-level scheduling precision without extending the exam or changing the persisted deadline. Resume does not schedule a duplicate.
- Manual Submit awaits `FinalizeAttemptsCommand(AttemptId)` directly. The handler reads the authenticated student's identity internally to enforce ownership; the existing summary query builds the HTTP response.
- `DelayedAttemptFinalizerJob.FinalizeAsync(AttemptId)` invokes the same command with an ID; it never closes an attempt early.
- `AttemptDeadlineFinalizerJob.FinalizeAsync()` invokes the same command without an ID. Program.cs registers a minutely Hangfire recurring job. It is independent of HTTP requests.
- Both job types are persisted in Hangfire SQL storage using DefaultConnection. Hangfire creates its own schema/tables on startup, so the database user needs the appropriate schema permissions. No public job dashboard is registered. Scheduled jobs are checked every five seconds; execution can be later if the server is down or workers are busy.
- The conditional finalization SQL UPDATE sets status, submission time, score, pass flag and audit data without a preliminary ID query. A single projection calculates the score with Math.Round to two decimal places; SQL Server rounds midpoint values away from zero (3.125 becomes 3.13). The pass result uses the same rounded score. Hangfire has additional SQL operations for job scheduling, state and polling.
- If Start encounters an expired previous InProgress attempt, it returns a retryable 409 until automatic finalization finishes. Unpublish likewise checks active attempts without invoking finalization.
- Zero-question attempts remain unchanged in automatic runs; manual submission reports an error. Existing schedule table/migrations are intentionally retained for compatibility; old schedule/backoff rows are no longer consumed.
- The smoke test verifies competing finalization requests but does not redesign concurrent AnswerQuestion writes or load-test the bulk SQL query.
