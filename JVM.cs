namespace EvilJVM
{
    class JVM
    {
        private List<ClassFile> loadedClasses;
        private Stack<JVMFrame> callStack;
        private IJVMFrameFactory frameFactory;

        public JVM() : this(false) { }

        public JVM(bool debug)
        {
            loadedClasses = new List<ClassFile>();
            callStack = new Stack<JVMFrame>();
            frameFactory = debug ? new DebugJVMFrameFactory() : new DefaultJVMFrameFactory();
        }

        private ClassFile? GetClassFile(string name)
        {
            return loadedClasses.FirstOrDefault(c => c.name.Equals(name));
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
                    JVMFrame frame = frameFactory.CreateFrame(classFile, "<clinit>");
                    frame.Exec();
                    return;
                }
            }
        }

        public JVMType Call(string method, params object[] args)
        {
            string[] methodSplit = method.Split(".");
            string className = $"{methodSplit[0]}.class";

            ClassFile? classFile = GetClassFile(className);
            if (classFile == null)
            {
                throw new Exception($"Class {className} not loaded");
            }

            JVMFrame frame = frameFactory.CreateFrame(classFile, methodSplit[1], args);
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

        public IEnumerable<ClassFile> GetLoadedClasses()
        {
            foreach (ClassFile cls in loadedClasses) {
                yield return cls;
            }
        }
    }
}
