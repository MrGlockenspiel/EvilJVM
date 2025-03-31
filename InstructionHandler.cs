namespace EvilJVM
{
    class InstructionHandler
    {
        // doing this was a massive blunder function dispatch tables kinda suck in C#
        public static Dictionary<int, Func<JVMFrame, JVMType>> functions = new Dictionary<int, Func<JVMFrame, JVMType>>
        {
            [2] = Exec_iconst_m1,
            [3] = Exec_iconst_0,
            [4] = Exec_iconst_1,
            [5] = Exec_iconst_2,
            [6] = Exec_iconst_3,
            [7] = Exec_iconst_4,
            [8] = Exec_iconst_5,
            [11] = Exec_fconst_0,
            [12] = Exec_fconst_1,
            [13] = Exec_fconst_2,
            [16] = Exec_bipush,
            [21] = Exec_iload,
            [26] = Exec_iload_0,
            [27] = Exec_iload_1,
            [28] = Exec_iload_2,
            [29] = Exec_iload_3,
            [42] = Exec_aload_0,
            [43] = Exec_aload_1,
            [44] = Exec_aload_2,
            [45] = Exec_aload_3,
            [46] = Exec_iaload,
            [54] = Exec_istore,
            [59] = Exec_istore_0,
            [60] = Exec_istore_1,
            [61] = Exec_istore_2,
            [62] = Exec_istore_3,
            [79] = Exec_iastore,
            [75] = Exec_astore_0,
            [76] = Exec_astore_1,
            [77] = Exec_astore_2,
            [78] = Exec_astore_3,
            [89] = Exec_dup,
            [96] = Exec_iadd,
            [100] = Exec_isub,
            [104] = Exec_imul,
            [110] = Exec_fdiv,
            [126] = Exec_iand,
            [132] = Exec_iinc,
            [134] = Exec_i2f,
            [159] = Exec_if_icmpeq,
            [160] = Exec_if_icmpne,
            [161] = Exec_if_icmplt,
            [162] = Exec_if_icmpge,
            [163] = Exec_if_icmpgt,
            [164] = Exec_if_icmple,
            [167] = Exec_goto,
            [172] = Exec_ireturn,
            [174] = Exec_freturn,
            [177] = Exec_return,
            [183] = Exec_invokespecial,
            [188] = Exec_newarray,
            [190] = Exec_arraylength,
        };

        private static JVMType[][] arrayHeap = new JVMType[1024][];
        private static int nextArrayRef = 1;

        static JVMType NoReturn()
        {
            JVMType ret = new();
            ret.tag = JVMTypeTag.NO_RETURN;
            return ret;
        }

        static JVMType Exec_iconst_m1(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(-1));

            return NoReturn();
        }

        static JVMType Exec_iconst_0(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(0));

            return NoReturn();
        }

        static JVMType Exec_iconst_1(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(1));

            return NoReturn();
        }

        static JVMType Exec_iconst_2(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(2));

            return NoReturn();
        }

        static JVMType Exec_iconst_3(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(3));

            return NoReturn();
        }

        static JVMType Exec_iconst_4(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(4));

            return NoReturn();
        }

        static JVMType Exec_iconst_5(JVMFrame frame)
        {
            frame.stack.Push(JVMFrame.ObjectToJVMType(5));

            return NoReturn();
        }

        static JVMType Exec_fconst_0(JVMFrame frame)
        {
            JVMType val = new JVMType();
            val.tag = JVMTypeTag.FLOAT;
            val.FloatValue = 0.0f;
            frame.stack.Push(val);

            return NoReturn();
        }

        static JVMType Exec_fconst_1(JVMFrame frame)
        {
            JVMType val = new JVMType();
            val.tag = JVMTypeTag.FLOAT;
            val.FloatValue = 1.0f;
            frame.stack.Push(val);

            return NoReturn();
        }

        static JVMType Exec_fconst_2(JVMFrame frame)
        {
            JVMType val = new JVMType();
            val.tag = JVMTypeTag.FLOAT;
            val.FloatValue = 2.0f;
            frame.stack.Push(val);

            return NoReturn();
        }

        static JVMType Exec_bipush(JVMFrame frame)
        {
            JVMType val = new();
            val.tag = JVMTypeTag.INT;
            val.IntValue = (int)frame.code[++frame.pc];
            frame.stack.Push(val);

            return NoReturn();
        }

        static JVMType Exec_iload(JVMFrame frame)
        {
            byte index = frame.code[++frame.pc];

            int value = frame.locals[index].IntValue;

            frame.stack.Push(JVMFrame.ObjectToJVMType(value));

            return NoReturn();
        }

        static JVMType Exec_iload_0(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[0]);
            return NoReturn();
        }

        static JVMType Exec_iload_1(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[1]);
            return NoReturn();
        }

        static JVMType Exec_iload_2(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[2]);
            return NoReturn();
        }

        static JVMType Exec_iload_3(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[3]);
            return NoReturn();
        }

        static JVMType Exec_aload_0(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[0]);
            return NoReturn();
        }

        static JVMType Exec_aload_1(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[1]);
            return NoReturn();
        }

        static JVMType Exec_aload_2(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[2]);
            return NoReturn();
        }

        static JVMType Exec_aload_3(JVMFrame frame)
        {
            frame.stack.Push(frame.locals[3]);
            return NoReturn();
        }

        static JVMType Exec_iaload(JVMFrame frame)
        {
            int index = frame.stack.Pop().IntValue;
            uint arrayRef = frame.stack.Pop().ArrayRefValue;

            int value = arrayHeap[arrayRef][index].IntValue;

            frame.stack.Push(JVMFrame.ObjectToJVMType(value));

            return NoReturn();
        }

        static JVMType Exec_istore(JVMFrame frame)
        {
            byte index = frame.code[++frame.pc];

            int value = frame.stack.Pop().IntValue;

            frame.locals[index] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_istore_0(JVMFrame frame)
        {
            int value = frame.stack.Pop().IntValue;

            frame.locals[0] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_istore_1(JVMFrame frame)
        {
            int value = frame.stack.Pop().IntValue;

            frame.locals[1] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_istore_2(JVMFrame frame)
        {
            int value = frame.stack.Pop().IntValue;

            frame.locals[2] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_istore_3(JVMFrame frame)
        {
            int value = frame.stack.Pop().IntValue;

            frame.locals[3] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_iastore(JVMFrame frame)
        {
            int value = frame.stack.Pop().IntValue;
            int index = frame.stack.Pop().IntValue;
            uint arrayRef = frame.stack.Pop().ArrayRefValue;

            arrayHeap[arrayRef][index] = JVMFrame.ObjectToJVMType(value);

            return NoReturn();
        }

        static JVMType Exec_astore_0(JVMFrame frame)
        {
            frame.locals[0] = frame.stack.Pop();

            return NoReturn();
        }

        static JVMType Exec_astore_1(JVMFrame frame)
        {
            frame.locals[1] = frame.stack.Pop();

            return NoReturn();
        }

        static JVMType Exec_astore_2(JVMFrame frame)
        {
            frame.locals[2] = frame.stack.Pop();

            return NoReturn();
        }

        static JVMType Exec_astore_3(JVMFrame frame)
        {
            frame.locals[3] = frame.stack.Pop();

            return NoReturn();
        }

        static JVMType Exec_dup(JVMFrame frame)
        {
            JVMType val = frame.stack.Pop();

            frame.stack.Push(val);
            frame.stack.Push(val);

            return NoReturn();
        }

        static JVMType Exec_iadd(JVMFrame frame)
        {
            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;
            frame.stack.Push(JVMFrame.ObjectToJVMType(a + b));
            return NoReturn();
        }

        static JVMType Exec_isub(JVMFrame frame)
        {
            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;
            frame.stack.Push(JVMFrame.ObjectToJVMType(a - b));
            return NoReturn();
        }

        static JVMType Exec_imul(JVMFrame frame)
        {
            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;
            frame.stack.Push(JVMFrame.ObjectToJVMType(a * b));
            return NoReturn();
        }

        static JVMType Exec_fdiv(JVMFrame frame)
        {
            float b = frame.stack.Pop().FloatValue;
            float a = frame.stack.Pop().FloatValue;


            frame.stack.Push(JVMFrame.ObjectToJVMType(a / b));
            return NoReturn();
        }

        static JVMType Exec_iand(JVMFrame frame)
        {
            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;
            frame.stack.Push(JVMFrame.ObjectToJVMType(a & b));
            return NoReturn();
        }

        static JVMType Exec_iinc(JVMFrame frame)
        {
            byte index = frame.code[++frame.pc];
            byte constant = frame.code[++frame.pc];

            frame.locals[index].IntValue += constant;

            return NoReturn();
        }

        static JVMType Exec_i2f(JVMFrame frame)
        {
            JVMType value = frame.stack.Pop();
            value.FloatValue = (float)value.IntValue;
            value.tag = JVMTypeTag.FLOAT;
            frame.stack.Push(value);

            return NoReturn();
        }

        static JVMType Exec_if_icmpeq(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a == b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_if_icmpne(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a != b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_if_icmplt(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a < b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_if_icmpge(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a >= b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_if_icmpgt(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a > b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_if_icmple(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            int b = frame.stack.Pop().IntValue;
            int a = frame.stack.Pop().IntValue;

            if (a <= b)
            {
                short offset = (short)((branchByte1 << 8) | branchByte2);

                // relative to start of the branch opcode
                frame.pc = (uint)((int)frame.pc + offset) - 3;
            }
            return NoReturn();

        }

        static JVMType Exec_goto(JVMFrame frame)
        {
            byte branchByte1 = frame.code[++frame.pc];
            byte branchByte2 = frame.code[++frame.pc];

            short offset = (short)((branchByte1 << 8) | branchByte2);

            // relative to start of the branch opcode
            frame.pc = (uint)((int)frame.pc + offset) - 3;

            return NoReturn();
        }

        static JVMType Exec_ireturn(JVMFrame frame)
        {
            return frame.stack.Pop();
        }

        static JVMType Exec_freturn(JVMFrame frame)
        {
            return frame.stack.Pop();
        }

        static JVMType Exec_return(JVMFrame frame)
        {
            JVMType val = new JVMType();
            val.tag = JVMTypeTag.NULL;
            val.NullValue = 0;
            return val;
        }

        static JVMType Exec_invokespecial(JVMFrame frame)
        {
            frame.pc += 2;
            return NoReturn();
        }

        static JVMType Exec_newarray(JVMFrame frame)
        {
            byte atype = frame.code[++frame.pc];

            int count = frame.stack.Pop().IntValue;

            JVMType[] jvmArray = new JVMType[count];

            for (int i = 0; i < count; i++)
            {
                jvmArray[i] = atype switch
                {
                    4 => new JVMType { tag = JVMTypeTag.BOOLEAN, BooleanValue = false },  // T_BOOLEAN
                    5 => new JVMType { tag = JVMTypeTag.CHAR, CharValue = '\0' },        // T_CHAR
                    6 => new JVMType { tag = JVMTypeTag.FLOAT, FloatValue = 0f },       // T_FLOAT
                    7 => new JVMType { tag = JVMTypeTag.DOUBLE, DoubleValue = 0.0 },    // T_DOUBLE
                    8 => new JVMType { tag = JVMTypeTag.BYTE, ByteValue = 0 },          // T_BYTE
                    9 => new JVMType { tag = JVMTypeTag.SHORT, ShortValue = 0 },        // T_SHORT
                    10 => new JVMType { tag = JVMTypeTag.INT, IntValue = 0 },           // T_INT
                    11 => new JVMType { tag = JVMTypeTag.LONG, LongValue = 0L },        // T_LONG
                    _ => throw new Exception("Invalid atype for newarray")
                };
            }

            // store the array in the heap
            int arrayRef = nextArrayRef++;

            if (arrayHeap.Length <= arrayRef)
            {
                Array.Resize(ref arrayHeap, arrayHeap.Length * 2);
            }

            arrayHeap[arrayRef] = jvmArray;

            // push the array reference onto the stack
            frame.stack.Push(new JVMType { tag = JVMTypeTag.ARRAY_REF, ArrayRefValue = (uint)arrayRef });

            return NoReturn();
        }

        static JVMType Exec_arraylength(JVMFrame frame)
        {
            uint arrayRef = frame.stack.Pop().ArrayRefValue;

            int arrayLength = arrayHeap[arrayRef].Length;

            frame.stack.Push(JVMFrame.ObjectToJVMType(arrayLength));

            return NoReturn();
        }
    }
}
