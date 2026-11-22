// See https://aka.ms/new-console-template for more information

using System.Text;

byte[] data = Encoding.UTF8.GetBytes("GET    name");
var result = CommandParser.Parse(data);
var command =Encoding.UTF8.GetString(result.Command);
var key = Encoding.UTF8.GetString(result.Key);
var value = Encoding.UTF8.GetString(result.Value);
Console.WriteLine($"Command: {command}, Key: {key}, Value: {value}");

