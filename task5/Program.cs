using workshop5;

Laptop laptop = new Laptop("Dell", 85000);
Smartphone phone = new Smartphone("Samsung", 55000);

laptop.ShowInfo();
laptop.TurnOnBattery();

Console.WriteLine();

phone.ShowInfo();
phone.EnableCamera();