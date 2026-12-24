# Solution Assi 5

An examination system: questions at three levels and of three types, exams assembled from them, with the notes on access modifiers.

- Stack: C# on .NET 11, console (`net11.0`)
- Run: `dotnet run --project "Solution Assi 5/Solution Assi 5.csproj"`
- Test: `dotnet test tests/SolutionAssi5.Tests/SolutionAssi5.Tests.csproj` - the tests start the built program, type into it and assert on what it printed

The notes below are the original Arabic write-up for the assignment.

---

Search Task
Access Modifiers 

protected internal

بيسمح بالوصول للمتغير من نفس الـ Assembly، أو من كلاس وارث حتى لو في Assembly تاني.


protected internal int number = 10;

class Parent
{
    protected internal int number = 10;
}

class Child : Parent
{
    public void Show()
    {
        Console.WriteLine(number);
    }
}


private protected

بيسمح بالوصول من كلاس وارث،  بشرط يكون في نفس الـ Assembly.

private protected int number = 20;

class Parent
{
    private protected int number = 20;
}

class Child : Parent
{
    public void Show()
    {
        Console.WriteLine(number);
    }
}
