namespace dotnet_tips_tricks;
internal class StringIntern
{
    public static void Demo()
    {
        string a_very_long_string = "0123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789";
        string same_string_in_intern_pool = "0123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789";
        string another_long_string = "";

        for (int i = 0; i < 10; i++)
            another_long_string += "ABCDEFGH";

        string[] strings = [ a_very_long_string, same_string_in_intern_pool, 
            another_long_string, "value", "part1" + "_" + "part2", string.Empty ];


        string.Intern(another_long_string);

        foreach (var value in strings)
        {
            if (value == null) continue;

            bool interned = string.IsInterned(value) != null;
            if (interned)
                Console.WriteLine("'{0}' is in the string intern pool.",
                                  value);
            else
                Console.WriteLine("'{0}' is not in the string intern pool.",
                                  value);
        }
    }
}
