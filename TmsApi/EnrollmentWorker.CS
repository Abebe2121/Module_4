public class EnrollmentWorker(IServiceScopeFactory scopeFactory)
{
    // ✅ scopeFactory is a singleton itself — safe to inject into singletons

    public void ProcessBatch()
    {
        // Create a short-lived scope for this unit of work
        using var scope = scopeFactory.CreateScope();

        // Resolve the scoped service FROM THIS SCOPE
        var svc = scope.ServiceProvider
            .GetRequiredService<IEnrollmentService>();

        // Use it — scope disposes when 'using' block ends
        svc.GetAllAsync().GetAwaiter().GetResult();

    } // ← scope disposed here, scoped services cleaned up
}