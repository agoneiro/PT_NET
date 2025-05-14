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
    public void GenerateXhtmlTable(List<Employee> employees, string path)
    {
        XNamespace xhtml = "http://www.w3.org/1999/xhtml";
        
        var doc = new XDocument(
            new XDocumentType("html", "-//W3C//DTD XHTML 1.0 Strict//EN", 
                "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd", null),
            new XElement(xhtml + "html",
                new XAttribute("xmlns", xhtml.NamespaceName),
                new XElement(xhtml + "head",
                    new XElement(xhtml + "title", "Employee List"),
                    new XElement(xhtml + "meta",
                        new XAttribute("http-equiv", "Content-Type"),
                        new XAttribute("content", "application/xhtml+xml; charset=utf-8"))
                ),
                new XElement(xhtml + "body",
                    new XElement(xhtml + "table",
                        new XAttribute("border", "1"),
                        new XElement(xhtml + "thead",
                            new XElement(xhtml + "tr",
                                new XElement(xhtml + "th", "ID"),
                                new XElement(xhtml + "th", "Name"),
                                new XElement(xhtml + "th", "Age"),
                                new XElement(xhtml + "th", "Salary"),
                                new XElement(xhtml + "th", "Rating"),
                                new XElement(xhtml + "th", "Team")
                            )
                        ),
                        new XElement(xhtml + "tbody",
                            from emp in employees
                            select new XElement(xhtml + "tr",
                                new XElement(xhtml + "td", emp.Id),
                                new XElement(xhtml + "td", emp.Name),
                                new XElement(xhtml + "td", emp.Age),
                                new XElement(xhtml + "td", emp.Salary),
                                new XElement(xhtml + "td", emp.Metric.Rating),
                                new XElement(xhtml + "td", emp.Metric.Team.ToString())
                            )
                        )
                    )
                )
            )
        );

        doc.Save(path);
        Console.WriteLine($"Wygenerowano XHTML do: {path}");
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

    public string GetUniqueValuesFromXml(string path, string xpath)
    {
        string result = "";
        try
        {
            var doc = new XmlDocument();
            doc.Load(path);

            var nodes = doc.SelectNodes(xpath);
            if (nodes == null || nodes.Count == 0)
            {
                Console.WriteLine("nie znaleziono zadnych nodow XPath");
                return "nie znaleziono zadnych nodow XPath";
            }

            Console.WriteLine("znaleziono unikalne wartosci: ");
            result = "znaleziono unikalne wartosci\n";
            foreach (XmlNode node in nodes)
            {
                var name = node.SelectSingleNode("Name")?.InnerText;
                var age = node.SelectSingleNode("Age")?.InnerText;
                
                Console.WriteLine($"Employee: {name}, Age: {age}");
                result += $"Employee: {name}, Age: {age}\n";
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error XML: {ex.Message}");
        }

        return result;
    }
}
