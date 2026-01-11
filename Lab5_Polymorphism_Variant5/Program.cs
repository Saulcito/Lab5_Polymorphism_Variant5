using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_Polymorphism_Variant5
{
    abstract class Writer
    {
        public abstract void Write(string data);
    }

    class TextWriter : Writer
    {
        public override void Write(string data)
        {
            Console.WriteLine($"[TextWriter] Writing text data: {data}");
        }
    }

    class BinaryWriter : Writer
    {
        public override void Write(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            Console.WriteLine("[BinaryWriter] Writing binary data (bytes): " + BitConverter.ToString(bytes));
        }
    }

    // TASK 2
    class ObjectContainer
    {
        private object[] items = new object[10];
        private int count = 0;

        public void Add(object obj)
        {
            if (count < items.Length)
            {
                items[count] = obj;
                count++;
            }
            else
            {
                Console.WriteLine("Container is full");
            }
        }

        public void PrintAll()
        {
            Console.WriteLine("\nObjects in container:");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1}. Type: {items[i].GetType().Name}, Value: {items[i]}");
            }
        }
    }

    // TASK 3
    class ListProcessor
    {
        // Lista de enteros
        public void ProcessList(List<int> list)
        {
            Console.WriteLine("\n=== ProcessList: List<int> ===");

            if (list == null || list.Count == 0)
            {
                Console.WriteLine("Lista vacía");
                return;
            }

            int sum = 0;
            int min = list[0];
            int max = list[0];

            foreach (int x in list)
            {
                sum += x;
                if (x < min) min = x;
                if (x > max) max = x;
            }

            double avg = (double)sum / list.Count;

            Console.WriteLine("Elementos: " + string.Join(", ", list));
            Console.WriteLine($"Suma: {sum}");
            Console.WriteLine($"Mínimo: {min}");
            Console.WriteLine($"Máximo: {max}");
            Console.WriteLine($"Promedio: {avg:F2}");
        }

        //Sobrecarga para double
        public void ProcessList(List<double> list)
        {
            Console.WriteLine("\n=== ProcessList: List<double> ===");

            if (list == null || list.Count == 0)
            {
                Console.WriteLine("Lista vacía");
                return;
            }

            double sum = 0;
            double min = list[0];
            double max = list[0];

            foreach (double x in list)
            {
                sum += x;
                if (x < min) min = x;
                if (x > max) max = x;
            }

            double avg = sum / list.Count;

            Console.WriteLine("Elementos: " + string.Join(", ", list));
            Console.WriteLine($"Suma: {sum:F2}");
            Console.WriteLine($"Mínimo: {min:F2}");
            Console.WriteLine($"Máximo: {max:F2}");
            Console.WriteLine($"Promedio: {avg:F2}");
        }
    }

    // TASK 4
    class ObjectComparator
    {
        // Comparar int
        public int CompareObjects(int a, int b)
        {
            return a.CompareTo(b);
        }

        //Comparar double
        public int CompareObjects(double a, double b)
        {
            return a.CompareTo(b);
        }

        //Comparar string (alfabético, sin importar mayúsculas)
        public int CompareObjects(string a, string b)
        {
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine();
            Console.WriteLine(" TASK 1");
            Console.OutputEncoding = Encoding.UTF8;

            Writer[] writers = { new TextWriter(), new BinaryWriter() };

            foreach (Writer w in writers)
            {
                w.Write("Hola mundo");
            }

            // --- TASK 2 ---
            Console.WriteLine();
            Console.WriteLine(" TASK 2");
            ObjectContainer container = new ObjectContainer();

            container.Add("Cadena de texto");
            container.Add(123); 
            container.Add(45.67); 
            container.Add(new TextWriter()); 
            container.Add(new BinaryWriter()); 

            container.PrintAll();

            // --- TASK 3 ---
            Console.WriteLine();
            Console.WriteLine(" TASK 3");
            ListProcessor processor = new ListProcessor();
            
            List<int> intList = new List<int> { 1, 2, 3, 4, 5 };
            processor.ProcessList(intList);

            List<double> doubleList = new List<double> { 2.5, 3.7, 1.2, 9.8, 4.3 };
            processor.ProcessList(doubleList);

            // --- TASK 4 --- 
            Console.WriteLine();
            Console.WriteLine("TASK 4");
            ObjectComparator comparator = new ObjectComparator();

            int intResult = comparator.CompareObjects(10, 20);
            Console.WriteLine($"Comparar int: 10 vs 20 = {intResult}");

            int doubleResult = comparator.CompareObjects(15.5, 7.8);
            Console.WriteLine($"Comparar double: 15.5 vs 7.8 = {doubleResult}");

            int stringResult = comparator.CompareObjects("manzana", "Manzana");
            Console.WriteLine($"Comparar string: \"manzana\" vs \"Manzana\" = {stringResult}");

            int stringResult2 = comparator.CompareObjects("banana", "manzana");
            Console.WriteLine($"Comparar string: \"banana\" vs \"manzana\" = {stringResult2}");
        }
    }
}