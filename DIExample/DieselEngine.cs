using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIExample;

public class DieselEngine : EngineType, IEngine
{
    public void Start()
    {
        Console.WriteLine("Diesel Engine is Starting...");
    }
}

public class PetrolEngine : IEngine
{
    public void Start()
    {
        Console.WriteLine("Petrol Engine is Starting...");
    }
}
