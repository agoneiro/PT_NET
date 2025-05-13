using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.IO;
    
namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak;

public class DataService
{
    public void SerializeToXml(List<Employee> employees, string path)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Employee>));
        using (FileStream fileStream = new FileStream(path, FileMode.Create))
        {
            serializer.Serialize(fileStream, employees);
        }
        
        Console.WriteLine($"zapisano do: {path}");
    }

    public List<Employee> DeserializeFromXml(string path)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Employee>));
        List<Employee> employees;

        using (FileStream fileStream = new FileStream(path, FileMode.Open))
        {
            employees = (List<Employee>)serializer.Deserialize(fileStream);
        }

        long timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
        foreach (Employee emp in employees)
        {
            emp.Id = (int)timestamp;
            timestamp++;
        }

        Console.WriteLine($"wczytano z: {path}");
        return employees;
    }
}