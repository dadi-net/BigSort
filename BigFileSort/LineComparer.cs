namespace BigFileSort;

internal class LineComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        int separatorPosition = x.IndexOf('.');
        int number1 = int.Parse(x.AsSpan(0, separatorPosition));
        var text1 = x.AsSpan(separatorPosition + 2);

        separatorPosition = y.IndexOf('.');
        int number2 = int.Parse(y.AsSpan(0, separatorPosition));
        var text2 = y.AsSpan(separatorPosition + 2);

        var compareResult = text1.CompareTo(text2, StringComparison.Ordinal);
        if (compareResult == 0)
            return number1.CompareTo(number2);

        return compareResult;
    }
}
