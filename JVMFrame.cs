namespace EvilJVM
{
    class JVMFrame
    {
        public string methodName;
        public ClassFile classFile;
        public uint pc;
        public byte[] code;
        public JVMType[] locals;
        public Stack<JVMType> stack;


        public JVMFrame(ClassFile classFile, string methodName, params object[] args)
        {
            this.methodName = methodName;

            foreach (Field method in classFile.methods)
            {
                if (method.name.Equals(methodName))
                {
                    foreach (Attribute attr in method.attributes)
                    {
                        if (attr.name.Equals("Code"))
                        {
                            /*
                            Code_attribute {
                                u2 attribute_name_index;
                                u4 attribute_length;

                                // .data field //
                                u2 max_stack;
                                u2 max_locals;
                                u4 code_length;
                                u1 code[code_length];
                                u2 exception_table_length;
                                {
                                    u2 start_pc;
                                    u2 end_pc;
                                    u2 handler_pc;
                                    u2 catch_type;
                                } exception_table[exception_table_length];
                                u2 attributes_count;
                                attribute_info attributes[attributes_count];
                            }
                            */

                            ushort maxStack = (ushort)((attr.data[0] << 8) | attr.data[1]);
                            ushort maxLocals = (ushort)((attr.data[2] << 8) | attr.data[3]);
                            uint codeLength = (uint)((attr.data[4] << 24) | (attr.data[5] << 16) | (attr.data[6] << 8) | attr.data[7]); // Big-endian to little-endian

                            this.classFile = classFile;
                            this.pc = 0;
                            this.code = new byte[codeLength];
                            this.locals = new JVMType[maxLocals + 1];
                            this.stack = new Stack<JVMType>(maxStack);

                            Array.Copy(attr.data, 8, this.code, 0, codeLength);

                            // static
                            if ((method.flags & 0x8) != 0)
                            {
                                for (int i = 0; i < args.Length; i++)
                                {
                                    this.locals[i] = ObjectToJVMType(args[i]);
                                }
                            }
                            // not static 
                            else
                            {
                                for (int i = 0; i < args.Length; i++)
                                {
                                    this.locals[i + 1] = ObjectToJVMType(args[i]);
                                }
                            }

                            return;
                        }
                    }
                }
            }
            throw new Exception($"Method not found: {methodName}");
        }

        public static JVMType ObjectToJVMType(object obj)
        {
            JVMType jvmObj = new JVMType();

            // TODO: more
            switch (obj)
            {
                case int:
                    jvmObj.tag = JVMTypeTag.INT;
                    jvmObj.IntValue = (int)obj;
                    break;
                case float:
                    jvmObj.tag = JVMTypeTag.FLOAT;
                    jvmObj.FloatValue = (float)obj;
                    break;
                case double:
                    jvmObj.tag = JVMTypeTag.DOUBLE;
                    jvmObj.DoubleValue = (double)obj;
                    break;
                default:
                    jvmObj.tag = JVMTypeTag.NULL;
                    jvmObj.IntValue = 0;
                    break;
            }

            return jvmObj;
        }

        public virtual JVMType Exec()
        {
            while (true)
            {
                byte opcode = code[pc];

                if (InstructionHandler.functions.TryGetValue(opcode, out Func<JVMFrame, JVMType>? fn))
                {
                    JVMType ret = fn.Invoke(this);
                    if (ret.tag != JVMTypeTag.NO_RETURN)
                    {
                        return ret;
                    }
                }
                else
                {
                    throw new NotImplementedException($"Unhandled Opcode: {opcode}");
                }
                pc++;
            }
        }

        public override string ToString() 
        {
            return $"{methodName}()";
        }
    }
    
    // debug variant
    class JVMFrameDebug : JVMFrame
    {
        public JVMFrameDebug(ClassFile classFile, string methodName, params object[] args)
            : base(classFile, methodName, args)
        {
        }

        public override JVMType Exec()
        {
            while (true)
            {
                byte opcode = code[pc];

                // debug output
                Console.Write($"Opcode: {opcode}\t");
                Console.Write("Stack: [ ");
                foreach (JVMType val in stack)
                {
                    Console.Write($"{val} ");
                }
                Console.WriteLine("]");

                if (InstructionHandler.functions.TryGetValue(opcode, out Func<JVMFrame, JVMType>? fn))
                {
                    JVMType ret = fn.Invoke(this);
                    if (ret.tag != JVMTypeTag.NO_RETURN)
                    {
                        return ret;
                    }
                }
                else
                {
                    Console.WriteLine($"Unhandled Opcode: {opcode}");
                }
                pc++;
            }
        }
    }
}
