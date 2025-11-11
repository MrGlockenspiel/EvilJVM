namespace EvilJVM
{
    class EvilJVM
    {
        static void Main(string[] args)
        {
            JVM jvm = new();
            jvm.LoadClassFile("Test.class");

            foreach (var cls in jvm.GetLoadedClasses()) {
                Console.WriteLine(cls);
            }

            JVMType result = jvm.Call("Test.arrayTest");
            Console.WriteLine(result);

            result = jvm.Call("Test.add", 2, 3);
            Console.WriteLine(result);

            result = jvm.Call("Test.sub", 100, 200);
            Console.WriteLine(result);
        }
    }
}
