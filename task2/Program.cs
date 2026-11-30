using workshop5;

Car car = new Car("Toyota", 120, 5);
Motorcycle bike = new Motorcycle("Yamaha", 90, false);


car.Start();
car.DisplayInfo();
car.Stop();

Console.WriteLine();

bike.Start();
bike.DisplayInfo();
bike.Stop();