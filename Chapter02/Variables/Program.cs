using System.Dynamic;// To use ExpandoObject()

object height = 1.88; // Storing a double in an object
object name = "Amir"; // Storing a string in an object
Console.WriteLine($"{name} is {height} metres tall.");
// int length1 = name.Length; // Compile error
int length2 = ((string)name).Length; // Cast to string
Console.WriteLine($"{name} has {length2} characters.");

dynamic something;

// Starting an array of int values in a dynamic object.
// An array of any type has a Length property
something = new[] { 3, 5, 7};

// Storing an int in a dynamic object.
// int does not have a Length property.
something = 12;

// Storing a string in a dynamic object.
// string has a Length property.
something = "Ahmed";

// This compiles but might throw an exception at run-time
Console.WriteLine($"The length of something is {something.Length}");

// Output the type of the something variable.
Console.WriteLine($"something is a {something.GetType()}");

dynamic person = new ExpandoObject();

// Add properties
person.FirstName = "John";
person.LastName = "Doe";
person.Age = 30;
Console.WriteLine($"{person.FirstName} {person.LastName} is {person.Age} years old.");

// Cast the ExpandoObject into a dictionary
var dictionary = (IDictionary<string, object>)person;

// Each item in the dictionary is a key-value pair.
foreach(KeyValuePair<string,object> item in dictionary)
{
    Console.WriteLine($"{item.Key} = {item.Value}");
}