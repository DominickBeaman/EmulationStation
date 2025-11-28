using General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static CPU6502.MOS6502;

namespace CPU6502
{
    public class MOS6502
    {
        /// <summary>
        /// Status flags used and set by the 6502 when operating.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = 8)]
        public class Status
        {
            public Status()
            {

            }

            public Status(byte value)
            {
                Carry = (byte)((value & 0b1) > 0 ? 1 : 0);
                Zero = (byte)((value & 0b10) > 0 ? 1 : 0);
                Interrupt = (byte)((value & 0b100) > 0 ? 1 : 0);
                Decimal = (byte)((value & 0b1000) > 0 ? 1 : 0);
                Break = (byte)((value & 0b10000) > 0 ? 1 : 0);
                Ignored = (byte)((value & 0b100000) > 0 ? 1 : 0);
                Overflow = (byte)((value & 0b1000000) > 0 ? 1 : 0);
                Negative = (byte)((value & 0b10000000) > 0 ? 1 : 0);
            }

            public override string ToString()
            {
                return ToByte().ToString();
            }

            /// <summary>
            /// Used as a buffer and borrow in arithmetic operations.
            /// </summary>
            [FieldOffset(0)] public byte Carry;

            /// <summary>
            /// Indicates all bits in value are 0.
            /// </summary>
            [FieldOffset(1)] public byte Zero;

            /// <summary>
            /// Inhibits any maskable interrupts.
            /// </summary>
            [FieldOffset(2)] public byte Interrupt = 1;

            /// <summary>
            /// Sets the ALU to operate in in binary coded decimal mode.
            /// </summary>
            [FieldOffset(3)] public byte Decimal;

            /// <summary>
            /// Will be set when the status register is transfered to the stack by software and will be 0 when transfered using hardware.
            /// </summary>
            [FieldOffset(4)] public byte Break;

            /// <summary>
            /// Unused bit in the status register.
            /// </summary>
            [FieldOffset(5)] public byte Ignored = 1;

            /// <summary>
            /// Indicates overflow when doing signed arithmetic operations.
            /// </summary>
            [FieldOffset(6)] public byte Overflow;

            /// <summary>
            /// Indicates Sign bit in bit-position 7.
            /// </summary>
            [FieldOffset(7)] public byte Negative;

            public byte ToByte()
            {
                int value = 0;

                value += Carry;
                value += Zero << 1;
                value += Interrupt << 2;
                value += Decimal << 3;
                value += Break << 4;
                value += Ignored << 5;
                value += Overflow << 6;
                value += Negative << 7;

                return (byte)value;
            }
        }

        public class Registers
        {
            /// <summary>
            /// Program Counter. Keeps track of the current memory location of the current instruction code.
            /// </summary>
            public ushort PC { get; set; } = 0xFFFC;

            /// <summary>
            /// Stack Pointer. Points to the current top of the stack. The stack is stored in Ox0100-0x01FF. Only the low byte is stored and thus the initial offset of 0x0100 is automatically applied.
            /// Last In First Out operation.
            /// </summary>
            public byte SP { get; set; }

            /// <summary>
            /// Acumulator. Main register of the 6502. Typically used by the ALU as the first operand.
            /// </summary>
            public byte A { get; set; }

            /// <summary>
            /// Auxilery Register.
            /// </summary>
            public byte X { get; set; }

            /// <summary>
            /// Auxilery Register.
            /// </summary>
            public byte Y { get; set; }

            /// <summary>
            /// Hold the status of the processor.
            /// </summary>
            public Status StatusFlags { get; set; } = new Status();
        }

        public enum AddressMode
        {
            /// <summary>
            /// Not applicable.
            /// </summary>
            NA,
            /// <summary>
            /// Accumulator.
            /// Operand is AC. (implied single byte instruction)
            /// </summary>
            A,
            /// <summary>
            /// Absolute.
            /// Operand is address.
            /// </summary>
            Abs,
            /// <summary>
            /// Absolute with X offset.
            /// Operand is address. Effective address is incremented by X with carry.
            /// </summary>
            Abs_X,
            /// <summary>
            /// Absolute with Y offset.
            /// Operand is address. Effective address is incremented by Y with carry.
            /// </summary>
            Abs_Y,
            /// <summary>
            /// Immediate.
            /// Operand is byte.
            /// </summary>
            Imd,
            /// <summary>
            /// Implied.
            /// Operand is implied.
            /// </summary>
            Impl,
            /// <summary>
            /// Indirect.
            /// Operand is address. Effective address is contents of word at provided address.
            /// </summary>
            Ind,
            /// <summary>
            /// X-Indexed, Indirect.
            /// Operand is zeropage address. Effective address is word in (operand + X, operand + X + 1), increment without carry.
            /// </summary>
            X_Ind,
            /// <summary>
            /// Indirect, Y-Indexed.
            /// Operand is zeropage. Effect address is word in (operand, operand + 1) incremented by Y with carry.
            /// </summary>
            Ind_Y,
            /// <summary>
            /// Relative.
            /// Branch target is PC + signed operand offset.
            /// </summary>
            Rel,
            /// <summary>
            /// Zeropage.
            /// Operand is zeropage address. (address = 0xFF[operand])
            /// </summary>
            Zpg,
            /// <summary>
            /// Zeropage, X-Indexed
            /// Operand is zeropage address. Effective address is incremented by X without carry.
            /// </summary>
            Zpg_X,
            /// <summary>
            /// Zeropage, Y-Indexed
            /// Operand is zeropage address. Effective address is incremented by Y without carry.
            /// </summary>
            Zpg_Y,
        }

