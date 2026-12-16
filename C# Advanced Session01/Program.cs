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

class Container<T>
{
    private T item;

    public void Add(T value)
    {
        item = value;
    }

    public T Get()
    {
        return item;
    }
}

class Program
{
    static void Main()
    {
        Container<int> numberContainer = new Container<int>();

        numberContainer.Add(100);

        Console.WriteLine(numberContainer.Get());

        Container<string> nameContainer = new Container<string>();

        nameContainer.Add("Ahmed");

        Console.WriteLine(nameContainer.Get());
    }
}


#endregion