using System.Text;

namespace CrystalImageLab;

internal static class SemanticJsonFile
{
    internal const int MaximumBytes=4*1024*1024;
    private static readonly UTF8Encoding Utf8=new(false,true);
    internal static string Read(string path)
    {
        using var input=File.OpenRead(path);
        if(input.Length>MaximumBytes)throw new IOException("JSON exceeds the 4 MiB limit.");
        using var buffer=new MemoryStream();
        var block=new byte[8192];int count;
        while((count=input.Read(block))>0)
        {
            if(buffer.Length+count>MaximumBytes)throw new IOException("JSON exceeds the 4 MiB limit.");
            buffer.Write(block,0,count);
        }
        var bytes=buffer.ToArray();
        return Utf8.GetString(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?bytes.AsSpan(3):bytes);
    }

    internal static void Save(string path,string json)
    {
        var bytes=Utf8.GetBytes(json);
        if(bytes.Length>MaximumBytes)throw new IOException("JSON exceeds the 4 MiB limit.");
        var destination=Path.GetFullPath(path);
        string temporary=Path.Combine(Path.GetDirectoryName(destination)!, ".newage-"+Guid.NewGuid().ToString("N")+".tmp");
        bool created=false;
        try
        {
            using(var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {created=true;stream.Write(bytes);stream.Flush(true);}
            File.Move(temporary,destination,overwrite:false);
        }
        finally
        {
            // A failed move must not delete or truncate the destination.
            if(created&&File.Exists(temporary))File.Delete(temporary);
        }
    }
}
