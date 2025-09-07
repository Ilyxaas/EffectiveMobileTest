using System.Text;

namespace WebApplication2.Exstensions;

public static class StringBuilderExtensions
{
    public static int? FirstElement(this StringBuilder builder, char item, int startIndex = 0)
    {
        for(var i = startIndex; i < builder.Length; i++)
            if (builder[i] == item)
            {
                return i;
            }

        return null;
    }
}