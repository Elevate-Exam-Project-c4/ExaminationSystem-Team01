using System.Data.Common;
using System.Security.Claims;
using exam_system.Persistence.Implementation;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Enroll;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using Hangfire;
using Hangfire.SqlServer;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;

var name = "Amr_Finalization_Test_" + Guid.NewGuid().ToString("N");
var conn = $"Server=localhost;Database={name};Integrated Security=True;TrustServerCertificate=True";
var spy = new SqlSpy();
var http = new HttpContextAccessor();
var builder = Host.CreateApplicationBuilder();
var svc = builder.Services;
svc.AddLogging(x => x.AddConsole().SetMinimumLevel(LogLevel.Warning));
svc.AddSingleton<IHttpContextAccessor>(http);
svc.AddScoped<ICurrentUserService, CurrentUserService>();
svc.AddDbContext<AppDbContext>(opts => opts.UseSqlServer(conn).AddInterceptors(spy));
svc.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
svc.AddScoped<IUnitOfWork,UnitOfWork>();
svc.AddMediatR(typeof(FinalizeAttemptsCommand).Assembly);
svc.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(conn));
svc.AddHangfireServer(options =>
{
    options.SchedulePollingInterval = TimeSpan.FromSeconds(5);
    options.WorkerCount = 2;
});
using var host = builder.Build();
var provider = host.Services;
using var timeLimit = new CancellationTokenSource(TimeSpan.FromMinutes(4));
var ct = timeLimit.Token;
var hostStarted = false;
var checks = 0;
void Check(bool result, string label)
{
    if (!result) throw new Exception("FAIL: " + label);
    Console.WriteLine("PASS: " + label);
    checks++;
}
async Task<QuizAttempt> Read(Guid id)
{
    using var scope = provider.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    return await db.QuizAttempts.IgnoreQueryFilters().AsNoTracking().SingleAsync(a => a.Id == id, ct);
}
async Task<T> Send<T>(IRequest<T> req)
{
    using var scope = provider.CreateScope();
    return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(req, ct);
}
async Task<T> SendAsStudent<T>(IRequest<T> request, Guid studentId)
{
    var previous = http.HttpContext;
    http.HttpContext = new DefaultHttpContext
    {
        User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, studentId.ToString())], "SmokeTest"))
    };
    try { return await Send(request); }
    finally { http.HttpContext = previous; }
}
async Task WaitUntil(Func<Task<bool>> check, int maxSeconds = 30)
{
    var until = DateTime.UtcNow.AddSeconds(maxSeconds);
    while (DateTime.UtcNow < until && !await check()) await Task.Delay(100, ct);
    if (!await check()) throw new Exception("Timed out waiting for job.");
}
var now = DateTime.UtcNow;
var diploma = new Diploma { Id = Guid.NewGuid(), Title = "Integration Test Diploma" };
Quiz MakeQuiz(string title) => new() { Id=Guid.NewGuid(), DiplomaId=diploma.Id, Title=title, Status=QuizStatus.Published, StartDate=now.AddDays(-1), EndDate=now.AddDays(1), DurationMinutes=1, PassScore=3.13m };
var quiz = MakeQuiz("Quiz A");
var quizB = MakeQuiz("Quiz B");
var choices = Enumerable.Range(1,4).Select(i=>new Choice { Id=Guid.NewGuid(), Text="Option "+i }).ToArray();
var questions = Enumerable.Range(1,32).Select(i=>new Question{Id=Guid.NewGuid(), Text="Question "+i, Status=QuestionStatus.Active}).ToArray();
var students = Enumerable.Range(1,16).Select(i=>new ApplicationUser{Id=Guid.NewGuid(), UserName="test"+i, NormalizedUserName="TEST"+i, Email="test"+i+"@example.invalid", NormalizedEmail="TEST"+i+"@EXAMPLE.INVALID", FullName="Test Student "+i}).ToArray();
QuizAttempt MakeAttempt(int user, DateTime deadline, int total = 3, int correct = 1, AttemptStatus status=AttemptStatus.InProgress, Quiz? target=null)
{
    target ??=quiz;
    var a = new QuizAttempt { Id=Guid.NewGuid(), StudentId=students[user].Id, QuizId=target.Id, AttemptNumber=1,
        Deadline=deadline, StartTime=deadline.AddMinutes(-1), Status=status, QuizTitleSnapshot=target.Title, PassScoreSnapshot=target.PassScore };
    if(status is AttemptStatus.Submitted or AttemptStatus.TimedOut) { a.Score=77; a.Passed=true; a.SubmittedAt=deadline; }
    for(int i=0;i<total;i++)
    {
        var q=questions[i];
        var aq = new AttemptQuestion { Id=Guid.NewGuid(), AttemptId=a.Id, QuestionId=q.Id, Text=q.Text, OrderIndex=i };
        for(int c=0;c<4;c++) aq.AttemptQuestionChoices.Add(new AttemptQuestionChoice { Id=Guid.NewGuid(), AttemptId=a.Id, QuestionId=q.Id, ChoiceId=choices[c].Id, Text=choices[c].Text, IsCorrect=c==0, OrderIndex=c });
        if(i<correct) aq.Answer = new AttemptAnswer { Id=Guid.NewGuid(), AttemptId=a.Id, QuestionId=q.Id, SelectedChoiceId=choices[0].Id, AnsweredAt=a.StartTime };
        a.AttemptQuestions.Add(aq);
    }
    return a;
}
try
{
    using(var scope=provider.CreateScope())
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync(ct);
        db.Add(diploma); db.AddRange(quiz, quizB);
        db.AddRange(choices); db.AddRange(questions); db.AddRange(students);
        for(int i=0;i<questions.Length;i++)
        {
            var q=questions[i];
            foreach(var (choice,index) in choices.Select((x,i)=>(x,i)))
                db.Add(new QuestionChoice { Id=Guid.NewGuid(), QuestionId=q.Id, ChoiceId=choice.Id, IsCorrect=index==0, OrderIndex=index });
            if(i<3) db.Add(new QuizQuestion { Id=Guid.NewGuid(), QuizId=quiz.Id, QuestionId=q.Id, OrderIndex=i });
        }
        db.Add(new Enrollment { Id=Guid.NewGuid(), StudentId=students[0].Id, DiplomaId=diploma.Id });
        await db.SaveChangesAsync(ct);
    }
    var overdue1=MakeAttempt(1,now.AddMinutes(-5),32,1);
    var overdue2=MakeAttempt(2,now.AddMinutes(-4),3,2);
    var future=MakeAttempt(3,now.AddHours(1));
    var cancelled=MakeAttempt(4,now.AddMinutes(-3),status:AttemptStatus.Cancelled);
    var finalized=MakeAttempt(5, now.AddMinutes(-2), status:AttemptStatus.Submitted);
    var corrupt=MakeAttempt(6,now.AddMinutes(-1),0,0);
    var deleted=MakeAttempt(7,now.AddMinutes(-1)); deleted.IsDeleted=true;
    var scoped=MakeAttempt(8,now.AddMinutes(-1),target:quizB);
    using(var scope=provider.CreateScope())
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(overdue1,overdue2,future,cancelled,finalized,corrupt,deleted,scoped);
        await db.SaveChangesAsync(ct);
    }
    var jobClient = provider.GetRequiredService<IBackgroundJobClient>();
    var monitor = provider.GetRequiredService<JobStorage>().GetMonitoringApi();
    var scheduledBefore = monitor.ScheduledCount();
    var start=await SendAsStudent(new StartAttemptOrchestratorCommand(quiz.Id), students[0].Id);
    Check(start.Success && start.Data.IsNewAttempt,"Start creates attempt without calling global finalization");
    var started=await Read(start.Data.AttemptId);
    Check(started.Deadline-started.StartTime == TimeSpan.FromMinutes(1) && started.Status==AttemptStatus.InProgress,"Start persists duration-based UTC deadline");
    Check((await Read(overdue1.Id)).Status==AttemptStatus.InProgress,"Start does not sweep other students");
    Check(monitor.ScheduledCount()==scheduledBefore+1,"Start persists one delayed job in Hangfire SQL storage before any worker has started");
    var resume=await SendAsStudent(new StartAttemptOrchestratorCommand(quiz.Id),students[0].Id);
    Check(resume.Success && !resume.Data.IsNewAttempt && resume.Data.AttemptId==started.Id,"Start resumes same attempt");
    Check(monitor.ScheduledCount()==scheduledBefore+1,"Resume does not create a duplicate Hangfire job");
    spy.Reset();
    var manual=await SendAsStudent(new SubmitAttemptOrchestrator(started.Id),students[0].Id);
    var manualCommands=spy.Count;
    Check(manual.Success && manual.Data.Status==AttemptStatus.Submitted && manual.Data.Score==0 && !manual.Data.Passed,"Manual Submit finalizes immediately and returns summary");
    Check(manualCommands==2,$"Manual Submit uses two SQL commands (update + summary): {manualCommands}");
    Check((await Read(overdue1.Id)).Status==AttemptStatus.InProgress,"Manual Submit does not sweep other students");
    var wrong=await SendAsStudent(new SubmitAttemptOrchestrator(future.Id),students[0].Id);
    Check(!wrong.Success && wrong.Errors[0].Code=="Attempt.Forbidden","Ownership enforced");
    var early=await Send(new FinalizeAttemptsCommand(future.Id));
    Check(early.Success && early.Data==0 && (await Read(future.Id)).Status==AttemptStatus.InProgress,"Automatic single finalization cannot close early");
    var noId=await SendAsStudent(new FinalizeAttemptsCommand(),students[0].Id);
    Check(!noId.Success,"Student cannot trigger global finalization without ID");
    var zero=await Send(new FinalizeAttemptsCommand(Guid.Empty));
    Check(!zero.Success,"Empty attempt ID is not global");
    var unauthenticated=await Send(new SubmitAttemptOrchestrator(overdue1.Id));
    Check(!unauthenticated.Success && (await Read(overdue1.Id)).Status==AttemptStatus.InProgress,"Unauthenticated submit cannot use the automatic path");
    var unpublish=await Send(new UnpublishQuizOrchestratorCommand(quizB.Id));
    Check(!unpublish.Success && (await Read(scoped.Id)).Status==AttemptStatus.InProgress &&
        (await Read(overdue1.Id)).Status==AttemptStatus.InProgress,"Unpublish does not run finalization");
    spy.Reset();
    var bulk=await Send(new FinalizeAttemptsCommand());
    var bulkCommands=spy.Count;
    Check(bulk.Success && bulk.Data==3 && bulkCommands==1,$"Global finalization updates all three due attempts in one database command: {bulkCommands}");
    var a1=await Read(overdue1.Id); var a2=await Read(overdue2.Id);
    Check(a1.Status==AttemptStatus.TimedOut && a1.Score==3.13m && a1.Passed==true && a1.SubmittedAt==a1.Deadline,"SQL midpoint rounding, pass threshold and deadline timestamp correct");
    Check(a2.Status==AttemptStatus.TimedOut && a2.Score==66.67m && a2.Passed==true,"SQL scoring correctly rounds repeating decimal");
    Check((await Read(future.Id)).Status==AttemptStatus.InProgress,"Future attempts remain active");
    Check((await Read(cancelled.Id)).Status==AttemptStatus.Cancelled,"Cancelled attempts untouched");
    Check((await Read(finalized.Id)).Score==77,"Previously submitted result untouched");
    Check((await Read(corrupt.Id)).Status==AttemptStatus.InProgress,"Invalid zero-question attempt not silently finalized");
    Check((await Read(deleted.Id)).Status==AttemptStatus.InProgress,"Soft-deleted attempt untouched");
    spy.Reset();
    var repeat=await Send(new FinalizeAttemptsCommand());
    Check(repeat.Success && repeat.Data==0 && spy.Count==1,"Idempotent repeat performs one SQL command");
    var repeatSpecific=await Send(new FinalizeAttemptsCommand(overdue1.Id));
    Check(repeatSpecific.Success && repeatSpecific.Data==0,"Delayed job after prior finalization is a no-op");
    var delayedAttempt=MakeAttempt(9,DateTime.UtcNow.AddSeconds(8),3,1);
    var otherAttempt=MakeAttempt(10,DateTime.UtcNow.AddHours(1),3,2);
    using(var scope=provider.CreateScope())
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(delayedAttempt, otherAttempt); await db.SaveChangesAsync(ct);
    }
    var delayedJobId=jobClient.Schedule<DelayedAttemptFinalizerJob>(
        j=>j.FinalizeAsync(delayedAttempt.Id), new DateTimeOffset(delayedAttempt.Deadline.AddSeconds(1)));
    Check((await Read(delayedAttempt.Id)).Status==AttemptStatus.InProgress,"Persisted delayed job does not finalize before deadline");
    await host.StartAsync(ct);
    hostStarted=true;
    await WaitUntil(async()=> (await Read(delayedAttempt.Id)).Status==AttemptStatus.TimedOut);
    await WaitUntil(()=>Task.FromResult(monitor.JobDetails(delayedJobId)?.History.Any(s=>s.StateName=="Succeeded")==true));
    Check(true,"Hangfire SQL worker completed the persisted delayed job");
    Check((await Read(delayedAttempt.Id)).Score==33.33m,"Delayed job fired at stored deadline and graded single attempt");
    Check((await Read(otherAttempt.Id)).Status==AttemptStatus.InProgress,"Delayed job affected no other attempt");
    var race = MakeAttempt(12,DateTime.UtcNow.AddSeconds(-2),3,1);
    using(var scope=provider.CreateScope())
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.Add(race); await db.SaveChangesAsync(ct);
    }
    var raceResults=await Task.WhenAll(
        SendAsStudent(new FinalizeAttemptsCommand(race.Id),students[12].Id), Send(new FinalizeAttemptsCommand(race.Id)));
    Check(raceResults.All(r=>r.Success) && raceResults.Sum(r=>r.Data)==1 &&
        (await Read(race.Id)).Score==33.33m,"Concurrent manual and delayed requests finalize exactly once");

    var secondStart=await SendAsStudent(new StartAttemptOrchestratorCommand(quiz.Id),students[0].Id);
    Check(secondStart.Success && secondStart.Data.IsNewAttempt,"Second Start schedules a new duration-based attempt");
    var secondAttempt=await Read(secondStart.Data.AttemptId);
    Check(secondAttempt.Status==AttemptStatus.InProgress,"Actual Start leaves the new attempt active");
    // No recurring job has been started yet. Do not manually queue the new attempt.
    var until=secondAttempt.Deadline.AddSeconds(30);
    while (DateTime.UtcNow < until && (await Read(secondAttempt.Id)).Status==AttemptStatus.InProgress)
        await Task.Delay(500,ct);
    var automaticallyClosed=await Read(secondAttempt.Id);
    Console.WriteLine($"Delayed Start verification: status={automaticallyClosed.Status}, deadline={automaticallyClosed.Deadline:O}, submitted={automaticallyClosed.SubmittedAt:O}, score={automaticallyClosed.Score}");
    Check(automaticallyClosed.Status==AttemptStatus.TimedOut &&
        automaticallyClosed.SubmittedAt==automaticallyClosed.Deadline && automaticallyClosed.Score==0,
        "Actual Start schedules the delayed job: after one minute it closes without Submit or recurring sweep");
    var missed = MakeAttempt(11,DateTime.UtcNow.AddSeconds(-2),3,0);
    using(var scope=provider.CreateScope())
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.Add(missed); await db.SaveChangesAsync(ct);
    }
    provider.GetRequiredService<IRecurringJobManager>().AddOrUpdate<AttemptDeadlineFinalizerJob>(
        "finalize-expired-attempts", j=>j.FinalizeAsync(), Cron.Minutely());
    // Let Hangfire enqueue the recurring job on its actual schedule; do not trigger it manually.
    await WaitUntil(async()=> (await Read(missed.Id)).Status==AttemptStatus.TimedOut, 85);
    Check((await Read(missed.Id)).Score==0,"Independent minutely Hangfire job automatically recovers missed delayed job");
    await host.StopAsync(CancellationToken.None);
    hostStarted=false;
    Console.WriteLine($"ALL {checks} CHECKS PASSED");
}
finally
{
    if(hostStarted)
        await host.StopAsync(CancellationToken.None);
    using var scope=provider.CreateScope();
    var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if(db.Database.GetDbConnection().Database==name && name.StartsWith("Amr_Finalization_Test_"))
        await db.Database.EnsureDeletedAsync();
    Console.WriteLine("Disposable database cleaned up: "+name);
}

sealed class SqlSpy : DbCommandInterceptor
{
    private int count;
    public int Count => Volatile.Read(ref count);
    public void Reset()=>Interlocked.Exchange(ref count,0);
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData data, InterceptionResult<int> result, CancellationToken token=default)
    {
        Interlocked.Increment(ref count);
        return base.NonQueryExecutingAsync(command,data,result,token);
    }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData data, InterceptionResult<DbDataReader> result, CancellationToken token=default)
    {
        Interlocked.Increment(ref count);
        return base.ReaderExecutingAsync(command,data,result,token);
    }
}