        public enum OpCode
        {
            /// <summary>
            /// Freezes CPU with 0xFF on data bus.
            /// </summary>
            JAM,
            /// <summary>
            /// Add with Carry.
            /// </summary>
            ADC,
            /// <summary>
            /// And with Accumulator.
            /// </summary>
            AND,
            /// <summary>
            /// Arithmetic shift left.
            /// </summary>
            ASL,
            /// <summary>
            /// Branch on carry clear.
            /// </summary>
            BCC,
            /// <summary>
            /// Branch on carry set.
            /// </summary>
            BCS,
            /// <summary>
            /// Branch on equal (zero set).
            /// </summary>
            BEQ,
            /// <summary>
            /// Bit test.
            /// </summary>
            BIT,
            /// <summary>
            /// Branch on minus (negative set).
            /// </summary>
            BMI,
            /// <summary>
            /// Branch on not equal (zero clear).
            /// </summary>
            BNE,
            /// <summary>
            /// Branch on plus (negative clear).
            /// </summary>
            BPL,
            /// <summary>
            /// Break / Interrupt.
            /// </summary>
            BRK,
            /// <summary>
            /// Branch on overflow clear.
            /// </summary>
            BVC,
            /// <summary>
            /// Branch on overflow set.
            /// </summary>
            BVS,
            /// <summary>
            /// Clear carry.
            /// </summary>
            CLC,
            /// <summary>
            /// Clear decimal.
            /// </summary>
            CLD,
            /// <summary>
            /// Clear interrupt disable.
            /// </summary>
            CLI,
            /// <summary>
            /// Clear overflow.
            /// </summary>
            CLV,
            /// <summary>
            /// Compare with Accumulator.
            /// </summary>
            CMP,
            /// <summary>
            /// Compare with X.
            /// </summary>
            CPX,
            /// <summary>
            /// Compare with Y.
            /// </summary>
            CPY,
            /// <summary>
            /// Decrement.
            /// </summary>
            DEC,
            /// <summary>
            /// Decrement X.
            /// </summary>
            DEX,
            /// <summary>
            /// Decrement Y.
            /// </summary>
            DEY,
            /// <summary>
            /// Exclusive or with Accumulator.
            /// </summary>
            EOR,
            /// <summary>
            /// Increment.
            /// </summary>
            INC,
            /// <summary>
            /// Increment X.
            /// </summary>
            INX,
            /// <summary>
            /// Increment Y.
            /// </summary>
            INY,
            /// <summary>
            /// Jump.
            /// </summary>
            JMP,
            /// <summary>
            /// Jump subroutine.
            /// </summary>
            JSR,
            /// <summary>
            /// Load Accumulator.
            /// </summary>
            LDA,
            /// <summary>
            /// Load X.
            /// </summary>
            LDX,
            /// <summary>
            /// Load Y.
            /// </summary>
            LDY,
            /// <summary>
            /// Logical shift right.
            /// </summary>
            LSR,
            /// <summary>
            /// No operation.
            /// </summary>
            NOP,
            /// <summary>
            /// Or with Accumulator.
            /// </summary>
            ORA,
            /// <summary>
            /// Push Accumulator.
            /// </summary>
            PHA,
            /// <summary>
            /// Push processor status.
            /// </summary>
            PHP,
            /// <summary>
            /// Pull Accumulator.
            /// </summary>
            PLA,
            /// <summary>
            /// Pull processor status.
            /// </summary>
            PLP,
            /// <summary>
            /// Rotate left.
            /// </summary>
            ROL,
            /// <summary>
            /// Rotate right.
            /// </summary>
            ROR,
            /// <summary>
            /// Return from interrupt.
            /// </summary>
            RTI,
            /// <summary>
            /// Return from subroutine.
            /// </summary>
            RTS,
            /// <summary>
            /// Subtract with carry.
            /// </summary>
            SBC,
            /// <summary>
            /// Set Carry.
            /// </summary>
            SEC,
            /// <summary>
            /// Set decimal.
            /// </summary>
            SED,
            /// <summary>
            /// Set Interupt Disable.
            /// </summary>
            SEI,
            /// <summary>
            /// Store Accumulator.
            /// </summary>
            STA,
            /// <summary>
            /// Store X.
            /// </summary>
            STX,
            /// <summary>
            /// Store Y.
            /// </summary>
            STY,
            /// <summary>
            /// Transfer Accumulator to X.
            /// </summary>
            TAX,
            /// <summary>
            /// Transfer Accumulator to Y.
            /// </summary>
            TAY,
            /// <summary>
            /// Transfer Stack Pointer to X.
            /// </summary>
            TSX,
            /// <summary>
            /// Transfer X to Accumulator.
            /// </summary>
            TXA,
            /// <summary>
            /// Transfer X to Stack Pointer.
            /// </summary>
            TXS,
            /// <summary>
            /// Transfer Y to Stack Pointer.
            /// </summary>
            TYA,

            //Illegal
            /// <summary>
            /// ASL operation + ORA operation.
            /// </summary>
            SLO,
            /// <summary>
            /// AND oper + set C as ASL
            /// </summary>
            ANC,
            /// <summary>
            /// ROL oper + AND oper
            /// </summary>
            RLA,
            /// <summary>
            /// LSR oper + EOR oper
            /// </summary>
            SRE,
            /// <summary>
            /// AND oper + LSR
            /// </summary>
            ALR,
            /// <summary>
            /// ROR oper + ADC oper
            /// </summary>
            RRA,
            /// <summary>
            /// AND oper + ROR
            /// </summary>
            ARR,
            /// <summary>
            /// A and X are put on the bus at the same time (resulting effectively in an AND operation) and stored in M.
            /// </summary>
            SAX,
            /// <summary>
            /// * OR X + AND oper
            /// </summary>
            ANE,
            /// <summary>
            /// Stores A AND X AND (high-byte of addr. + 1) at addr.
            /// </summary>
            SHA,
            /// <summary>
            /// Puts A AND X in SP and stores A AND X AND (high-byte of addr. + 1) at addr.
            /// </summary>
            TAS,
            /// <summary>
            /// Stores Y AND (high-byte of addr. + 1) at addr.
            /// </summary>
            SHY,
            /// <summary>
            /// Stores X AND (high-byte of addr. + 1) at addr.
            /// </summary>
            SHX,
            /// <summary>
            /// LDA oper + LDX oper
            /// </summary>
            LAX,
            /// <summary>
            /// Store * AND oper in A and X.
            /// </summary>
            LXA,
            /// <summary>
            /// LDA/TSX oper.
            /// </summary>
            LAS,
            /// <summary>
            /// DEC oper + CMP oper
            /// </summary>
            DCP,
            /// <summary>
            /// CMP and DEX at once, sets flags like CMP
            /// </summary>
            SBX,
            /// <summary>
            /// INC oper + SBC oper
            /// </summary>
            ISC,
            /// <summary>
            /// SBC oper + NOP
            /// </summary>
            USBC,
        }
        
        private record Instruction(OpCode opCode, AddressMode addressMode, bool illegal = false);

        private Instruction[] _instructionSet { get; init; } = { 
            new(OpCode.BRK, AddressMode.Impl), new(OpCode.ORA, AddressMode.X_Ind), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.SLO, AddressMode.Ind, true),
            new(OpCode.NOP, AddressMode.Zpg, true), new(OpCode.ORA, AddressMode.Zpg), new(OpCode.ASL, AddressMode.Zpg), new(OpCode.SLO, AddressMode.Zpg, true),
            new(OpCode.PHP, AddressMode.Impl), new(OpCode.ORA, AddressMode.Imd), new(OpCode.ASL, AddressMode.A), new(OpCode.ANC, AddressMode.Imd, true),
            new(OpCode.NOP, AddressMode.Abs, true), new(OpCode.ORA, AddressMode.Abs), new(OpCode.ASL, AddressMode.Abs), new(OpCode.SLO, AddressMode.Abs),

