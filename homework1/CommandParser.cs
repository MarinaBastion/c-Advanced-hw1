using System;
public static class CommandParser
{

    public static ResultStruct Parse(ReadOnlySpan<byte> data)
    {
        ReadOnlySpan<byte> span = data.TrimEnd((byte)'\r').TrimEnd((byte)'\n').Trim((byte)' ');
        ReadOnlySpan<byte> key = null;
        ReadOnlySpan<byte> command  = null;
        ReadOnlySpan<byte> value = null;

        int index1 = span.IndexOf((byte)' ');  
        if (!(index1 == -1))
        {
            command = span.Slice(0, index1); 
            ReadOnlySpan<byte> rest = span.Slice(index1+1).TrimStart((byte)' ');
            int index2 = rest.IndexOf((byte)' '); 
            if (!(index2 == -1))
            {
                key = rest.Slice(0, index2); 
                value = rest.Slice(index2+1).TrimStart((byte)' ');
            }
            else
            {
                key = span.Slice(index1).Trim((byte)' ');
                value =  ReadOnlySpan<byte>.Empty;               
            }
        }
        else
        {
            return default;
        }
        if (command.IsEmpty || key.IsEmpty)
        {
            return default;
        }

        return new ResultStruct{ Command = command,Key =  key, Value = value};
    }
}

public ref struct ResultStruct
{
    public ReadOnlySpan<byte> Command { get; init; }
    public ReadOnlySpan<byte> Key { get; init; }
    public ReadOnlySpan<byte> Value { get; init; }
}
