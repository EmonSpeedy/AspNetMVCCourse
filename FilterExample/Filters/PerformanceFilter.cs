using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace FilterExample.Filters;

public class PerformanceFilter : IActionFilter
{
    private Stopwatch _timer;
    public void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Action is executing.");
        _timer = Stopwatch.StartNew();
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        _timer.Stop();
        var elapsed = _timer.Elapsed;
        Console.WriteLine($"Action has executed in {elapsed} ms");
    }
}

//Authorization Filter
//Resource Filter
//Result Filter
//Exception Filter
//Action Filter

public class PerformanceAttribute : TypeFilterAttribute
{
    public PerformanceAttribute() : base(typeof(PerformanceFilter))
    {
    }
}