            new(OpCode.BPL, AddressMode.Rel), new(OpCode.ORA, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.SLO, AddressMode.Ind_Y, true),
            new(OpCode.NOP, AddressMode.Zpg_X, true), new(OpCode.ORA, AddressMode.Zpg_X), new(OpCode.ASL, AddressMode.Zpg_X), new(OpCode.SLO, AddressMode.Zpg_X, true),
            new(OpCode.CLC, AddressMode.Impl), new(OpCode.ORA, AddressMode.Abs_Y), new (OpCode.NOP, AddressMode.Impl, true), new(OpCode.SLO, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X), new(OpCode.ORA,AddressMode.Abs_X), new(OpCode.ASL, AddressMode.Abs_X), new(OpCode.SLO, AddressMode.Abs, true),

            new(OpCode.JSR, AddressMode.Abs), new(OpCode.AND, AddressMode.X_Ind), new(OpCode.JAM, AddressMode.NA, false), new(OpCode.RLA, AddressMode.X_Ind, true),
            new(OpCode.BIT, AddressMode.Zpg), new(OpCode.AND, AddressMode.Zpg), new(OpCode.ROL, AddressMode.Zpg), new(OpCode.RLA, AddressMode.Zpg, true),
            new(OpCode.PLP, AddressMode.Impl), new(OpCode.AND, AddressMode.Imd), new(OpCode.ROL, AddressMode.A), new(OpCode.ANC, AddressMode.Imd, true),
            new(OpCode.BIT, AddressMode.Abs), new(OpCode.AND, AddressMode.Abs), new(OpCode.ROL, AddressMode.Abs), new Instruction(OpCode.RLA, AddressMode.Abs, true),

            new(OpCode.BMI, AddressMode.Rel), new(OpCode.AND, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new Instruction(OpCode.RLA, AddressMode.X_Ind, true),
            new(OpCode.NOP, AddressMode.Zpg_X, true), new(OpCode.AND, AddressMode.Zpg_X), new(OpCode.ROL, AddressMode.Zpg_X), new(OpCode.RLA, AddressMode.Zpg_X, true),
            new(OpCode.SEC, AddressMode.Impl), new(OpCode.AND, AddressMode.Abs_Y), new(OpCode.NOP, AddressMode.Impl, true), new(OpCode.RLA, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X), new(OpCode.AND, AddressMode.Abs_X), new(OpCode.ROL, AddressMode.Abs_X), new(OpCode.RLA, AddressMode.Abs_X, true),

            new(OpCode.RTI, AddressMode.Impl), new(OpCode.EOR, AddressMode.X_Ind), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.SRE, AddressMode.X_Ind, true),
            new(OpCode.NOP, AddressMode.Zpg, true), new(OpCode.EOR, AddressMode.Zpg), new(OpCode.LSR, AddressMode.Zpg), new(OpCode.SRE, AddressMode.Zpg),
            new(OpCode.PHA, AddressMode.Impl), new(OpCode.EOR, AddressMode.Imd), new(OpCode.LSR, AddressMode.A), new(OpCode.ALR, AddressMode.Imd, true),
            new(OpCode.JMP, AddressMode.Abs), new(OpCode.EOR, AddressMode.Abs), new(OpCode.LSR, AddressMode.Abs), new(OpCode.SRE, AddressMode.Abs),

            new(OpCode.BVC, AddressMode.Rel), new(OpCode.EOR, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.SRE, AddressMode.Ind_Y, true),
            new(OpCode.NOP, AddressMode.Zpg_X), new(OpCode.EOR, AddressMode.Zpg_X), new(OpCode.LSR, AddressMode.Zpg_X), new(OpCode.SRE, AddressMode.Zpg_X, true),
            new(OpCode.CLI, AddressMode.Impl), new(OpCode.EOR, AddressMode.Abs_Y), new(OpCode.NOP, AddressMode.Impl, true), new(OpCode.SRE, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X, true), new(OpCode.EOR, AddressMode.Abs_X), new(OpCode.LSR, AddressMode.Abs_X), new(OpCode.SRE, AddressMode.Abs_X, true),

            new(OpCode.RTS, AddressMode.Impl), new(OpCode.ADC, AddressMode.X_Ind), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.RRA, AddressMode.X_Ind, true),
            new(OpCode.NOP, AddressMode.Zpg, true), new(OpCode.ADC, AddressMode.Zpg), new(OpCode.ROR, AddressMode.Zpg), new(OpCode.RRA, AddressMode.Zpg, true),
            new(OpCode.PLA, AddressMode.Impl), new(OpCode.ADC, AddressMode.Imd), new(OpCode.ROR, AddressMode.A), new(OpCode.ARR, AddressMode.Imd, true),
            new(OpCode.JMP, AddressMode.Ind), new(OpCode.ADC, AddressMode.Abs), new(OpCode.ROR, AddressMode.Abs), new(OpCode.RRA, AddressMode.Abs, true),

            new(OpCode.BVS, AddressMode.Rel), new(OpCode.ADC, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, false), new(OpCode.RRA, AddressMode.Ind_Y, true),
            new(OpCode.NOP, AddressMode.Zpg_X, true), new(OpCode.ADC, AddressMode.Zpg_X), new(OpCode.ROR, AddressMode.Zpg_X), new(OpCode.RRA, AddressMode.Zpg_X, true),
            new(OpCode.SEI, AddressMode.Impl), new(OpCode.ADC, AddressMode.Abs_Y), new(OpCode.NOP, AddressMode.Impl, true), new(OpCode.RRA, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X, true), new(OpCode.ADC, AddressMode.Abs_X), new(OpCode.ROR, AddressMode.Abs_X), new(OpCode.RRA, AddressMode.Abs_X, true),

            new(OpCode.NOP, AddressMode.Imd, true), new(OpCode.STA, AddressMode.X_Ind), new(OpCode.NOP, AddressMode.Imd, true), new(OpCode.SAX, AddressMode.X_Ind),
            new(OpCode.STY, AddressMode.Zpg), new(OpCode.STA, AddressMode.Zpg), new(OpCode.STX, AddressMode.Zpg), new(OpCode.SAX, AddressMode.Zpg, true),
            new(OpCode.DEY, AddressMode.Impl), new(OpCode.NOP, AddressMode.Imd, true), new(OpCode.TXA, AddressMode.Impl), new(OpCode.ANE, AddressMode.Imd, true),
            new(OpCode.STY, AddressMode.Abs), new(OpCode.STA, AddressMode.Abs), new(OpCode.STX, AddressMode.Abs), new(OpCode.SAX, AddressMode.Abs, true),

