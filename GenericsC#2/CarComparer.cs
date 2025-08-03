using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsC_2
{
    internal class CarComparer : IEquatable<Car>
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public decimal Speed { get; set; }
        public bool Equals(Car? other)
        {
            if (other is null)
                return false;

            return this.Id == other.Id &&
                   this.Model == other.Model &&
                   this.Speed == other.Speed;
        }
    }
}
