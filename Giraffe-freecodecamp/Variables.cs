using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe_freecodecamp
{
    internal class Variables
    {
        public void Show() {
            Console.WriteLine("Variables");

            String characterName = "Dwi";
            int characterAge;
            characterAge = 23;

            Console.WriteLine("There one was a man named " + characterName + ".");
            Console.WriteLine("He was " + characterAge + " years old.");
            characterAge = 30;
            Console.WriteLine($"He really liked the name {characterName}.");
            Console.WriteLine($"But didn't like being {characterAge}.");
        }
    }
}
