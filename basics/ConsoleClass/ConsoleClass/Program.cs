using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome");
        Console.WriteLine("to");
        Console.WriteLine("c# programming");
        Console.WriteLine("-------------------");

        Console.ReadKey();

        Console.Write("Welcome ");
        Console.Write("to ");
        Console.WriteLine("c# programming");
        Console.WriteLine("-------------------");

        Console.ReadKey();

        Console.Clear();

        Console.WriteLine("-------------------");
        Console.WriteLine("Thank You!");
        Console.WriteLine("-------------------");

    }
}



/*
    what is console class?

    --> the "Console" is a class in "System" namespace, which provided a set of properties
        and methods to perform I/O operations in Console applications.(Command-Prompt Applications).
    
    --> It is a Static class. So all the member of "Console" class are accessible without
        creting any objrct for the "console" class.

    --> The "Console" class is part of BCL (Base Class Liberary).

    void Write(value)
    
    -> recived the value as arguments but dosen't return any value. 
    -> the void keyword indicates that the method does not return a value.

    void WriteLine(value)

    -> recived the value as arguments but dosen't return any value.
    -> the void keyword indicates that the method does not return a value.
    -> After writing the value, it moves the cursor to the next line.

    void ReadKey()
    
    -> it is used to read a single key from the console input.
    -> it waits until a key is pressed and then returns information about the pressed key.
    
    string ReadLine()
    
    -> it is used to read a line of text from the console input.(user input)
    -> it waits until the user presses the Enter key and then returns the entered text as a string.
    -> this method is commonly used to capture user input in console applications.
    -> it does not take any arguments.
    -> even numbers(digits) are treated as string.

    void Clear()

    -> it is used to clear the console window.
    -> it removes all the text and resets the cursor position to the top-left corner.
    -> this method is useful when you want to refresh the console display.
    -> it does not take any arguments and does not return any value.
*/