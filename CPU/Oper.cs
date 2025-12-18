
namespace _65C02WPF
{
    /// <summary>
    /// Contains operations for the 65C02 CPU.
    /// </summary>
    public static class Oper
    {
        // Arithmetic Operations
        /// <summary>
        /// Add with Carry.
        /// </summary>
        public static void ADC() { }

        /// <summary>
        /// Subtract with Carry.
        /// </summary>
        public static void SBC() { }

        // Logical Operations
        /// <summary>
        /// Logical AND.
        /// </summary>
        public static void AND() { }

        /// <summary>
        /// Exclusive OR.
        /// </summary>
        public static void EOR() { }

        /// <summary>
        /// Logical OR.
        /// </summary>
        public static void ORA() { }

        // Shift and Rotate Operations
        /// <summary>
        /// Arithmetic Shift Left.
        /// </summary>
        public static void ASL() { }

        /// <summary>
        /// Logical Shift Right.
        /// </summary>
        public static void LSR() { }

        /// <summary>
        /// Rotate Left.
        /// </summary>
        public static void ROL() { }

        /// <summary>
        /// Rotate Right.
        /// </summary>
        public static void ROR() { }

        // Branch Operations
        /// <summary>
        /// Branch if Carry Clear.
        /// </summary>
        public static void BCC() { }

        /// <summary>
        /// Branch if Carry Set.
        /// </summary>
        public static void BCS() { }

        /// <summary>
        /// Branch if Equal.
        /// </summary>
        public static void BEQ() { }

        /// <summary>
        /// Branch if Minus.
        /// </summary>
        public static void BMI() { }

        /// <summary>
        /// Branch if Not Equal.
        /// </summary>
        public static void BNE() { }

        /// <summary>
        /// Branch if Plus.
        /// </summary>
        public static void BPL() { }

        /// <summary>
        /// Branch Always.
        /// </summary>
        public static void BRA() { }

        /// <summary>
        /// Break.
        /// </summary>
        public static void BRK() { }

        /// <summary>
        /// Branch if Overflow Clear.
        /// </summary>
        public static void BVC() { }

        /// <summary>
        /// Branch if Overflow Set.
        /// </summary>
        public static void BVS() { }

        // Clear Flag Operations
        /// <summary>
        /// Clear Carry Flag.
        /// </summary>
        public static void CLC() { }

        /// <summary>
        /// Clear Decimal Mode.
        /// </summary>
        public static void CLD() { }

        /// <summary>
        /// Clear Interrupt Disable.
        /// </summary>
        public static void CLI() { }

        /// <summary>
        /// Clear Overflow Flag.
        /// </summary>
        public static void CLV() { }

        // Compare Operations
        /// <summary>
        /// Compare Accumulator.
        /// </summary>
        public static void CMP() { }

        /// <summary>
        /// Compare X Register.
        /// </summary>
        public static void CPX() { }

        /// <summary>
        /// Compare Y Register.
        /// </summary>
        public static void CPY() { }

        // Increment and Decrement Operations
        /// <summary>
        /// Decrement Memory.
        /// </summary>
        public static void DEC() { }

        /// <summary>
        /// Decrement X Register.
        /// </summary>
        public static void DEX() { }

        /// <summary>
        /// Decrement Y Register.
        /// </summary>
        public static void DEY() { }

        /// <summary>
        /// Increment Memory.
        /// </summary>
        public static void INC() { }

        /// <summary>
        /// Increment X Register.
        /// </summary>
        public static void INX() { }

        /// <summary>
        /// Increment Y Register.
        /// </summary>
        public static void INY() { }

        // Jump and Call Operations
        /// <summary>
        /// Jump.
        /// </summary>
        public static void JMP() { }

        /// <summary>
        /// Jump to Subroutine.
        /// </summary>
        public static void JSR() { }

        // Load Operations
        /// <summary>
        /// Load Accumulator.
        /// </summary>
        public static void LDA() { }

        /// <summary>
        /// Load X Register.
        /// </summary>
        public static void LDX() { }

        /// <summary>
        /// Load Y Register.
        /// </summary>
        public static void LDY() { }

        // No Operation
        /// <summary>
        /// No Operation.
        /// </summary>
        public static void NOP() { }

        // Stack Operations
        /// <summary>
        /// Push Accumulator.
        /// </summary>
        public static void PHA() { }

        /// <summary>
        /// Push Processor Status.
        /// </summary>
        public static void PHP() { }

        /// <summary>
        /// Push X Register.
        /// </summary>
        public static void PHX() { }

        /// <summary>
        /// Push Y Register.
        /// </summary>
        public static void PHY() { }

        /// <summary>
        /// Pull Accumulator.
        /// </summary>
        public static void PLA() { }

        /// <summary>
        /// Pull Processor Status.
        /// </summary>
        public static void PLP() { }

        /// <summary>
        /// Pull X Register.
        /// </summary>
        public static void PLX() { }

        /// <summary>
        /// Pull Y Register.
        /// </summary>
        public static void PLY() { }

        // Return Operations
        /// <summary>
        /// Return from Interrupt.
        /// </summary>
        public static void RTI() { }

        /// <summary>
        /// Return from Subroutine.
        /// </summary>
        public static void RTS() { }

        // Set Flag Operations
        /// <summary>
        /// Set Carry Flag.
        /// </summary>
        public static void SEC() { }

        /// <summary>
        /// Set Decimal Flag.
        /// </summary>
        public static void SED() { }

        /// <summary>
        /// Set Interrupt Disable.
        /// </summary>
        public static void SEI() { }

        // Store Operations
        /// <summary>
        /// Store Accumulator.
        /// </summary>
        public static void STA() { }

        /// <summary>
        /// Store X Register.
        /// </summary>
        public static void STX() { }

        /// <summary>
        /// Store Y Register.
        /// </summary>
        public static void STY() { }

        /// <summary>
        /// Store Zero.
        /// </summary>
        public static void STZ() { }

        // Transfer Operations
        /// <summary>
        /// Transfer Accumulator to X.
        /// </summary>
        public static void TAX() { }

        /// <summary>
        /// Transfer Accumulator to Y.
        /// </summary>
        public static void TAY() { }

        /// <summary>
        /// Transfer Stack Pointer to X.
        /// </summary>
        public static void TSX() { }

        /// <summary>
        /// Transfer X to Accumulator.
        /// </summary>
        public static void TXA() { }

        /// <summary>
        /// Transfer X to Stack Pointer.
        /// </summary>
        public static void TXS() { }

        /// <summary>
        /// Transfer Y to Accumulator.
        /// </summary>
        public static void TYA() { }

        // Bit Test Operations
        /// <summary>
        /// Test Bits in Memory with Accumulator.
        /// </summary>
        public static void BIT() { }

        /// <summary>
        /// Test Bits in Memory with Accumulator.
        /// </summary>
        public static void TRB() { }

        /// <summary>
        /// Test Bits in Memory with Accumulator.
        /// </summary>
        public static void TSB() { }
    }
}
