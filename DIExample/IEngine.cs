using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIExample;

public interface IEngine
{
    void Start();
}

public class EngineType
{
    public void Type()
    {
        Console.WriteLine("This is an Engine Type Class");
    }
}
