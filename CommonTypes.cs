using System.Runtime.InteropServices;

namespace EvilJVM
{
    struct ConstPool
    {
        public byte tag;
        public ushort nameIndex;
        public ushort classIndex;
        public ushort nameAndTypeIndex;
        public ushort stringIndex;
        public ushort descIndex;
        public string str;
    }

    struct Attribute
    {
        public string name;
        public byte[] data;
    }

    struct Field
    {
        public ushort flags;
        public string name;
        public string descriptor;
        public Attribute[] attributes;
    }

    enum JVMTypeTag
    {
        BYTE,
        SHORT,
        INT,
        LONG,
        CHAR,
        FLOAT,
        DOUBLE,
        BOOLEAN,
        RETURN_ADDR,
        CLASS_REF,
        ARRAY_REF,
        INTERFACE_REF,
        NULL,

        // only used by InstructionHandler
        NO_RETURN,
    }

    [StructLayout(LayoutKind.Explicit)]
    class JVMType
    {
        [FieldOffset(0)] public JVMTypeTag tag;
        [FieldOffset(4)] public byte ByteValue;
        [FieldOffset(4)] public short ShortValue;
        [FieldOffset(4)] public int IntValue;
        [FieldOffset(4)] public long LongValue;
        [FieldOffset(4)] public char CharValue;
        [FieldOffset(4)] public float FloatValue;
        [FieldOffset(4)] public double DoubleValue;
        [FieldOffset(4)] public bool BooleanValue;
        [FieldOffset(4)] public uint ClassRefValue;
        [FieldOffset(4)] public uint ArrayRefValue;
        [FieldOffset(4)] public uint InterfaceRefValue;
        [FieldOffset(4)] public uint NullValue;

        public override string ToString()
        {
            return tag switch
            {
                JVMTypeTag.BYTE => ByteValue.ToString(),
                JVMTypeTag.SHORT => ShortValue.ToString(),
                JVMTypeTag.INT => IntValue.ToString(),
                JVMTypeTag.LONG => LongValue.ToString(),
                JVMTypeTag.CHAR => CharValue.ToString(),
                JVMTypeTag.FLOAT => FloatValue.ToString(),
                JVMTypeTag.DOUBLE => DoubleValue.ToString(),
                JVMTypeTag.BOOLEAN => BooleanValue.ToString(),
                JVMTypeTag.CLASS_REF => ClassRefValue.ToString(),
                JVMTypeTag.ARRAY_REF => $"ArrayRef({ArrayRefValue.ToString()})",
                JVMTypeTag.INTERFACE_REF => InterfaceRefValue.ToString(),
                JVMTypeTag.NULL => "null",
                _ => "null (no type)",
            };
        }
    }
}