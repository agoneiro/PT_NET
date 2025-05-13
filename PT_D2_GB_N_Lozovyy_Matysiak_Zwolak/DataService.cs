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
        int counter = 0;
        
        foreach (Employee emp in employees)
        {
            emp.Id = (int)(timestamp + counter++);
            RegenerateIdsRecursively(emp, ref counter, timestamp);
        }

        Console.WriteLine($"wczytano z: {path}");
        return employees;
    }
    
    private void RegenerateIdsRecursively(Employee emp, ref int counter, long baseTimestamp)
    {
        foreach (var sub in emp.Subordinates)
        {
            sub.Id = (int)(baseTimestamp + counter++);
            RegenerateIdsRecursively(sub, ref counter, baseTimestamp);
        }
    }
}