namespace dotnet_tips_tricks;
internal class PatternMatching
{
    public static string? GetName(Person? person)
    {
        // Using pattern matching to check if person is null
        ////return person switch
        ////{
        ////    null => null,
        ////    _ => person.Name
        ////};

        return person switch
        {
            null => null,
            _ => person.Name,
        };
    }

    public static string? GetName(object? obj)
    {
        // Using pattern matching to check if obj is a Person
        //if (obj is Person person)
        //{
        //    return person.Name;
        //}

        if (obj is Person person)
        {
            return person.Name;
        }

        return null;
    }
}
