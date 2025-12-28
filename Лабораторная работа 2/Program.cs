// Создаем 4 учеников
Pupil first_pupil = new Pupil();            // Просто ученика
Pupil second_pupil = new ExcellentPupil();  // Умного
GoodPupil third_pupil = new GoodPupil();    // Обычного
BadPupil fourth_pupil = new BadPupil();     // Не очень умного

// Собираем из 4 учеников класс
ClassRoom my_class = new ClassRoom(first_pupil, second_pupil, third_pupil, fourth_pupil);
// Печатаем данные об учениках
my_class.CheckClass();

// Собираем еще один класс из двух учеников
ClassRoom my_second_class = new ClassRoom(first_pupil, second_pupil);
// И снова печатаем
my_second_class.CheckClass();


// Класс для класса (найс каламбур😎)
class ClassRoom {
    // Массив учеников (хранится внутри класса приватно)
    Pupil[] Pupils;

    // Конструктор класса (благодаря params можно передавать массив любой длины или сколько угодно учеников через запятую)
    public ClassRoom(params Pupil[] Pupils) {
        this.Pupils = Pupils;
    }

    // Печатаем класс
    public void CheckClass() {
        Console.WriteLine("\nThis is my class:\n"); // Чисто заголовок
        for (int i = 0; i < Pupils.Length; i++) {   // Проход по всем ученикам
            Pupils[i].Study();                      // Распечатка
        }
    }
}

// Класс просто ученика, без особых примет. От него будем наследоваться
class Pupil {
    // Для того, чтобы работала переопределение методов, обязательно прописываем virtual
    // То есть делаем динамический полиморфизм
    public virtual void Study() {
        Console.WriteLine("I'm just a Pupil. I just Study!"); // Приветствие
        // Распечатка всех данных об ученике
        Read();
        Write();
        Relax();
        Console.WriteLine();
    }
    // Три метода, которые чисто для печати - опять же, определены с virtual
    public virtual void Read() {
        Console.WriteLine("\tReading - OK");
    }
    public virtual void Write() {
        Console.WriteLine("\tWriting - OK");
    }
    public virtual void Relax() {
        Console.WriteLine("\tRelaxing - Sometimes");
    }
}

// Производные классы от Pupil (здесь уже хорошие, обычные и плохие ученики)
class ExcellentPupil :  Pupil {
    // Чтобы работала переопределение методов, в производном классе определяем их с ключевым словом override
    public override void Study() {
        Console.WriteLine("I'm an Excellent Pupil. I Study very well!");
        Read();
        Write();
        Relax();
        Console.WriteLine();
    }
    public override void Read() {
        Console.WriteLine("\tReading - Excellent!");
    }
    public override void Write() {
        Console.WriteLine("\tWriting - Excellent!");
    }
    public override void Relax() {
        Console.WriteLine("\tRelaxing - Never");
    }
}
// И тд по аналогии
class GoodPupil : Pupil {
    public override void Study() {
        Console.WriteLine("I'm a Good Pupil. I Study well!");
        Read();
        Write();
        Relax();
        Console.WriteLine();
    }
    public override void Read() {
        Console.WriteLine("\tReading - Good");
    }
    public override void Write() {
        Console.WriteLine("\tWriting - Good");
    }
    public override void Relax() {
        Console.WriteLine("\tRelaxing - In the evening");
    }
}
class BadPupil : Pupil {
    public override void Study() {
        Console.WriteLine("I'm a Bad Pupil. I don't Study at all!");
        Read();
        Write();
        Relax();
        Console.WriteLine();
    }
    public override void Read() {
        Console.WriteLine("\tReading - Bad");
    }
    public override void Write() {
        Console.WriteLine("\tWriting - Bad");
    }
    public override void Relax() {
        Console.WriteLine("\tRelaxing - All the time");
    }
}
