using Microsoft.AspNetCore.Mvc;

namespace DependencyLifetime.Controllers;

[ApiController]
[Route("[controller]")]
public class DependencyDemoController : Controller
{
    private readonly TransiantOperation _transiantOperation1;
    private readonly ScopedOperation _scopedOperation1;
    private readonly SingleTonOperation _singletonOperation1;
    private readonly TransiantOperation _transiantOperation2;
    private readonly ScopedOperation _scopedOperation2;
    private readonly SingleTonOperation _singletonOperation2;

    public DependencyDemoController(
        TransiantOperation transiantOperation1,
        ScopedOperation scopedOperation1,
        SingleTonOperation singletonOperation1,
        TransiantOperation transiantOperation2,
        ScopedOperation scopedOperation2,
        SingleTonOperation singletonOperation2
    )
    {
        _transiantOperation1 = transiantOperation1;
        _scopedOperation1 = scopedOperation1;
        _singletonOperation1 = singletonOperation1;

        _transiantOperation2 = transiantOperation2;
        _scopedOperation2 = scopedOperation2;
        _singletonOperation2 = singletonOperation2;
    }
        
    public IActionResult Index()
    {
        return Ok(new
            {
            Transiant1 = _transiantOperation1.OperationID,
            Transiant2 = _transiantOperation2.OperationID,
            Scoped1 = _scopedOperation1.OperationID,
            Scoped2 = _scopedOperation2.OperationID,
            Singleton1 = _singletonOperation1.OperationID,
            Singleton2 = _singletonOperation2.OperationID
        });
    }
}
