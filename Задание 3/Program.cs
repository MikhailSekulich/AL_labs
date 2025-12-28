// Вводим ключ
Console.Write("Введите ключ продукта: ");
string? user_key = Console.ReadLine();

// Создаем наш объект рабочего, но пока что не определяем его тип (обычный, pro, expert)
// (В любом случае сможем привести к DocumentWorker, причем будут работать методы производного класса)
DocumentWorker worker;
// Проверяем ключи и если ввод от пользователя совпадет с ключом, то создаем специальную версию
if (user_key == "pro1111") {
    Console.WriteLine("Pro версия разблокирована!");
    worker = new ProDocumentWorker();
} else if (user_key == "expert1111") {
    Console.WriteLine("Expert версия разблокирована!");
    worker = new ExpertDocumentWorker();
} else {
    worker = new DocumentWorker();
    Console.WriteLine("Недействительный ключ!");
}
// Печатаем все наши выводы (в зависимости от разблокированной версии, вывод будет разным)
worker.OpenDocument();
worker.EditDocument();
worker.SaveDocument();

// Собственно базовый класс
class DocumentWorker {
    // Три метода, которые печатают на экран. Опять же, обязателен virtual
    public virtual void OpenDocument() {
        Console.WriteLine("Документ открыт");
    }
    public virtual void EditDocument() {
        Console.WriteLine("Редактирование документа доступно в версии Pro");
    }
    public virtual void SaveDocument() {
        Console.WriteLine("Сохранение документа доступно в версии Pro");
    }
}
// Производный класс от DocumentWorker
class ProDocumentWorker : DocumentWorker {
    // OpenDocument переопределять не надо, поэтому он тут не прописан
    public override void EditDocument() { Console.WriteLine("Документ отредактирован"); }
    public override void SaveDocument() { Console.WriteLine("Документ сохранен в старом формате, сохранение в остальных форматах доступно в версии Expert"); }
}
// Производный класс от ProDocumentWorker, не от базового класса!
class ExpertDocumentWorker : ProDocumentWorker {
    // Ну и переопределение для SaveDocument, остальное работает как в pro-версии
    public override void SaveDocument() {
        Console.WriteLine("Документ сохранен в новом формате");
    }
}
