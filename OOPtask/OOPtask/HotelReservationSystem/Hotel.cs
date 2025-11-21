using enumstructertasks.Exceptions;
using System;

namespace HotelReservationSystem
{
    internal class Hotel
    {
        public string Name { get; set; }

        private Room[] Rooms = new Room[0];

        public Hotel(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Hotel name cannot be empty!");

            Name = name;
        }

        public void AddRoom(Room room)
        {
            Array.Resize(ref Rooms, Rooms.Length + 1);
            Rooms[Rooms.Length - 1] = room;
        }

        // Indexer
        public Room this[int index]
        {
            get => Rooms[index];
            set => Rooms[index] = value;
        }

        // Reserve
        public void Reserve(int? roomId)
        {
            if (roomId == null)
                throw new NotFoundException("Room id cannot be null!");

            foreach (var room in Rooms)
            {
                if (room.Id == roomId)
                {
                    if (!room.IsAvailable)
                        throw new NotAvailableException("Room is not available!");

                    room.IsAvailable = false;
                    return;
                }
            }

            throw new NotFoundException("Room not found!");
        }
    }
}
