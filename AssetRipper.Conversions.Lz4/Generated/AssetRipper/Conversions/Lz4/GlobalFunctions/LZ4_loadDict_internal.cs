using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_loadDict_internal
{
	public unsafe static int Invoke(void* LZ4_dict, void* dictionary, int dictSize, [MangledName("_ld")] int ld)
	{
		void* ptr = dictionary;
		unchecked
		{
			void* ptr2 = (byte*)ptr + dictSize;
			LZ4_resetStream.Invoke(LZ4_dict);
			((LZ4_stream_t_internal*)LZ4_dict)->currentOffset += 65536;
			if (dictSize < 8)
			{
				return 0;
			}
			if ((long)ptr2 - (long)ptr > 65536L)
			{
				ptr = (byte*)ptr2 + -65536;
			}
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = ptr;
			((LZ4_stream_t_internal*)LZ4_dict)->dictSize = (int)((long)ptr2 - (long)ptr);
			((LZ4_stream_t_internal*)LZ4_dict)->tableType = 2;
			int num = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
			while (ptr <= (byte*)ptr2 + -8)
			{
				void* intPtr = ptr;
				int num2 = 2;
				void* memPtr = intPtr;
				int num7;
				if (num2 != 3)
				{
					long num3 = LZ4_read_ARCH.Invoke(memPtr);
					int num4 = num2;
					long num5 = num3;
					int num6 = InstructionHelper.Select(num4 == 3, 13, 12);
					num7 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num5 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num6)) : ((num5 << 24) * 889523592379L >>> (int)(uint)(64 - num6)));
				}
				else
				{
					int num8 = LZ4_read32.Invoke(memPtr);
					int num9 = num2;
					int num10 = num8;
					num7 = ((num9 != 3) ? (num10 * -1640531535 >>> 20) : (num10 * -1640531535 >>> 19));
				}
				int num11 = num7;
				InlineArray4096_Int32* hashTable = &((LZ4_stream_t_internal*)LZ4_dict)->hashTable;
				int num12 = num11;
				int num13 = num;
				int num14 = 2;
				void* ptr3 = hashTable;
				int num15 = num12;
				int num16 = num13;
				switch (num14)
				{
				case 2:
					((int*)ptr3)[(uint)num15] = num16;
					break;
				case 3:
					((short*)ptr3)[(uint)num15] = (short)num16;
					break;
				}
				ptr = (byte*)ptr + 3;
				num += 3;
			}
			if (ld == 1)
			{
				ptr = ((LZ4_stream_t_internal*)LZ4_dict)->dictionary;
				num = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
				while (ptr <= (byte*)ptr2 + -8)
				{
					void* intPtr2 = ptr;
					int num17 = 2;
					void* memPtr2 = intPtr2;
					int num22;
					if (num17 != 3)
					{
						long num18 = LZ4_read_ARCH.Invoke(memPtr2);
						int num19 = num17;
						long num20 = num18;
						int num21 = InstructionHelper.Select(num19 == 3, 13, 12);
						num22 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num20 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num21)) : ((num20 << 24) * 889523592379L >>> (int)(uint)(64 - num21)));
					}
					else
					{
						int num23 = LZ4_read32.Invoke(memPtr2);
						int num24 = num17;
						int num25 = num23;
						num22 = ((num24 != 3) ? (num25 * -1640531535 >>> 20) : (num25 * -1640531535 >>> 19));
					}
					int num26 = num22;
					int num27 = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - 65536;
					InlineArray4096_Int32* hashTable2 = &((LZ4_stream_t_internal*)LZ4_dict)->hashTable;
					int num28 = num26;
					int num29 = 2;
					void* ptr4 = hashTable2;
					int num30 = num28;
					if ((uint)(num29 switch
					{
						2 => ((int*)ptr4)[(uint)num30], 
						3 => (ushort)((short*)ptr4)[(uint)num30], 
						_ => 0, 
					}) <= (uint)num27)
					{
						InlineArray4096_Int32* hashTable3 = &((LZ4_stream_t_internal*)LZ4_dict)->hashTable;
						int num31 = num26;
						int num32 = num;
						int num33 = 2;
						void* ptr5 = hashTable3;
						int num34 = num31;
						int num35 = num32;
						switch (num33)
						{
						case 2:
							((int*)ptr5)[(uint)num34] = num35;
							break;
						case 3:
							((short*)ptr5)[(uint)num34] = (short)num35;
							break;
						}
					}
					ptr = (byte*)ptr + 1;
					num++;
				}
			}
			return ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
		}
	}
}
