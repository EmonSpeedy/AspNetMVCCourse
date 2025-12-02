using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEssential
{
    internal class Box<T>
    {
        public T Value
        {
            get; set;
        }
    }

    internal class Normal
    {
        public string Value
        {
            get; set;
        }

    }

    public class Person : IEntity<int, string>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
    {
        
    }
    public interface IEntity<T, V>
    {
        T Id { get; set; }
        V CreatedBy { get; set; }
        V UpdatedBy { get; set; }
    }
}