            new(OpCode.BCC, AddressMode.Rel), new(OpCode.STA, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.SHA, AddressMode.Ind_Y, true),
            new(OpCode.STY, AddressMode.Zpg_X), new(OpCode.STA, AddressMode.Zpg_X), new(OpCode.STX, AddressMode.Zpg_Y), new(OpCode.SAX, AddressMode.Zpg_Y, true),
            new(OpCode.TYA, AddressMode.Impl), new(OpCode.STA, AddressMode.Abs_Y), new(OpCode.TXS, AddressMode.Impl), new(OpCode.TAS, AddressMode.Abs_Y, true),
            new(OpCode.SHY, AddressMode.Abs_X, true), new(OpCode.STA, AddressMode.Abs_X), new(OpCode.SHX, AddressMode.Abs_Y, true), new(OpCode.SHA, AddressMode.Abs_Y, true),

            new(OpCode.LDY, AddressMode.Imd), new(OpCode.LDA, AddressMode.X_Ind), new(OpCode.LDX, AddressMode.Imd), new(OpCode.LAX, AddressMode.X_Ind, true),
            new(OpCode.LDY, AddressMode.Zpg), new(OpCode.LDA,AddressMode.Zpg), new(OpCode.LDX, AddressMode.Zpg), new(OpCode.LAX, AddressMode.Zpg, true),
            new(OpCode.TAY, AddressMode.Impl), new(OpCode.LDA, AddressMode.Imd), new(OpCode.TAX, AddressMode.Impl), new(OpCode.LAX, AddressMode.Imd, true),
            new(OpCode.LDY, AddressMode.Abs), new(OpCode.LDA, AddressMode.Abs), new(OpCode.LDX, AddressMode.Abs), new(OpCode.LAX, AddressMode.Abs, true),

            new(OpCode.BCS, AddressMode.Rel), new(OpCode.LDA, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.LAX, AddressMode.Ind_Y, true),
            new(OpCode.LDY, AddressMode.Zpg_X), new(OpCode.LDA, AddressMode.Zpg_X), new(OpCode.LDX, AddressMode.Zpg_Y), new(OpCode.LAX, AddressMode.Zpg_Y, true),
            new(OpCode.CLV, AddressMode.Impl), new(OpCode.LDA, AddressMode.Abs_Y), new(OpCode.TSX, AddressMode.Impl), new(OpCode.LAS, AddressMode.Abs_Y, true),
            new(OpCode.LDY, AddressMode.Abs_X), new(OpCode.LDA, AddressMode.Abs_X), new(OpCode.LDX, AddressMode.Abs_Y), new(OpCode.LAX, AddressMode.Abs_Y, true),

            new(OpCode.CPY, AddressMode.Imd), new(OpCode.CMP, AddressMode.X_Ind), new(OpCode.NOP, AddressMode.Imd, true), new(OpCode.DCP, AddressMode.X_Ind, true),
            new(OpCode.CPY, AddressMode.Zpg), new(OpCode.CMP, AddressMode.Zpg), new(OpCode.DEC, AddressMode.Zpg), new(OpCode.DCP, AddressMode.Zpg, true),
            new(OpCode.INY, AddressMode.Impl), new(OpCode.CMP, AddressMode.Imd), new(OpCode.DEX, AddressMode.Impl), new(OpCode.SBX, AddressMode.Imd, true),
            new(OpCode.CPY, AddressMode.Abs), new(OpCode.CMP, AddressMode.Abs), new(OpCode.DEC, AddressMode.Abs), new(OpCode.DCP, AddressMode.Abs, true),

            new(OpCode.BNE, AddressMode.Rel), new(OpCode.CMP, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.DCP, AddressMode.Ind_Y, true),
            new(OpCode.NOP, AddressMode.Zpg_X, true), new(OpCode.CMP, AddressMode.Zpg_X), new(OpCode.DEC, AddressMode.Zpg_X), new(OpCode.NOP, AddressMode.Impl, true),
            new(OpCode.CLD, AddressMode.Impl), new(OpCode.CMP, AddressMode.Abs_Y), new(OpCode.NOP, AddressMode.Impl, true), new(OpCode.DCP, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X, true), new(OpCode.CMP, AddressMode.Abs_X), new(OpCode.DEC, AddressMode.Abs_X), new(OpCode.DCP, AddressMode.Abs_X, true),

            new(OpCode.CPX, AddressMode.Imd), new(OpCode.SBC, AddressMode.X_Ind), new(OpCode.NOP, AddressMode.Imd, true), new(OpCode.ISC, AddressMode.X_Ind, true),
            new(OpCode.CPX, AddressMode.Zpg), new(OpCode.SBC, AddressMode.Zpg), new(OpCode.INC, AddressMode.Zpg), new(OpCode.ISC, AddressMode.Zpg, true),
            new(OpCode.INX, AddressMode.Impl), new(OpCode.SBC, AddressMode.Imd), new(OpCode.NOP, AddressMode.Impl), new(OpCode.USBC, AddressMode.Imd, true),
            new(OpCode.CPX, AddressMode.Abs), new(OpCode.SBC, AddressMode.Abs), new(OpCode.INC, AddressMode.Abs), new(OpCode.ISC, AddressMode.Abs, true),

