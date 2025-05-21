using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    public class SortableCollection<T> : ObservableCollection<T>
    {
        public void SortBy<K>(string propertyName) where K : IComparable
        {
            PropertyInfo? property = typeof(T).GetProperty(propertyName);
            if (property == null)
                throw new ArgumentException($"Brak właściwości {propertyName} w {typeof(T).Name}");

            if (property.PropertyType.GetInterface(nameof(IComparable)) == null)
                throw new ArgumentException($"Właściwość {propertyName} nie implementuje IComparable");

            List<T> sorted = this.OrderBy(item =>
            {
                object? value = property.GetValue(item);
                return value == null ? default : (K)value;
            }).ToList();

            this.Clear();
            foreach (var item in sorted)
                this.Add(item);
        }

        // Wyszukiwanie elementu po własności typu string lub int
        public T? FindBy(string propertyName, object value)
        {
            if (value is not string && value is not int)
                throw new ArgumentException("Wartość musi być typu string lub int");

            PropertyInfo? property = typeof(T).GetProperty(propertyName);
            if (property == null)
                throw new ArgumentException($"Brak właściwości {propertyName} w {typeof(T).Name}");

            if (property.PropertyType != typeof(string) && property.PropertyType != typeof(int))
                throw new ArgumentException($"Właściwość {propertyName} nie jest typu string ani int");

            foreach (var item in this)
            {
                object? propValue = property.GetValue(item);
                if (propValue != null && propValue.Equals(value))
                    return item;
            }

            return default;
        }
    }

}
