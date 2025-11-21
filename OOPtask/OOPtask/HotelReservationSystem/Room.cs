using System;

namespace HotelReservationSystem
{
    internal class Room
    {
        private static int _idCounter = 0;

        public int Id { get; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int PersonCapacity { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Room(string name, double price, int personCapacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty!");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero!");

            if (personCapacity <= 0)
                throw new ArgumentException("Person capacity must be greater than zero!");

            _idCounter++;
            Id = _idCounter;

            Name = name;
            Price = price;
            PersonCapacity = personCapacity;
        }

        public string ShowInfo()
        {
            return $"Id: {Id}, Name: {Name}, Price: {Price}, Capacity: {PersonCapacity}, IsAvailable: {IsAvailable}";
        }

        public override string ToString()
        {
            return ShowInfo();
        }
    }
}
