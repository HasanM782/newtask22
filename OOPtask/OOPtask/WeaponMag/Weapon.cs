using System;

namespace OOPtask.WeaponMag
{
    internal class Weapon
    {
        public int MagCapacity { get; private set; }
        public int BulletsCount { get; private set; }
        public double MagEmptyTime { get; private set; }
        public bool FireMode { get; private set; }

        public Weapon(int magCapacity, double magEmptyTime, bool fireMode)
        {
            MagCapacity = magCapacity;
            BulletsCount = magCapacity;
            MagEmptyTime = magEmptyTime;
            FireMode = fireMode;
        }

        public void Shoot()
        {
            if (BulletsCount > 0)
            {
                BulletsCount--;
                Console.WriteLine("Bang! Remaining: " + BulletsCount);
            }
            else
            {
                Console.WriteLine("No bullets! Reload!");
            }
        }

        public void Fire()
        {
            if (BulletsCount == 0)
            {
                Console.WriteLine("No bullets! Reload!");
                return;
            }

            double timePerShot = MagEmptyTime / MagCapacity;
            double totalTime = BulletsCount * timePerShot;

            if (!FireMode)
            {
                for (int i = 0; i < BulletsCount; i++)
                    Console.WriteLine("Bang!");
            }
            else
            {
                Console.WriteLine($"Firing {BulletsCount} bullets...");
            }

            Console.WriteLine($"Magazine emptied in {totalTime:0.00} seconds.");
            BulletsCount = 0;
        }

        public int GetRemainBulletCount()
        {
            return MagCapacity - BulletsCount;
        }

        public void Reload()
        {
            BulletsCount = MagCapacity;
            Console.WriteLine("Reloaded! Bullets: " + BulletsCount);
        }

        public void ChangeFireMode()
        {
            FireMode = !FireMode;
            Console.WriteLine("Fire mode: " + (FireMode ? "Automatic" : "Single"));
        }

        public void EditCapacity(int capacity)
        {
            if (capacity < BulletsCount)
                throw new Exception("Capacity cannot be less than current bullets.");

            MagCapacity = capacity;
        }

        public void EditBullets(int bullets)
        {
            if (bullets < 0 || bullets > MagCapacity)
                throw new Exception("Invalid bullet count");

            BulletsCount = bullets;
        }

        public void EditEmptyTime(double time)
        {
            if (time <= 0)
                throw new Exception("Invalid empty time");

            MagEmptyTime = time;
        }
    }
}
