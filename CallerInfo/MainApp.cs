using System;
using System.Runtime.CompilerServices;

namespace CallerInfo
{
    public static class Trace
    {
        public static void WriteLine(string message,
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0,
            [CallerMemberName] string member = "")
        {
            Console.WriteLine($"경로: {file}\n라인: {line}\n메소드명: {member}\n내용: {message}");
        }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
            Trace.WriteLine("!!!");
        }
    }
}
