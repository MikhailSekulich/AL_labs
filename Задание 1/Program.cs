// Библиотеки
using Animals;
using System.Xml.Serialization;

// Создаем корову
Animal my_cow = new Cow("Russia", "Burenka");

// Создаем сериализатор
XmlSerializer xml_serializer = new XmlSerializer(typeof(Cow));

// Открываем файл .xml, если файла не существует - создаем ешго
using (FileStream fs = new FileStream("C:\\Users\\User\\Documents\\МГТУ им Баумана\\семестр 3\\алгоритмические языки\\Лабораторная работа 8\\animal.xml", FileMode.OpenOrCreate))
{
    // Сериализуем нашу корову в файл
    xml_serializer.Serialize(fs, my_cow);
}