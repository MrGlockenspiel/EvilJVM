using System.Runtime.InteropServices;
using System.Text;

namespace EvilJVM
{
    class ClassFile
    {

        public string name { get; private set; }

        /*
        ClassFile {
            u4             magic;
            u2             minor_version;
            u2             major_version;
            u2             constant_pool_count;
            cp_info        constant_pool[constant_pool_count-1];
            u2             access_flags;
            u2             this_class;
            u2             super_class;
            u2             interfaces_count;
            u2             interfaces[interfaces_count];
            u2             fields_count;
            field_info     fields[fields_count];
            u2             methods_count;
            method_info    methods[methods_count];
            u2             attributes_count;
            attribute_info attributes[attributes_count];
        }
        */

        public uint magic { get; private set; }
        public ushort minorVersion { get; private set; }
        public ushort majorVersion { get; private set; }
        public ushort constPoolCount { get; private set; }
        public ConstPool[] constPools { get; private set; }
        public ushort accessFlags { get; private set; }
        public ushort thisClass { get; private set; }
        public ushort superClass { get; private set; }
        public ushort interfaceCount { get; private set; }
        public ushort[] interfaces { get; private set; }
        public ushort fieldCount { get; private set; }
        public Field[] fields { get; private set; }
        public ushort methodCount { get; private set; }
        public Field[] methods { get; private set; }
        public ushort attributeCount { get; private set; }
        public Attribute[] attributes { get; private set; }

        public ClassFile(string classPath)
        {
            name = classPath;

            if (!File.Exists(classPath))
            {
                throw new Exception("Java class file doesn't exist");
            }

            FileStream stream = File.Open(classPath, FileMode.Open);
            BinaryReaderBE reader = new BinaryReaderBE(stream);

            magic = reader.ReadUInt32BE();
            if (magic != 0xCAFEBABE)
            {
                throw new Exception("Invalid Java class file");
            }

            minorVersion = reader.ReadUInt16BE();
            majorVersion = reader.ReadUInt16BE();
            constPoolCount = reader.ReadUInt16BE();

            constPools = new ConstPool[constPoolCount - 1];

            // parse constant pools
            for (int i = 0; i < constPoolCount - 1; i++)
            {
                constPools[i].tag = reader.ReadByte();

                switch (constPools[i].tag)
                {
                    case 0x01:
                        // UTF-8 string literal
                        // 2 byte length + char[length]
                        ushort len = reader.ReadUInt16BE();
                        byte[] data = reader.ReadBytes(len);
                        constPools[i].str = System.Text.Encoding.UTF8.GetString(data, 0, len);
                        break;

                    case 0x07:
                        // class index
                        // 2 byte number
                        constPools[i].classIndex = reader.ReadUInt16BE();
                        break;

                    case 0x08:
                        // string reference index
                        // 2 byte number
                        constPools[i].stringIndex = reader.ReadUInt16BE();
                        break;

                    case 0x09:
                    case 0x0A:
                        // field and method
                        // 2 byte class index + 2 byte name and type index
                        constPools[i].classIndex = reader.ReadUInt16BE();
                        constPools[i].nameAndTypeIndex = reader.ReadUInt16BE();
                        break;

                    case 0x0C:
                        // name and type
                        // 2 byte name index + 2 byte description index
                        constPools[i].nameIndex = reader.ReadUInt16BE();
                        constPools[i].descIndex = reader.ReadUInt16BE();
                        break;

                    default:
                        Console.WriteLine($"Unhandled ConstPool tag: {constPools[i].tag}");
                        break;
                }
            }

            accessFlags = reader.ReadUInt16BE();
            thisClass = reader.ReadUInt16BE();
            superClass = reader.ReadUInt16BE();
            interfaceCount = reader.ReadUInt16BE();
            interfaces = new ushort[interfaceCount];

            // parse interfaces
            for (int i = 0; i < interfaceCount; i++)
            {
                interfaces[i] = reader.ReadUInt16BE();
            }

            fieldCount = reader.ReadUInt16BE();
            fields = new Field[fieldCount];

            // parse fields
            for (int i = 0; i < fieldCount; i++)
            {
                fields[i].flags = reader.ReadUInt16BE();

                ushort idx = reader.ReadUInt16BE();
                fields[i].name = GetConstPoolString(idx);

                idx = reader.ReadUInt16BE();
                fields[i].descriptor = GetConstPoolString(idx);
            }

            methodCount = reader.ReadUInt16BE();
            methods = new Field[methodCount];

            // parse methods
            for (int i = 0; i < methodCount; i++)
            {
                methods[i].flags = reader.ReadUInt16BE();

                ushort idx = reader.ReadUInt16BE();
                methods[i].name = GetConstPoolString(idx);

                idx = reader.ReadUInt16BE();
                methods[i].descriptor = GetConstPoolString(idx);

                ushort attrCount = reader.ReadUInt16BE();
                methods[i].attributes = new Attribute[attrCount];

                for (int j = 0; j < attrCount; j++)
                {
                    idx = reader.ReadUInt16BE();
                    methods[i].attributes[j].name = GetConstPoolString(idx);

                    int len = reader.ReadInt32BE();
                    methods[i].attributes[j].data = reader.ReadBytes(len);
                }
            }

            attributeCount = reader.ReadUInt16BE();
            attributes = new Attribute[attributeCount];

            // parse attributes
            for (int i = 0; i < attributeCount; i++)
            {
                ushort idx = reader.ReadUInt16BE();
                attributes[i].name = GetConstPoolString(idx);
                int len = reader.ReadInt16BE();
                attributes[i].data = reader.ReadBytes(len);
            }
        }

        private string GetConstPoolString(ushort idx)
        {
            if (constPools[idx - 1].tag == 0x01)
            {
                return constPools[idx - 1].str;
            }
            return "";
        }

        override public string ToString() {
            return name;
        }
    }
}
