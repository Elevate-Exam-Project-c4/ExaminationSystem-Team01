# Automatic submission / recovery — SQL Server smoke test

Run from the repository root with .NET 10 and a **local SQL Server** instance whose Windows-authenticated development account may create and delete databases.

```powershell
dotnet run --project Tests/AutomaticSubmissionSmoke/AutomaticSubmissionSmoke.csproj
```

The harness creates and deletes a uniquely named disposable `Amr_Finalization_Test_<guid>` database using the actual EF Core model; it never uses the application's configured database or credentials. It takes roughly one minute because it verifies the real Start → delayed execution path with a one-minute quiz. The interceptor counts EF SQL commands for the successful recurring and manual paths.

Architecture:

- Start persists the attempt and snapshot, then schedules one delayed worker at the stored UTC deadline. Resume scheduling is deduplicated.
- Manual Submit awaits `FinalizeAttemptsCommand(AttemptId)`. The handler reads the authenticated student's identity internally to enforce ownership; the existing summary query then builds the HTTP response.
- The delayed worker invokes `FinalizeAttemptsCommand(AttemptId)`; it never closes an attempt early.
- The recurring worker invokes `FinalizeAttemptsCommand()` periodically, including on startup. The conditional SQL UPDATE sets status, submission time, score, pass flag and audit data without a preliminary ID query.
- The delayed queue is in memory. A process restart or transient error is recovered by the independent recurring sweep, not by a persisted per-attempt queue; with a healthy database and running host, recovery happens on the next sweep plus processing time. Existing schedule table/migrations are intentionally retained for compatibility; old scheduling/backoff rows are no longer consumed.
- If Start encounters an expired previous InProgress attempt, it schedules its delayed processing and returns a retryable 409 until finalization completes. It does not finalize inline or sweep unrelated students.
- Zero-question attempts are not marked submitted: manual submission reports an error, while automatic runs leave malformed rows unchanged for follow-up. Retry is on each recurring sweep, not the old per-attempt exponential backoff.
- Unpublish checks active attempts without invoking finalization; a pending expired attempt may briefly block unpublishing until the worker closes it.
- The test suite verifies same-attempt competing finalization requests, but does not redesign concurrent AnswerQuestion writes or load-test the bulk SQL query.
