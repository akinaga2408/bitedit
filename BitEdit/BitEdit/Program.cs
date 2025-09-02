using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitEdit
{
    class Program
    {
        private const int BYTE_SIZE = 8;

        static void Main(string[] args)
        {
            byte inputData = 0xA5;
            int offset = 2;
            int length = 4;
            byte outputData = ReadBitField( inputData, offset, length );

            Console.WriteLine($"input ={inputData:x2}({inputData})");
            Console.WriteLine($"offset={offset}");
            Console.WriteLine($"length={length}");
            Console.WriteLine($"output={outputData:x2}({outputData})");
        }

        static private byte ReadBitField(byte inData, int offset, int length)
        {
            if ( offset >= BYTE_SIZE || length <= 0 )
            {
                return 0x00;
            }

            byte mask = CreateMask( offset, length );
            int shift = BYTE_SIZE - offset - length;

            return (byte)( ( inData & mask ) >> shift );
        }

        static private byte CreateMask(int offset, int length)
        {
            if ( offset >= BYTE_SIZE  )
            {
                return 0x00;
            }

            if ( offset + length >= BYTE_SIZE )
            {
                length = BYTE_SIZE - offset;
            }

            int mask1Shift = BYTE_SIZE - offset;
            int mask2Shift = mask1Shift - length;

            uint mask1 = ( 0x0001u << mask1Shift ) - 1;
            uint mask2 = ( 0x0001u << mask2Shift ) - 1;

            return (byte)( mask1 ^ mask2 );
        }
    }
}
