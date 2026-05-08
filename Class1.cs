using System;

public interface IName
{
    string GetName();
}


public class Person : IName
{
    public string GetName() 
    {
       return "Person"; 
    }
}

public class Student : IName
{
    public string GetName()
    {
        return "Student";
    }
}

/*public class Teacher
{
    public string GetName()
    {
        return "";
    }
}*/
public class Caller
{
    public void Callname(IName a)
    {
        Console.WriteLine(a);
    }
}