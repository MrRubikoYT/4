Console.WriteLine("Сколько тебе лет - ");
int age = Convert.ToInt32(Console.ReadLine());
if ((age >= 0) && (age <= 10))
        {
    Console.WriteLine("Ты ребёнок");
        }  
else if ((age >= 11) && (age <= 13))
        {
    Console.WriteLine("Ты тинейжер");
        }       
else if ((age >= 14) && (age <= 18))
        {
    Console.WriteLine("Ты подросток");
        }
else if ((age >= 19) && (age <= 30))
        {
    Console.WriteLine("Ты в самом расвете сил");
        }
else if ((age >= 31) && (age <= 80))
        {
    Console.WriteLine("Ты старик");
        }
else if ((age <= 81) && (age <= 125))
        {
    Console.WriteLine("Ты ветеран");
        }