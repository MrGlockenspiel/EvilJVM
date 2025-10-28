namespace EvilJVM
{
    interface IJVMFrameFactory
    {
        public JVMFrame CreateFrame(ClassFile classFile, string methodName, params object[] args);
    }

    class DefaultJVMFrameFactory : IJVMFrameFactory
    {
        public JVMFrame CreateFrame(ClassFile classFile, string methodName, params object[] args)
        {
            return new JVMFrame(classFile, methodName, args);
        }
    }

    class DebugJVMFrameFactory : IJVMFrameFactory
    {
        public JVMFrame CreateFrame(ClassFile classFile, string methodName, params object[] args)
        {
            return new JVMFrameDebug(classFile, methodName, args);
        }
    }
}