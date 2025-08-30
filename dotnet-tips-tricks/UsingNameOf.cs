namespace dotnet_tips_tricks;
internal class UsingNameOf
{
    public static int GetStringLength(string str) {
        if (str == null) {
            throw new ArgumentNullException(nameof(str), "String cannot be null");
        }

        return str.Length;
    }
}
