namespace dotnet_tips_tricks;
internal class MyClass
{
    public static string? GetName(Person? person)
    {
        // Using the null-conditional operator to safely access the Name property
        // return person?.Name;

        // return person is null ? null : person.Name;

        if (person == null) {
            return null;
        }
        else {
            return person.Name;
        }
    }

    public static string? GetName(int index, Person[] people) { 
       // Using the null-conditional operator to safely access the Name property
        return people?[index]?.Name;
    }

    public static Person? GetPerson(int index, Person[] people)
    {
        // Using the null-coalescing operator to return a new Person if the index is out of bounds
        // return people?[index];

        // return people is null ? null : people[index];

        if (people == null) {
            return null;
        }
        else {
            return people[index];
        }
    }
}
