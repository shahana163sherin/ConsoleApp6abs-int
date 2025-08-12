namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle v1 = new Car();
            v1.Start();
            v1.Drive();
            Vehicle v2 = new AeroPlane();
            v2.Drive();
            IAeroPlane a1= new AeroPlane();
            a1.fly();
        }
          public abstract class Vehicle
        {
            public void Start() => Console.WriteLine("Vehicle Started...");
            public abstract void Drive();
        }
        class Car : Vehicle
        {
            public override void Drive()
            {
                Console.WriteLine("Car is driving...");
            }
        }
        public interface IAeroPlane
        {
            void fly();
        }
        class AeroPlane : Vehicle, IAeroPlane
        {
            public void fly()
            {
                               Console.WriteLine("AeroPlane is flying...");
            }
            public override void Drive()
            {
                Console.WriteLine("Aeroplane is flying...");
            }
        }
    }
}
