Console.WriteLine(">>> КИНОТЕАТР «КИНОМАКС», ТРК «ВОЛГАМОЛЛ» <<<");
Console.WriteLine("г. Волжский, ул. Александрова, 18А");

Console.Write("Как вас зовут? ");
string name = Console.ReadLine();

string movie = "";

while (movie == "")
{
    Console.WriteLine("Выберите фильм:");
    Console.WriteLine("1. Чебурашка");
    Console.WriteLine("2. Человек-паук: Новый день");
    Console.WriteLine("3. Холоп 2");
    Console.Write("Ваш выбор (1-3): ");
    string film = Console.ReadLine();

    switch (film)
    {
        case "1":
            movie = "Чебурашка";
            break;
        case "2":
            movie = "Человек-паук: Новый день";
            break;
        case "3":
            movie = "Холоп 2";
            break;
    }

    if (movie == "")
    {
        Console.WriteLine("Такого фильма нет, попробуйте ещё раз.");
    }
}

string hall = "";
int price = 0;

while (price == 0)
{
    Console.WriteLine("Выберите зал:");
    Console.WriteLine("1. 2D (350 руб.)");
    Console.WriteLine("2. 3D (450 руб.)");
    Console.WriteLine("3. IMAX (550 руб.)");
    Console.Write("Ваш выбор (1-3): ");
    string number = Console.ReadLine();

    switch (number)
    {
        case "1":
            hall = "2D";
            price = 350;
            break;
        case "2":
            hall = "3D";
            price = 450;
            break;
        case "3":
            hall = "IMAX";
            price = 550;
            break;
    }

    if (price == 0)
    {
        Console.WriteLine("Такого зала нет, попробуйте ещё раз.");
    }
}

int tickets = 0;

while (tickets == 0)
{
    Console.Write("Сколько билетов? (от 1 до 10): ");
    string input = Console.ReadLine();
    tickets = int.Parse(input);

    if (tickets >= 1 && tickets <= 10)
    {
        break;
    }

    Console.WriteLine("Нужно целое число от 1 до 10. Попробуйте ещё раз.");
    tickets = 0;
}

int total = price * tickets;

Console.WriteLine();
Console.WriteLine(">>> ВАШ ЗАКАЗ <<<");
Console.WriteLine($"Клиент: {name}");
Console.WriteLine($"Фильm: {movie}");
Console.WriteLine($"Зал: {hall}");
Console.WriteLine($"Билетов: {tickets}");
Console.WriteLine($"Сумма к оплате: {total} руб.");

string answer = "";
while (answer != "Да" && answer != "Нет")
{
    Console.Write("Покупаем билеты? (Да/Нет): ");
    answer = Console.ReadLine();

    if (answer != "Да" && answer != "Нет")
    {
        Console.WriteLine("Напишите Да или Нет.");
    }
}

if (answer == "Да")
{
    Console.WriteLine("Билеты куплены. Хорошего просмотра!");
}
else
{
    Console.WriteLine("Заказ отменён. Всего доброго!");
}
