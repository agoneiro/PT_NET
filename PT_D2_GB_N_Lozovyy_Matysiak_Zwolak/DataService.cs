using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Linq;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak;

public class DataService
{
    public void GenerateHtmlTable(List<Employee> employees, string path)
    {
        var doc = new XDocument(
            new XDocumentType("html", null, null, null),
            new XElement("html",
                new XElement("head",
                    new XElement("title", "Employee List")),
                new XElement("body",
                    new XElement("table", new XAttribute("border", "1"),
                        new XElement("thead",
                            new XElement("tr",
                                new XElement("th", "ID"),
                                new XElement("th", "Name"),
                                new XElement("th", "Age"),
                                new XElement("th", "Salary"),
                                new XElement("th", "Rating"),
                                new XElement("th", "Team"))),
                        new XElement("tbody",
                            from emp in employees
                            select new XElement("tr",
                                new XElement("td", emp.Id),
                                new XElement("td", emp.Name),
                                new XElement("td", emp.Age),
                                new XElement("td", emp.Salary),
                                new XElement("td", emp.Metric.Rating),
                                new XElement("td", emp.Metric.Team.ToString())
                            )
                        )
                    )
                )
            )
        );

        doc.Save(path);
        Console.WriteLine($"Wygenerowano HTML do: {path}");
    }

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

    public List<int> GetUniqueValuesFromXml(string path, string xpath)
    {
        var uniqueValues = new List<int>();
        
        try
        {
            var doc = new XmlDocument();
            doc.Load(path);

            var nodes = doc.SelectNodes(xpath);
            if (nodes == null || nodes.Count == 0)
            {
                Console.WriteLine("nie znaleziono zadnych nodow XPath");
                return uniqueValues;
            }

            foreach (XmlNode node in nodes)
            {
                if (int.TryParse(node.InnerText, out int value) && !uniqueValues.Contains(value))
                {
                    uniqueValues.Add(value);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error XML: {ex.Message}");
        }

        return uniqueValues;
    }
}
