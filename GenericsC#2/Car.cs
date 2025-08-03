using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsC_2
{
    internal class Car
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public decimal Speed { get; set; }
        public Car(int _Id,string _Model,decimal _Speed)
        {
            Id = _Id;
            Model = _Model;
            Speed = _Speed;
        }
        public override string ToString()
        {
            return $"Id is :{Id}\n,Model is :{Model}\n Speed is :{Speed}";
        }
        public override bool Equals(object? obj)
        {
            Car? Car = obj as Car;
            if(Car == null)
            {
                return false;
            }
            return this.Id == Car.Id && this.Model == Car.Model && this.Speed == Car.Speed;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id,Model,Speed);
        }
    }
}
