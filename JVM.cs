namespace EvilJVM
{
    class JVM
    {
        private List<ClassFile> loadedClasses;
        private Stack<JVMFrame> callStack;

        public JVM()
        {
            loadedClasses = new List<ClassFile>();
            callStack = new Stack<JVMFrame>();
        }

        private ClassFile? GetClassFile(string name)
        {
            foreach (ClassFile c in loadedClasses)
            {
                if (c.name.Equals(name))
                {
                    return c;
                }
            }
            return null;
        }

        public void LoadClassFile(string name)
        {
            ClassFile classFile = new ClassFile(name);

            loadedClasses.Add(classFile);
            Console.WriteLine($"Loaded {name}");

            foreach (Field method in classFile.methods)
            {
                if (method.name.Equals("<clinit>"))
                {
                    JVMFrame frame = new JVMFrame(classFile, "<clinit>");
                    frame.Exec();

                    return;
                }
            }
        }

        public JVMType Call(string method, params object[] args)
        {
            string[] methodSplit = method.Split(".");

            ClassFile? classFile = GetClassFile($"{methodSplit[0]}.class");
            if (classFile == null)
            {
                throw new Exception($"Class {methodSplit[0]}.class not loaded");
            }

            JVMFrame frame = new JVMFrame(classFile, methodSplit[1], args);
            JVMType result = frame.Exec();
            callStack.Push(frame);

            return result;
        }

        public void PrintStackTrace()
        {
            foreach (JVMFrame frame in callStack)
            {
                Console.WriteLine(frame);
            }
        }
    }
}
