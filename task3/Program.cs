using workshop5;

Printer printer = new Printer();

printer.Print("Hello World");
printer.Print(42);
printer.Print("Welcome", 3);



NepaliTeacher nepali = new NepaliTeacher("Ram");
EnglishTeacher english = new EnglishTeacher("John");

nepali.Teaching();
nepali.SalaryInfo();

english.Teaching();
english.SalaryInfo();