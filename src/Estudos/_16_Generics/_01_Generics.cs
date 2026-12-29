using System;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
namespace GenericsLesson;

public class GenericsApp
{
    public static void Main(string[] args)
    {
        // Using Object --> 
        var intCollection = new MyCollection(3);

        intCollection.add(0);
        intCollection.add(1);
        intCollection.add(2);

        Console.WriteLine(intCollection.Get(0));
        Console.WriteLine(intCollection.Get(1));
        Console.WriteLine(intCollection.Get(2));

        int c1 = (int) intCollection.Get(0);
        int c2 = (int) intCollection.Get(1);
        int c3 = (int) intCollection.Get(2);

        // Using Generics -->
        var intGenerics = new Collection<int>(3);

        intGenerics.add(0);
        intGenerics.add(1);
        intGenerics.add(2);

        Console.WriteLine(intGenerics.GetValue(0));
        Console.WriteLine(intGenerics.GetValue(1));
        Console.WriteLine(intGenerics.GetValue(2));

        int g1 = intGenerics.GetValue(0);
        int g2 = intGenerics.GetValue(1);
        int g3 = intGenerics.GetValue(2);

        // Using class in Generics

        var students = new Collection<Student>(3);

        students.add(new Student(1, "Thiago"));
        students.add(new Student(2, "Luis"));
        students.add(new Student(3, "Bruno"));

        Console.WriteLine(students.GetValue(0));
        Console.WriteLine(students.GetValue(1));
        Console.WriteLine(students.GetValue(2));
    }
}

public class MyCollection
{
    private object[] Data;
    private int index;

    public MyCollection(int length)
    {
        Data = new object[length];
        index = 0;
    }

    public void add (int value)
    {
        Data[index++] = value;
    }

    public object Get(int index)
    {
        return Data[index];
    }
}

public class Collection<T>
{
    private T[] Data;
    private int index; 

    public Collection(int length)
    {
        Data = new T[length];
        index = 0;
    }

    public void add(T value)
    {
        Data[index++] = value;
    }

    public T GetValue(int index)
    {
        return Data[index];
    }

    public override string ToString()
    {
        return $"{Data[index]}";
    }
}

public class Student
{
    private int Id;
    private string Name;

    public Student(int id, String name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"Id: {Id} - Name: {Name}";
    }
}