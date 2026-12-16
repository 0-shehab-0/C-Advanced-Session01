#region Qusition 1
//What is a generic class? Why use generics?

//A Generic Class is a class that can work with different data types without writing a separate class for each type

//1. Code Reusability
//2.Type Safety 
//3. Less Code
//4. Performance

#endregion

#region Qusition 2
// Write a generic class Container<T> with Add and Get methods

//class Container<T>
//{
//    private T item;

//    public void Add(T value)
//    {
//        item = value;
//    }

//    public T Get()
//    {
//        return item;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Container<int> numberContainer = new Container<int>();

//        numberContainer.Add(100);

//        Console.WriteLine(numberContainer.Get());

//        Container<string> nameContainer = new Container<string>();

//        nameContainer.Add("Ahmed");

//        Console.WriteLine(nameContainer.Get());
//    }
//}


#endregion

#region Qusition 3 
//What are multiple type parameters? Write Pair<TKey, 
//TValue >.

//Multiple Type Parameters mean that a generic class or method can accept more than one data type

//class Pair<TKey, TValue>
//{
//    public TKey Key { get; set; }
//    public TValue Value { get; set; }

//    public Pair(TKey key, TValue value)
//    {
//        Key = key;
//        Value = value;
//    }

//    public void Display()
//    {
//        Console.WriteLine("Key: " + Key);
//        Console.WriteLine("Value: " + Value);
//    }
//}



#endregion

#region Qusition 4
//What is a generic method? Write Swap<T> method.

//A Generic Method is a method that can work with different data types

//class Swap<T>( T a, T b)
//{
//    T temp = a;
//    T a =  b;
//    T b = temp;
//}



#endregion

#region Qusition 5
// Write a generic method FindMax<T> that finds maximum value

//class Program
//{
//    static T FindMax<T>(T a, T b) where T : IComparable<T>
//    {
//        if (a.CompareTo(b) > 0)
//            return a;
//        else
//            return b;
//    }

//}    

#endregion

#region Qusition 6
// What is a generic interface? Write IRepository<T>.  
//A Generic Interface is an interface that uses a type parameter such as T to work with different data types

//interface IRepository<T>
//{
//    void Add(T item);

//    T GetById(int id);

//    void Delete(int id);
//}




#endregion

#region Qusition 7
// What is the 'struct' constraint? Write an example.

//The struct constraint means that a generic type parameter must be a value type.

//class Container<T> where T : struct
//{
//    public T Value { get; set; }

//    public Container(T value)
//    {
//        Value = value;
//    }
//}

#endregion

#region Qusition 8
//What is the 'class' constraint? Write an example.

//The class constraint means that a generic type parameter must be a reference type


//class Container<T> where T : class
//{
//    public T Value { get; set; }

//    public Container(T value)
//    {
//        Value = value;
//    }
//}

#endregion

#region Qusition 9
//What is the 'new()' constraint? Write an example

//The new() constraint ensures that a generic type has a public parameterless constructor

//class Container<T> where T : new()
//{
//    public T Create()
//    {
//        return new T();
//    }
//}

//class Student
//{
//    public Student()
//    {
//        Console.WriteLine("Student Created");
//    }
//}



#endregion

#region Qusition 10
//What is the interface constraint? Write an example

//An Interface Constraint restricts a generic type parameter to types that implement a specific interface.

//interface IPrintable
//{
//    void Print();
//}

//class Student : IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Hello Student");
//    }
//}

//class Container<T> where T : IPrintable
//{
//    public void Display(T item)
//    {
//        item.Print();
//    }
//}

#endregion

#region Qusition 11
//What is the base class constraint? Write an example.
//A Base Class Constraint restricts a generic type parameter to a specific base class or any class that inherits from it.


//class Animal
//{
//    public void Eat()
//    {
//        Console.WriteLine("Animal is eating");
//    }
//}

//class Dog : Animal
//{
//}

//class Container<T> where T : Animal
//{
//    public void Display(T item)
//    {
//        item.Eat();
//    }
//}




#endregion

#region Quistion 12
//How do you apply multiple constraints? Write an example.

//Multiple Constraints allow us to apply more than one restriction to a generic type parameter using the where keyword

//interface IPrintable
//{
//    void Print();
//}

//class Student : IPrintable
//{
//    public Student()
//    {
//    }

//    public void Print()
//    {
//        Console.WriteLine("Student Printed");
//    }
//}

//class Container<T> where T : class, IPrintable, new()
//{
//    public T Create()
//    {
//        T item = new T();

//        item.Print();

//        return item;
//    }
//}


#endregion

#region Quistion 13
// What does the 'default' keyword do in generics?

//The default keyword returns the default value of a specific data type. It is useful in Generics because we don't always know the type of T




#endregion

#region Quistion 14
//Write a SafeList<T> that returns default when the index is 
//invalid.

//class SafeList<T>
//{
//    private List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public T Get(int index)
//    {
//        if (index >= 0 && index < items.Count)
//        {
//            return items[index];
//        }

//        return default(T);
//    }
//}

#endregion

#region Quistion 15
// What is covariance? Explain the 'out' keyword.

//Covariance allows us to use a more derived type child class instead of a less derived type parent class when assigning generic interface or delegate references
#endregion

#region Quistion 16
//Q16: What is contravariance? Explain the 'in' keyword

//Contravariance allows us to use a less derived type parent class instead of a more derived type child class when assigning generic interface or delegate references.
#endregion

#region Quistion 17
//What is the difference between covariance and 
//contravariance ?

//Covariance and Contravariance are features in C# Generics that allow conversions between generic types based on inheritance
#endregion

#region Quistion 18
//How do static members work in generic types?

//Static members in generic classes belong to the specific constructed type. Each different generic type has its own separate copy of static members
#endregion

#region Quistion 19
//How can you inherit from a generic class?

//A class can inherit from a generic class by specifying the generic type argument or by passing its own type parameter to the base class.

#endregion

#region Quistion 20
//Complete Exercise - Create a generic Cache<TKey, 
//TValue > with Add, Get, Remove, Contains, and expiration support. 

class Cache<TKey, TValue>
{
    private Dictionary<TKey, (TValue Value, DateTime Expiration)> items
        = new Dictionary<TKey, (TValue, DateTime)>();
  
    public void Add(TKey key, TValue value, int seconds)
    {
        DateTime expiration = DateTime.Now.AddSeconds(seconds);

        items[key] = (value, expiration);
    }
    public TValue Get(TKey key)
    {
        if (Contains(key))
        {
            return items[key].Value;
        }

        return default(TValue);
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.Now >= items[key].Expiration)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}



#endregion