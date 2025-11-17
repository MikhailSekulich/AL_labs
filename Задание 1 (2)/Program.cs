// Библиотеки
using Animals;
using System.Xml.Serialization;

// Создаем сериализатор
XmlSerializer xml_serializer = new XmlSerializer(typeof(Cow));

// Открываем файл .xml
using (FileStream fs = new FileStream("C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 8\\animal.xml", FileMode.Open))
{
    // Пытаемся достать корову из файла
    Cow? my_cow_from_xml = xml_serializer.Deserialize(fs) as Cow;
    // Если не получилось собрать корову из файла - выходим из программы
    if (my_cow_from_xml is null) return;
    // Корова мычит и выдает данные о себе
    my_cow_from_xml.SayHello();
    Console.WriteLine($"Name: {my_cow_from_xml.Name}\nCountry: {my_cow_from_xml.Country}");
}