            new(OpCode.BEQ, AddressMode.Rel), new(OpCode.SBC, AddressMode.Ind_Y), new(OpCode.JAM, AddressMode.NA, true), new(OpCode.ISC, AddressMode.Ind_Y, true),
            new(OpCode.NOP, AddressMode.Zpg_X, true), new(OpCode.SBC, AddressMode.Zpg_X), new(OpCode.INC, AddressMode.Zpg_X), new(OpCode.ISC, AddressMode.Zpg_X, true),
            new(OpCode.SED, AddressMode.Impl), new(OpCode.SBC, AddressMode.Abs_Y), new(OpCode.NOP, AddressMode.Impl, true), new(OpCode.ISC, AddressMode.Abs_Y, true),
            new(OpCode.NOP, AddressMode.Abs_X, true), new(OpCode.SBC, AddressMode.Abs_X), new(OpCode.INC, AddressMode.Abs_X), new(OpCode.ISC, AddressMode.Abs_X, true),
        };

        public ulong TickCounter = 0;

        public Registers _registers;
        private Bus _bus;
        private bool _illegalOpCodes = false;
        private bool _decimalFlagOperates = true;

        public MOS6502(bool illegal = false, bool decimalFlags = true)
        {
            _illegalOpCodes = illegal;
            _decimalFlagOperates = decimalFlags;
            _registers = new Registers();
        }

        public MOS6502(Bus bus, bool illegal = false, bool decimalFlags = true) : this(illegal, decimalFlags)
        {
            ConnectBus(bus);
        }

        public void ConnectBus(Bus bus)
        {
            if(_bus is null)
            {
                _bus = bus;
            }
        }

        private byte FetchByte()
        {
            byte val = _bus.GetAtAddress(_registers.PC);
            _registers.PC++;
            TickCounter++;
            return val;
        }

        private ushort FetchWord()
        {
            ushort low = FetchByte();
            ushort high = FetchByte();

            return (ushort)((high << 8) + low);
        }

        private byte ReadByte(ushort address)
        {
            byte val = _bus.GetAtAddress(address);
            TickCounter++;
            return val;
        }

        private void SetByte(ushort address, byte val)
        {
            _bus.PutAtAddress(address, val);
            TickCounter++;
        }

        private ushort ReadWord(ushort address, bool pageRollover = false)
        {
            ushort low = ReadByte(address);

            var address2 = (ushort)(address + 1);
            if (pageRollover)
                address2 = (ushort)(address2 % 256);
            ushort high = ReadByte(address2);

            return (ushort)((high << 8) + low);
        }

        private void ProcessInstruction()
        {
            ushort code = FetchByte();

            var instruction = _instructionSet[code];
            if (instruction.illegal && !_illegalOpCodes)
                throw new Exception("Illegal Op Codes are not supported.");

            RunInstruction(instruction.opCode, instruction.addressMode);
        }

        public void RunInstruction(OpCode opCode, AddressMode addressMode)
        {
            switch (opCode)
            {
                case OpCode.LDA:
                    RunLDA(addressMode);
                    break;
                case OpCode.LDX:
                    RunLDX(addressMode);
                    break;
                case OpCode.LDY:
                    RunLDY(addressMode);
                    break;
                case OpCode.ADC:
                    RunADC(addressMode);
                    break;
                case OpCode.AND:
                    RunAND(addressMode);
                    break;
                case OpCode.ASL:
                    RunASL(addressMode);
                    break;
                case OpCode.BCC:
                    RunBCC(addressMode);
                    break;
                case OpCode.BCS:
                    RunBCS(addressMode);
                    break;
                case OpCode.BEQ:
                    RunBEQ(addressMode);
                    break;
                case OpCode.BIT:
                    RunBIT(addressMode);
                    break;
                case OpCode.BMI:
                    RunBMI(addressMode);
                    break;
                case OpCode.BNE:
                    RunBNE(addressMode);
                    break;
                case OpCode.BPL:
                    RunBPL(addressMode);
                    break;
                case OpCode.BRK:
                    RunBRK(addressMode);
                    break;
                case OpCode.BVC:
                    RunBVC(addressMode);
                    break;
                case OpCode.BVS:
                    RunBVS(addressMode);
                    break;
                case OpCode.CLC:
                    RunCLC(addressMode);
                    break;
                case OpCode.CLD:
                    RunCLD(addressMode);
                    break;
                case OpCode.CLI:
                    RunCLI(addressMode);
                    break;
                case OpCode.CLV:
                    RunCLV(addressMode);
                    break;
                case OpCode.CMP:
                    RunCMP(addressMode);
                    break;
                case OpCode.CPX:
                    RunCPX(addressMode);
                    break;
                case OpCode.CPY:
                    RunCPY(addressMode);
                    break;
                case OpCode.DEC:
                    RunDEC(addressMode);
                    break;
                case OpCode.DEX:
                    RunDEX(addressMode);
                    break;
                case OpCode.DEY:
                    RunDEY(addressMode);
                    break;
                case OpCode.EOR:
                    RunEOR(addressMode);
                    break;
                case OpCode.INC:
                    RunINC(addressMode);
                    break;
                case OpCode.INX:
                    RunINX(addressMode);
                    break;
                case OpCode.INY:
                    RunINY(addressMode);
                    break;
                case OpCode.JMP:
                    RunJMP(addressMode);
                    break;
                case OpCode.JSR:
                    RunJSR(addressMode);
                    break;
                case OpCode.LSR:
                    RunLSR(addressMode);
                    break;
                case OpCode.NOP:
                    RunNOP(addressMode);
                    break;
                case OpCode.ORA:
                    RunORA(addressMode);
                    break;
                case OpCode.PHA:
                    RunPHA(addressMode);
                    break;
                case OpCode.PHP:
                    RunPHP(addressMode);
                    break;
                case OpCode.PLA:
                    RunPLA(addressMode);
                    break;
                case OpCode.PLP:
                    RunPLP(addressMode);
                    break;
                case OpCode.RTI:
                    RunRTI(addressMode);
                    break;
                case OpCode.RTS:
                    RunRTS(addressMode);
                    break;
                case OpCode.ROL:
                    RunROL(addressMode);
                    break;
                case OpCode.ROR:
                    RunROR(addressMode);
                    break;
                case OpCode.SBC:
                    RunSBC(addressMode);
                    break;
                case OpCode.SEC:
                    RunSEC(addressMode);
                    break;
                case OpCode.SED:
                    RunSED(addressMode);
                    break;
                case OpCode.SEI:
                    RunSEI(addressMode);
                    break;
                case OpCode.STA:
                    RunSTA(addressMode);
                    break;
                case OpCode.STX:
                    RunSTX(addressMode);
                    break;
                case OpCode.STY:
                    RunSTY(addressMode);
                    break;
                case OpCode.TAX:
                    RunTAX(addressMode);
                    break;
                case OpCode.TAY:
                    RunTAY(addressMode);
                    break;
                case OpCode.TSX:
                    RunTSX(addressMode);
                    break;
                case OpCode.TXA:
                    RunTXA(addressMode);
                    break;
                case OpCode.TXS:
                    RunTXS(addressMode);
                    break;
                case OpCode.TYA:
                    RunTYA(addressMode);
                    break;
            }
        }

        private byte Add(byte left, byte right)
        {
            TickCounter++;
            return (byte)(left + right);
        }

        private void PushStack(byte val)
        {
            SetByte((ushort)(0x0100 | (_registers.SP)), val);
            _registers.SP -= 1;
        }

        private byte PopStack()
        {
            _registers.SP += 1;
            var val = ReadByte((ushort)(0x0100 | _registers.SP));
            return val;
        }

        private void PushStatus(bool hardware = false)
        {
            var ign = _registers.StatusFlags.Ignored;
            var brk = _registers.StatusFlags.Break;

            _registers.StatusFlags.Ignored = 1;
            _registers.StatusFlags.Break = 1;

            PushStack(_registers.StatusFlags.ToByte());

            _registers.StatusFlags.Ignored = ign;
            _registers.StatusFlags.Break = brk;
        }

        private void PopStatus()
        {
            var val = PopStack();

            _registers.StatusFlags = new(val);
            _registers.StatusFlags.Ignored = 1;
            _registers.StatusFlags.Break = 0;
        }

        private sbyte Get2sCompliment(byte val)
        {
            if (IsNegative(val))
            {
                return (sbyte)-(~val + 1);
            }
            else
            {
                return (sbyte)val;
            }
        }

        private byte Read(AddressMode mode)
        {
            switch (mode)
            {
                case AddressMode.Impl:
                    {
                        return 0;
                    }
                case AddressMode.A:
                    {
                        return _registers.A;
                    }
                case AddressMode.Imd:
                    {
                        return FetchByte();
                    }
                case AddressMode.Zpg:
                    {
                        var address = FetchByte();
                        return ReadByte(address);
                    }
                case AddressMode.Zpg_X:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.X);
                        return ReadByte(address);
                    }
                case AddressMode.Zpg_Y:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.Y);
                        return ReadByte(address);
                    }
                case AddressMode.Abs:
                    {
                        var address = FetchWord();
                        return ReadByte(address);
                    }
                case AddressMode.Abs_X:
                    {
                        var start = FetchWord();
                        if (start % 256 + _registers.X > 255)
                            TickCounter++;
                        ushort address = (ushort)(start + _registers.X);
                        return ReadByte(address);
                    }
                case AddressMode.Abs_Y:
                    {
                        var start = FetchWord();
                        if (start % 256 + _registers.Y > 255)
                            TickCounter++;
                        ushort address = (ushort)(start + _registers.Y);
                        return ReadByte(address);
                    }
                case AddressMode.X_Ind:
                    {
                        var start = FetchByte();
                        ushort tableaddress = (ushort)(Add(start, _registers.X) % 256);
                        var address = ReadWord(tableaddress, true);
                        return ReadByte(address);
                    }
                case AddressMode.Ind_Y:
                    {
                        var start = FetchByte();
                        var tableaddress = ReadWord(start, true);
                        if (tableaddress % 256 + _registers.Y > 255)
                            TickCounter++;
                        var address = (ushort)(tableaddress + _registers.Y);
                        return ReadByte(address);
                    }
                default:
                    throw new NotSupportedException("Address node not defined.");

            }
        }

        private ushort ReadAddress(AddressMode mode)
        {
            switch (mode)
            {
                case AddressMode.Zpg:
                    {
                        var address = FetchByte();
                        return address;
                    }
                case AddressMode.Zpg_X:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.X);
                        return address;
                    }
                case AddressMode.Zpg_Y:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.Y);
                        return address;
                    }
                case AddressMode.Abs:
                    {
                        var address = FetchWord();
                        return address;
                    }
                case AddressMode.Abs_X:
                    {
                        var start = FetchWord();
                        //if (start % 256 + _registers.X > 255)
                            TickCounter++;
                        ushort address = (ushort)(start + _registers.X);
                        return address;
                    }
                case AddressMode.Abs_Y:
                    {
                        var start = FetchWord();
                        //if (start % 256 + _registers.Y > 255)
                            TickCounter++;
                        ushort address = (ushort)(start + _registers.Y);
                        return address;
                    }
                case AddressMode.X_Ind:
                    {
                        var start = FetchByte();
                        ushort tableaddress = (ushort)(Add(start, _registers.X) % 256);
                        var address = ReadWord(tableaddress, true);
                        return address;
                    }
                case AddressMode.Ind_Y:
                    {
                        var start = FetchByte();
                        var tableaddress = ReadWord(start, true);
                        //if (tableaddress % 256 + _registers.Y > 255)
                            TickCounter++;
                        var address = (ushort)(tableaddress + _registers.Y);
                        return address;
                    }
            }

            return 0;
        }

        private void Overwrite(AddressMode mode, Func<byte, byte> overrideFunc)
        {
            switch (mode)
            {
                case AddressMode.A:
                    {
                        var val = _registers.A;
                        _registers.A = overrideFunc(val);
                        break;
                    }
                case AddressMode.Zpg:
                    {
                        var address = FetchByte();
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Zpg_X:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.X);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Zpg_Y:
                    {
                        var start = FetchByte();
                        var address = Add(start, _registers.Y);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Abs:
                    {
                        var address = FetchWord();
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Abs_X:
                    {
                        var start = FetchWord();
                        TickCounter++;
                        ushort address = (ushort)(start + _registers.X);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Abs_Y:
                    {
                        var start = FetchWord();
                        if (start % 256 + _registers.Y > 255)
                            TickCounter++;
                        ushort address = (ushort)(start + _registers.Y);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.X_Ind:
                    {
                        var start = FetchByte();
                        ushort tableaddress = (ushort)(Add(start, _registers.X) % 256);
                        var address = ReadWord(tableaddress, true);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                case AddressMode.Ind_Y:
                    {
                        var start = FetchByte();
                        var tableaddress = ReadWord(start, true);
                        if (tableaddress % 256 + _registers.Y > 255)
                            TickCounter++;
                        var address = (ushort)(tableaddress + _registers.Y);
                        var val = ReadByte(address);
                        SetByte(address, overrideFunc(val));
                        break;
                    }
                default:
                    throw new NotSupportedException("Address node not defined.");

            }
        }

        private void SetZeroFlag(byte value)
        {
            _registers.StatusFlags.Zero = (byte)(value == 0 ? 1 : 0);
        }

        private bool IsNegative(byte value)
        {
            return (value & 0x80) > 0;
        }

        private void SetNegativeFlag(byte value)
        {
            _registers.StatusFlags.Negative = (byte)(IsNegative(value) ? 1 : 0);
        }

        private void SetCarryFlag(ushort result)
        {
            _registers.StatusFlags.Carry = (byte)(result > 0xFF ? 1 : 0);
        }

        private void SetOverflowFlag(byte start, byte added, byte result)
        {
            _registers.StatusFlags.Overflow = (byte)((~(start ^ added) & (start ^ result) & 0x80 ) > 0 ? 1 : 0);
        }

        private void AddWithFlags(byte value)
        {
            if (_registers.StatusFlags.Decimal > 0 && _decimalFlagOperates)
            {
                var newValue = (_registers.A & 0xF) + (value & 0xF) + _registers.StatusFlags.Carry;

                if (newValue > 0x09)
                    newValue += 0x6;

                newValue = (_registers.A & 0xF0) + (value & 0xF0) + (newValue > 0x9 ? 0x10 : 0) + (newValue & 0xF);

                SetOverflowFlag(_registers.A, value, (byte)newValue);
                SetNegativeFlag((byte)newValue);

                if (newValue > 0x9F)
                {
                    newValue += 0x60;
                }

                SetZeroFlag((byte)(value + _registers.A + _registers.StatusFlags.Carry));
                SetCarryFlag((ushort)newValue);

                _registers.A = (byte)newValue;
            }
            else
            {
                var newValue = (ushort)(_registers.A + value + _registers.StatusFlags.Carry);

                SetOverflowFlag(_registers.A, value, (byte)newValue);
                SetCarryFlag(newValue);

                _registers.A = (byte)newValue;

                SetZeroFlag(_registers.A);
                SetNegativeFlag(_registers.A);
            }
        }

        private void SubWithFlags(byte value)
        {
            value = (byte)~value;
            if (_registers.StatusFlags.Decimal > 0 && _decimalFlagOperates)
            {
                var newValue = (_registers.A & 0xF) + (value & 0xF) + _registers.StatusFlags.Carry;

                if (newValue <= 0x0F)
                    newValue -= 0x6;

                newValue = (_registers.A & 0xF0) + (value & 0xF0) + (newValue > 0x9 ? 0x10 : 0) + (newValue & 0xF);

                SetOverflowFlag(_registers.A, value, (byte)newValue);

                SetNegativeFlag((byte)newValue);

                SetZeroFlag((byte)(value + _registers.A + _registers.StatusFlags.Carry));
                
                SetCarryFlag((ushort)newValue);

                if (newValue <= 0xFF)
                {
                    newValue -= 0x60;
                }


                _registers.A = (byte)newValue;
            }
            else
            {
                var newValue = (ushort)(_registers.A + value + _registers.StatusFlags.Carry);

                SetOverflowFlag(_registers.A, value, (byte)newValue);
                SetCarryFlag(newValue);

                _registers.A = (byte)newValue;

                SetZeroFlag(_registers.A);
                SetNegativeFlag(_registers.A);
            }
        }

        private void RunADC(AddressMode addressMode)
        {
            var value = (byte)Read(addressMode);
            AddWithFlags(value);
        }

        private void RunAND(AddressMode addressMode)
        {
            var value = (byte)Read(addressMode);

            _registers.A = (byte)(_registers.A & value);

            SetZeroFlag(_registers.A);
            SetNegativeFlag(_registers.A);
        }

        private byte ASL(byte val)
        {
            _registers.StatusFlags.Carry = (byte)(((val & 0b10000000) > 0) ? 1 : 0);

            byte newVal = (byte)(val << 1);
            
            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);
            return newVal;
        }

        private void RunASL(AddressMode addressMode)
        {
            Overwrite(addressMode, ASL);
            TickCounter++;
        }

        private void RunBranch(bool branch, AddressMode addressMode)
        {
            var address = Read(addressMode);

            if (branch)
            {
                var startingPage = _registers.PC & 0xFF00;
                var newPage = address & 0xFF00;

                _registers.PC = address;

                TickCounter++;

                if (newPage != startingPage)
                    TickCounter++;
            }
        }

        private void RunBCC(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Carry == 0, addressMode);
        }

        private void RunBCS(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Carry == 1, addressMode);
        }

        private void RunBEQ(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Zero == 1, addressMode);
        }

        private void RunBIT(AddressMode addressMode)
        {
            var readVaL = (byte)Read(addressMode);
            var val = (byte)(_registers.A & readVaL);
            SetZeroFlag(val);

            SetNegativeFlag(readVaL);
            _registers.StatusFlags.Overflow = (byte)(((readVaL & 0b01000000) > 0) ? 1 : 0);
        }

        private void RunBMI(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Negative == 1, addressMode);
        }

        private void RunBNE(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Zero == 0, addressMode);
        }

        private void RunBPL(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Negative == 0, addressMode);
        }

        private void RunBRK(AddressMode addressMode)
        {
            var counter = _registers.PC;

            _registers.StatusFlags.Break = 1;
            var status = _registers.StatusFlags.ToByte();

            FetchByte();

            PushStack((byte)(counter & 0x00FF));
            PushStack((byte)((counter & 0xFF00) >> 8));

            PushStatus(true);

            var address = ReadWord(0xFFFE);

            _registers.PC = address;
            _registers.StatusFlags.Break = 0;

        }

        private void RunBVC(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Overflow == 0, addressMode);
        }

        private void RunBVS(AddressMode addressMode)
        {
            RunBranch(_registers.StatusFlags.Overflow == 1, addressMode);
        }

        private void RunCLC(AddressMode addressMode)
        {
            TickCounter++;
            _registers.StatusFlags.Carry = 0;
        }

        private void RunCLD(AddressMode addressMode)
        {
            TickCounter++;
            _registers.StatusFlags.Decimal = 0;
        }

        private void RunCLI(AddressMode addressMode)
        {
            TickCounter++;
            _registers.StatusFlags.Interrupt = 0;
        }

        private void RunCLV(AddressMode addressMode)
        {
            TickCounter++;
            _registers.StatusFlags.Overflow = 0;
        }

        private void CMP(byte val, byte mem)
        {
            _registers.StatusFlags.Carry = (byte)(val >= mem ? 1 : 0);
            _registers.StatusFlags.Zero = (byte)(val == mem ? 1 : 0);
            _registers.StatusFlags.Negative = (byte)(IsNegative((byte)(val - mem)) ? 1 : 0);
        }

        private void RunCMP(AddressMode addressMode)
        {
            CMP(_registers.A, (byte)Read(addressMode));
        }

        private void RunCPX(AddressMode addressMode)
        {
            CMP(_registers.X, (byte)Read(addressMode));
        }

        private void RunCPY(AddressMode addressMode)
        {
            CMP(_registers.Y, (byte)Read(addressMode));
        }

        private byte Decrement(byte value)
        {
            var newVal = (byte)(value - 1);
            TickCounter++;

            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);

            return newVal;
        }

        private void RunDEC(AddressMode addressMode)
        {
            Overwrite(addressMode, Decrement);
        }

        private void RunDEX(AddressMode addressMode)
        {
            _registers.X = Decrement(_registers.X);
        }

        private void RunDEY(AddressMode addressMode)
        {
            _registers.Y = Decrement(_registers.Y);
        }

        private void RunEOR(AddressMode addressMode)
        {
            byte value = (byte)Read(addressMode);
            byte newValue = (byte)(_registers.A ^ value);

            SetNegativeFlag(newValue);
            SetZeroFlag(newValue);

            _registers.A = newValue;
        }

        private byte Increment(byte value)
        {
            var newVal = (byte)(value + 1);
            TickCounter++;

            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);

            return newVal;
        }

        private void RunINC(AddressMode addressMode)
        {
            Overwrite(addressMode, Increment);
        }

        private void RunINX(AddressMode addressMode)
        {
            _registers.X = Increment(_registers.X);
        }

        private void RunINY(AddressMode addressMode)
        {
            _registers.Y = Increment(_registers.Y);
        }

        private void RunJMP(AddressMode addressMode)
        {
            var address = ReadAddress(addressMode);

            _registers.PC = address;
        }

        private void RunJSR(AddressMode addressMode)
        {
            var address = ReadAddress(addressMode);

            var counter = _registers.PC - 1;

            PushStack((byte)((counter & 0xFF00) >> 8));
            PushStack((byte)(counter & 0x00FF));

            TickCounter++;

            _registers.PC = address;
        }

        private void RunLDA(AddressMode addressMode)
        {
            _registers.A = (byte)Read(addressMode);

            SetZeroFlag(_registers.A);
            SetNegativeFlag(_registers.A);
        }

        private void RunLDX(AddressMode addressMode)
        {
            _registers.X = (byte)Read(addressMode);

            SetZeroFlag(_registers.X);
            SetNegativeFlag(_registers.X);
        }

        private void RunLDY(AddressMode addressMode)
        {
            _registers.Y = (byte)Read(addressMode);

            SetZeroFlag(_registers.Y);
            SetNegativeFlag(_registers.Y);
        }

        private void RunSBC(AddressMode addressMode)
        {
            var value = (byte)Read(addressMode);
            SubWithFlags((byte)(value));
        }

        private byte LSR(byte val)
        {
            _registers.StatusFlags.Carry = (byte)(((val & 0b00000001) > 0) ? 1 : 0);

            byte newVal = (byte)(val >> 1);

            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);
            return newVal;
        }

        private void RunLSR(AddressMode addressMode)
        {
            Overwrite(addressMode, LSR);
            TickCounter++;
        }

        private void RunNOP(AddressMode addressMode)
        {
            TickCounter++;
        }

        private void RunORA(AddressMode addressMode)
        {
            byte value = (byte)Read(addressMode);
            byte newValue = (byte)(_registers.A | value);

            SetZeroFlag((byte)(newValue));
            SetNegativeFlag((byte)(newValue));

            _registers.A = (byte)newValue;
        }

        private void RunPHA(AddressMode addressMode)
        {
            PushStack(_registers.A);

            TickCounter++;
        }

        private void RunPHP(AddressMode addressMode)
        {
            PushStatus();
            TickCounter++;
        }

        private void RunPLA(AddressMode addressMode)
        {
            var val = PopStack();

            _registers.A = (byte)val;

            SetNegativeFlag(_registers.A);
            SetZeroFlag(_registers.A);
            TickCounter++;
            TickCounter++;
        }


        private void RunPLP(AddressMode addressMode)
        {
            PopStatus();
            TickCounter++;
            TickCounter++;
        }

        private byte ROL(byte val)
        {
            var carry = _registers.StatusFlags.Carry;
            _registers.StatusFlags.Carry = (byte)(((val & 0b10000000) > 0) ? 1 : 0);

            byte newVal = (byte)((val << 1) + carry);

            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);
            return newVal;
        }

        private void RunROL(AddressMode addressMode)
        {
            Overwrite(addressMode, ROL);
            TickCounter++;
        }

        private byte ROR(byte val)
        {
            var carry = _registers.StatusFlags.Carry;
            _registers.StatusFlags.Carry = (byte)(((val & 0b00000001) > 0) ? 1 : 0);

            byte newVal = (byte)((val >> 1) + carry * 0b10000000);

            SetZeroFlag(newVal);
            SetNegativeFlag(newVal);
            return newVal;
        }

        private void RunROR(AddressMode addressMode)
        {
            Overwrite(addressMode, ROR);
            TickCounter++;
        }

        private void RunRTI(AddressMode addressMode)
        {
            PopStatus();

            ushort low = PopStack();
            ushort high = PopStack();

            ushort pc = (ushort)((high << 8) + low);
            _registers.PC = pc;

            TickCounter++;
            TickCounter++;
        }

        private void RunRTS(AddressMode addressMode)
        {
            ushort low = PopStack();
            ushort high = PopStack();

            ushort pc = (ushort)((high << 8) + low);
            _registers.PC = (ushort)(pc + 1);

            TickCounter++;
            TickCounter++;
            TickCounter++;
        }

        private void RunSEC(AddressMode addressMode)
        {
            _registers.StatusFlags.Carry = 1;
            TickCounter++;
        }

        private void RunSED(AddressMode addressMode)
        {
            _registers.StatusFlags.Decimal = 1;
            TickCounter++;
        }

        private void RunSEI(AddressMode addressMode)
        {
            _registers.StatusFlags.Interrupt = 1;
            TickCounter++;
        }

        private void RunSTA(AddressMode addressMode)
        {
            SetByte(ReadAddress(addressMode), _registers.A);
        }

        private void RunSTX(AddressMode addressMode)
        {
            SetByte(ReadAddress(addressMode), _registers.X);
        }

        private void RunSTY(AddressMode addressMode)
        {
            SetByte(ReadAddress(addressMode), _registers.Y);
        }

        private void RunTAX(AddressMode addressMode)
        {
            _registers.X = _registers.A;
            TickCounter++;

            SetZeroFlag(_registers.X);
            SetNegativeFlag(_registers.X);
        }

        private void RunTAY(AddressMode addressMode)
        {
            _registers.Y = _registers.A;
            TickCounter++;

            SetZeroFlag(_registers.Y);
            SetNegativeFlag(_registers.Y);
        }

        private void RunTSX(AddressMode addressMode)
        {
            _registers.X = _registers.SP;
            TickCounter++;

            SetZeroFlag(_registers.X);
            SetNegativeFlag(_registers.X);
        }

        private void RunTXA(AddressMode addressMode)
        {
            _registers.A = _registers.X;
            TickCounter++;

            SetZeroFlag(_registers.A);
            SetNegativeFlag(_registers.A);
        }

        private void RunTXS(AddressMode addressMode)
        {
            _registers.SP = _registers.X;
            TickCounter++;
        }

        private void RunTYA(AddressMode addressMode)
        {
            _registers.A = _registers.Y;
            TickCounter++;

            SetZeroFlag(_registers.A);
            SetNegativeFlag(_registers.A);
        }

        public void SetRegister(int pc, int s, int a, int x, int y, int p)
        {
            _registers.PC = (ushort)pc;
            _registers.SP = (byte)p;
            _registers.A = (byte)a;
            _registers.X = (byte)x;
            _registers.Y = (byte)y;
            _registers.StatusFlags = new Status((byte)s);
        }

        public bool CheckRegisters(int pc, int s, int a, int x, int y, int p)
        {
            return _registers.PC == pc && _registers.SP == p && _registers.A == a && _registers.X == x && _registers.Y == y && _registers.StatusFlags.ToByte() == s;
        }

        public void Run(int cycles)
        {
            ulong goal = TickCounter + (ulong)cycles;
            int ind = 0;
            while (TickCounter < goal)
            {
                if (ind > 100)
                    break;
                ProcessInstruction();
                ind++;
            }

        }
    }
}
