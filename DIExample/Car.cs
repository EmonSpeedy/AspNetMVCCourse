using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIExample;

public class Car
{
    public IEngine _engine;

    //public Car(IEngine engine)
    //{
    //    _engine = engine;
    //}
    public void Drive(IEngine engine)
    {
        engine.Start();
        Console.WriteLine("Car is Running...");
    }
}
