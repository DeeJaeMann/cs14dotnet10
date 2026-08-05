using System.Reflection;

// Declare some unused variables using types in 
// additional assemblies to make them Load
System.Data.DataSet ds = new();
HttpClient client = new();

// Get the assembly that is the entry point for this program
Assembly? myApp = Assembly.GetEntryAssembly();

// If previous line returned nothing, then end program
if (myApp is null) return;

// Loop through the assemblies that the program references
foreach (AssemblyName name in myApp.GetReferencedAssemblies())
{
    // Load the assembly so we can read its details
    Assembly a = Assembly.Load(name);

    int methodCount = 0;
    
    // Loop through all the types in the assembly
    foreach (TypeInfo t in a.DefinedTypes)
    {
        methodCount += t.GetMethods().Length;
    }
    
    // Output the count of types and their methods
    WriteLine("{0:N0} types with {1:N0} methods in {2} assembly.",
        arg0: a.DefinedTypes.Count(),
        arg1: methodCount,
        arg2: name.Name);
}

WriteLine($"Computer named {Env.MachineName} says \"No.\"");