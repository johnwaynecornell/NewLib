// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Lightning
{
    public static class SerializeJsonMulti
    {
        public static void Serialize(object obj, StreamWriter stream)
        {
            if (obj == null)
            {
                stream.WriteLine("#nullptr#");
                stream.WriteLine("0");
                return;
            }

            Type type = obj.GetType();
            stream.WriteLine(type.AssemblyQualifiedName);

            string json = JsonSerializer.Serialize(obj);
            stream.WriteLine(json.Length);
            stream.WriteLine(json);
        }

        public static object? Deserialize(StreamReader stream)
        {
            string? typeString = stream.ReadLine();
            string? lengthString = stream.ReadLine();

            if (typeString == "#nullptr#") return null;
            if (typeString == null || lengthString == null) throw new EndOfStreamException();

            if (!int.TryParse(lengthString, out int length))
            {
                throw new InvalidOperationException("Failed to parse the length of the JSON string.");
            }

            Type? type = Type.GetType(typeString);
            if (type == null)
            {
                throw new InvalidOperationException($"Type {typeString} could not be found.");
            }

            char[] buffer = new char[length];
            int read = stream.ReadBlock(buffer, 0, length);
            if (read != length)
            {
                throw new EndOfStreamException("Unexpected end of stream encountered while reading JSON string.");
            }

            string json = new string(buffer);
            object? obj = JsonSerializer.Deserialize(json, type);
            
            if (stream.ReadLine() != "")
            {
                //throw new InvalidOperationException("Stream corruption detected: additional data found after JSON block.");
            }

            return obj;
        }
    }
}