using System;
using System.IO;

namespace ReadingAndWritingFiles
{
	class program
	{		static void Main(string[] args)
		{
			File.WriteAllText(@"F:\Work\Personal\Programming\BasicFoundation\ReadingAndWritingFiles\data.txt", "My name is Hasan");
			string content = File.ReadAllText(@"F:\Work\Personal\Programming\BasicFoundation\ReadingAndWritingFiles\data.txt");
			Console.WriteLine(content);
        }	
    }
}