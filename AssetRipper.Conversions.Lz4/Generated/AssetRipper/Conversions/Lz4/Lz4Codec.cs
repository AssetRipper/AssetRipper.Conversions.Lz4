using AssetRipper.Conversions.Lz4.GlobalFunctions;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4;

public static partial class Lz4Codec
{
	[MangledName("??_C@_06NANONOKP@1?410?40?$AA@")]
	[DemangledName("\"1.10.0\"")]
	public static InlineArray7_SByte String
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables.String.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables.String.Value = value;
		}
	}

	[MangledName("__const.LZ4_isLittleEndian.one")]
	[DemangledName("__const.LZ4_isLittleEndian.one")]
	public static anon one
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables.one.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables.one.Value = value;
		}
	}

	public static InlineArray8_Int32 inc32table
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables.inc32table.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables.inc32table.Value = value;
		}
	}

	public static InlineArray8_Int32 dec64table
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables.dec64table.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables.dec64table.Value = value;
		}
	}

	[MangledName("__const.LZ4_isLittleEndian.one.6")]
	[DemangledName("__const.LZ4_isLittleEndian.one.6")]
	public static anon _6
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables._6.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables._6.Value = value;
		}
	}

	public static InlineArray13_cParams_t k_clTable
	{
		get
		{
			return AssetRipper.Conversions.Lz4.GlobalVariables.k_clTable.Value;
		}
		set
		{
			AssetRipper.Conversions.Lz4.GlobalVariables.k_clTable.Value = value;
		}
	}

	public static int LZ4_versionNumber()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_versionNumber.Invoke();
	}

	public unsafe static void* LZ4_versionString()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_versionString.Invoke();
	}

	public static int LZ4_compressBound(int isize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressBound.Invoke(isize);
	}

	public static int LZ4_sizeofState()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_sizeofState.Invoke();
	}

	public unsafe static int LZ4_compress_fast_extState(void* state, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_fast_extState.Invoke(state, source, dest, inputSize, maxOutputSize, acceleration);
	}

	public unsafe static void* LZ4_initStream(void* buffer, long size)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_initStream.Invoke(buffer, size);
	}

	public unsafe static int LZ4_compress_generic(void* cctx, void* src, void* dst, int srcSize, void* inputConsumed, int dstCapacity, int outputDirective, int tableType, int dictDirective, int dictIssue, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_generic.Invoke(cctx, src, dst, srcSize, inputConsumed, dstCapacity, outputDirective, tableType, dictDirective, dictIssue, acceleration);
	}

	public unsafe static int LZ4_compress_generic_validated(void* cctx, void* source, void* dest, int inputSize, void* inputConsumed, int maxOutputSize, int outputDirective, int tableType, int dictDirective, int dictIssue, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_generic_validated.Invoke(cctx, source, dest, inputSize, inputConsumed, maxOutputSize, outputDirective, tableType, dictDirective, dictIssue, acceleration);
	}

	public unsafe static int LZ4_hashPosition(void* p, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_hashPosition.Invoke(p, tableType);
	}

	public unsafe static void LZ4_putPositionOnHash(void* p, int h, void* tableBase, int tableType)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_putPositionOnHash.Invoke(p, h, tableBase, tableType);
	}

	public unsafe static void LZ4_putIndexOnHash(int idx, int h, void* tableBase, int tableType)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_putIndexOnHash.Invoke(idx, h, tableBase, tableType);
	}

	public unsafe static void* LZ4_getPositionOnHash(int h, void* tableBase, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_getPositionOnHash.Invoke(h, tableBase, tableType);
	}

	public unsafe static int LZ4_read32(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read32.Invoke(memPtr);
	}

	public unsafe static int LZ4_getIndexOnHash(int h, void* tableBase, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_getIndexOnHash.Invoke(h, tableBase, tableType);
	}

	public unsafe static void LZ4_wildCopy8(void* dstPtr, void* srcPtr, void* dstEnd)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_wildCopy8.Invoke(dstPtr, srcPtr, dstEnd);
	}

	public unsafe static void LZ4_writeLE16(void* memPtr, short value)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_writeLE16.Invoke(memPtr, value);
	}

	public unsafe static int LZ4_count(void* pIn, void* pMatch, void* pInLimit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_count.Invoke(pIn, pMatch, pInLimit);
	}

	public unsafe static void LZ4_clearHash(int h, void* tableBase, int tableType)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_clearHash.Invoke(h, tableBase, tableType);
	}

	public unsafe static void LZ4_write32(void* memPtr, int value)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_write32.Invoke(memPtr, value);
	}

	public unsafe static void* LZ4_getPosition(void* p, void* tableBase, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_getPosition.Invoke(p, tableBase, tableType);
	}

	public unsafe static void LZ4_putPosition(void* p, void* tableBase, int tableType)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_putPosition.Invoke(p, tableBase, tableType);
	}

	[MangledName("llvm.memcpy.p0.p0.i64")]
	[DemangledName("llvm.memcpy.p0.p0.i64")]
	public unsafe static void llvm_memcpy_p0_p0_i64(void* parameter_0, void* parameter_1, long parameter_2, bool parameter_3)
	{
		AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_memcpy_p0_p0_i64.Invoke(parameter_0, parameter_1, parameter_2, parameter_3);
	}

	public unsafe static long LZ4_read_ARCH(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read_ARCH.Invoke(memPtr);
	}

	public static int LZ4_NbCommonBytes(long val)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_NbCommonBytes.Invoke(val);
	}

	public unsafe static short LZ4_read16(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read16.Invoke(memPtr);
	}

	public static int LZ4_isLittleEndian()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_isLittleEndian.Invoke();
	}

	[MangledName("llvm.cttz.i64")]
	[DemangledName("llvm.cttz.i64")]
	public static long llvm_cttz_i64(long parameter_0, bool parameter_1)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_cttz_i64.Invoke(parameter_0, parameter_1);
	}

	[MangledName("llvm.ctlz.i64")]
	[DemangledName("llvm.ctlz.i64")]
	public static long llvm_ctlz_i64(long parameter_0, bool parameter_1)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_ctlz_i64.Invoke(parameter_0, parameter_1);
	}

	public unsafe static void LZ4_write16(void* memPtr, short value)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_write16.Invoke(memPtr, value);
	}

	public static int LZ4_hash5(long sequence, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_hash5.Invoke(sequence, tableType);
	}

	public static int LZ4_hash4(int sequence, int tableType)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_hash4.Invoke(sequence, tableType);
	}

	public static long LZ4_stream_t_alignment()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_stream_t_alignment.Invoke();
	}

	public unsafe static int LZ4_isAligned(void* ptr, long alignment)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_isAligned.Invoke(ptr, alignment);
	}

	[MangledName("llvm.memset.p0.i64")]
	[DemangledName("llvm.memset.p0.i64")]
	public unsafe static void llvm_memset_p0_i64(void* parameter_0, sbyte parameter_1, long parameter_2, bool parameter_3)
	{
		AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_memset_p0_i64.Invoke(parameter_0, parameter_1, parameter_2, parameter_3);
	}

	public unsafe static int LZ4_compress_fast_extState_fastReset(void* state, void* src, void* dst, int srcSize, int dstCapacity, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_fast_extState_fastReset.Invoke(state, src, dst, srcSize, dstCapacity, acceleration);
	}

	public unsafe static void LZ4_prepareTable(void* cctx, int inputSize, int tableType)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_prepareTable.Invoke(cctx, inputSize, tableType);
	}

	public unsafe static int LZ4_compress_fast(void* src, void* dest, int srcSize, int dstCapacity, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_fast.Invoke(src, dest, srcSize, dstCapacity, acceleration);
	}

	public unsafe static int LZ4_compress_default(void* src, void* dst, int srcSize, int dstCapacity)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_default.Invoke(src, dst, srcSize, dstCapacity);
	}

	public unsafe static int LZ4_compress_destSize_extState(void* state, void* src, void* dst, void* srcSizePtr, int targetDstSize, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_destSize_extState.Invoke(state, src, dst, srcSizePtr, targetDstSize, acceleration);
	}

	public unsafe static int LZ4_compress_destSize_extState_internal(void* state, void* src, void* dst, void* srcSizePtr, int targetDstSize, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_destSize_extState_internal.Invoke(state, src, dst, srcSizePtr, targetDstSize, acceleration);
	}

	public unsafe static int LZ4_compress_destSize(void* src, void* dst, void* srcSizePtr, int targetDstSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_destSize.Invoke(src, dst, srcSizePtr, targetDstSize);
	}

	public unsafe static void* LZ4_createStream()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_createStream.Invoke();
	}

	public unsafe static void* malloc(long parameter_0)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.malloc.Invoke(parameter_0);
	}

	public unsafe static void LZ4_resetStream(void* LZ4_stream)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStream.Invoke(LZ4_stream);
	}

	public unsafe static void LZ4_resetStream_fast(void* ctx)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStream_fast.Invoke(ctx);
	}

	public unsafe static int LZ4_freeStream(void* LZ4_stream)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_freeStream.Invoke(LZ4_stream);
	}

	public unsafe static void free(void* parameter_0)
	{
		AssetRipper.Conversions.Lz4.Intrinsics.Implemented.free.Invoke(parameter_0);
	}

	public unsafe static int LZ4_loadDict(void* LZ4_dict, void* dictionary, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_loadDict.Invoke(LZ4_dict, dictionary, dictSize);
	}

	public unsafe static int LZ4_loadDict_internal(void* LZ4_dict, void* dictionary, int dictSize, [MangledName("_ld")] int ld)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_loadDict_internal.Invoke(LZ4_dict, dictionary, dictSize, ld);
	}

	public unsafe static int LZ4_loadDictSlow(void* LZ4_dict, void* dictionary, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_loadDictSlow.Invoke(LZ4_dict, dictionary, dictSize);
	}

	public unsafe static void LZ4_attach_dictionary(void* workingStream, void* dictionaryStream)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_attach_dictionary.Invoke(workingStream, dictionaryStream);
	}

	public unsafe static int LZ4_compress_fast_continue(void* LZ4_stream, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_fast_continue.Invoke(LZ4_stream, source, dest, inputSize, maxOutputSize, acceleration);
	}

	public unsafe static void LZ4_renormDictT(void* LZ4_dict, int nextSize)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_renormDictT.Invoke(LZ4_dict, nextSize);
	}

	public unsafe static int LZ4_compress_forceExtDict(void* LZ4_dict, void* source, void* dest, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_forceExtDict.Invoke(LZ4_dict, source, dest, srcSize);
	}

	public unsafe static int LZ4_saveDict(void* LZ4_dict, void* safeBuffer, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_saveDict.Invoke(LZ4_dict, safeBuffer, dictSize);
	}

	[MangledName("llvm.memmove.p0.p0.i64")]
	[DemangledName("llvm.memmove.p0.p0.i64")]
	public unsafe static void llvm_memmove_p0_p0_i64(void* parameter_0, void* parameter_1, long parameter_2, bool parameter_3)
	{
		AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_memmove_p0_p0_i64.Invoke(parameter_0, parameter_1, parameter_2, parameter_3);
	}

	public unsafe static int LZ4_decompress_safe(void* source, void* dest, int compressedSize, int maxDecompressedSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe.Invoke(source, dest, compressedSize, maxDecompressedSize);
	}

	public unsafe static int LZ4_decompress_generic(void* src, void* dst, int srcSize, int outputSize, int partialDecoding, int dict, void* lowPrefix, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_generic.Invoke(src, dst, srcSize, outputSize, partialDecoding, dict, lowPrefix, dictStart, dictSize);
	}

	public unsafe static short LZ4_readLE16(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_readLE16.Invoke(memPtr);
	}

	public unsafe static long read_variable_length(void* ip, void* ilimit, int initial_check)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.read_variable_length.Invoke(ip, ilimit, initial_check);
	}

	public unsafe static int LZ4_decompress_safe_partial(void* src, void* dst, int compressedSize, int targetOutputSize, int dstCapacity)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_partial.Invoke(src, dst, compressedSize, targetOutputSize, dstCapacity);
	}

	public unsafe static int LZ4_decompress_fast(void* source, void* dest, int originalSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_fast.Invoke(source, dest, originalSize);
	}

	public unsafe static int LZ4_decompress_unsafe_generic(void* istart, void* ostart, int decompressedSize, long prefixSize, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_unsafe_generic.Invoke(istart, ostart, decompressedSize, prefixSize, dictStart, dictSize);
	}

	public unsafe static long read_long_length_no_check(void* pp)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.read_long_length_no_check.Invoke(pp);
	}

	public unsafe static int LZ4_decompress_safe_withPrefix64k(void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_withPrefix64k.Invoke(source, dest, compressedSize, maxOutputSize);
	}

	public unsafe static int LZ4_decompress_fast_withPrefix64k(void* source, void* dest, int originalSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_fast_withPrefix64k.Invoke(source, dest, originalSize);
	}

	public unsafe static int LZ4_decompress_safe_forceExtDict(void* source, void* dest, int compressedSize, int maxOutputSize, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_forceExtDict.Invoke(source, dest, compressedSize, maxOutputSize, dictStart, dictSize);
	}

	public unsafe static int LZ4_decompress_safe_partial_forceExtDict(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_partial_forceExtDict.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity, dictStart, dictSize);
	}

	public unsafe static void* LZ4_createStreamDecode()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_createStreamDecode.Invoke();
	}

	public unsafe static void* calloc(long parameter_0, long parameter_1)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.calloc.Invoke(parameter_0, parameter_1);
	}

	public unsafe static int LZ4_freeStreamDecode(void* LZ4_stream)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_freeStreamDecode.Invoke(LZ4_stream);
	}

	public unsafe static int LZ4_setStreamDecode(void* LZ4_streamDecode, void* dictionary, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_setStreamDecode.Invoke(LZ4_streamDecode, dictionary, dictSize);
	}

	public static int LZ4_decoderRingBufferSize(int maxBlockSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decoderRingBufferSize.Invoke(maxBlockSize);
	}

	public unsafe static int LZ4_decompress_safe_continue(void* LZ4_streamDecode, void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_continue.Invoke(LZ4_streamDecode, source, dest, compressedSize, maxOutputSize);
	}

	public unsafe static int LZ4_decompress_safe_withSmallPrefix(void* source, void* dest, int compressedSize, int maxOutputSize, long prefixSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_withSmallPrefix.Invoke(source, dest, compressedSize, maxOutputSize, prefixSize);
	}

	public unsafe static int LZ4_decompress_safe_doubleDict(void* source, void* dest, int compressedSize, int maxOutputSize, long prefixSize, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_doubleDict.Invoke(source, dest, compressedSize, maxOutputSize, prefixSize, dictStart, dictSize);
	}

	public unsafe static int LZ4_decompress_fast_continue(void* LZ4_streamDecode, void* source, void* dest, int originalSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_fast_continue.Invoke(LZ4_streamDecode, source, dest, originalSize);
	}

	public unsafe static int LZ4_decompress_fast_extDict(void* source, void* dest, int originalSize, void* dictStart, long dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_fast_extDict.Invoke(source, dest, originalSize, dictStart, dictSize);
	}

	public unsafe static int LZ4_decompress_safe_usingDict(void* source, void* dest, int compressedSize, int maxOutputSize, void* dictStart, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_usingDict.Invoke(source, dest, compressedSize, maxOutputSize, dictStart, dictSize);
	}

	public unsafe static int LZ4_decompress_safe_partial_usingDict(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, void* dictStart, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_partial_usingDict.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity, dictStart, dictSize);
	}

	public unsafe static int LZ4_decompress_safe_partial_withPrefix64k(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_partial_withPrefix64k.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity);
	}

	public unsafe static int LZ4_decompress_safe_partial_withSmallPrefix(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, long prefixSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_safe_partial_withSmallPrefix.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity, prefixSize);
	}

	public unsafe static int LZ4_decompress_fast_usingDict(void* source, void* dest, int originalSize, void* dictStart, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_decompress_fast_usingDict.Invoke(source, dest, originalSize, dictStart, dictSize);
	}

	public unsafe static int LZ4_compress_limitedOutput(void* source, void* dest, int inputSize, int maxOutputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_limitedOutput.Invoke(source, dest, inputSize, maxOutputSize);
	}

	public unsafe static int LZ4_compress(void* src, void* dest, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress.Invoke(src, dest, srcSize);
	}

	public unsafe static int LZ4_compress_limitedOutput_withState(void* state, void* src, void* dst, int srcSize, int dstSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_limitedOutput_withState.Invoke(state, src, dst, srcSize, dstSize);
	}

	public unsafe static int LZ4_compress_withState(void* state, void* src, void* dst, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_withState.Invoke(state, src, dst, srcSize);
	}

	public unsafe static int LZ4_compress_limitedOutput_continue(void* LZ4_stream, void* src, void* dst, int srcSize, int dstCapacity)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_limitedOutput_continue.Invoke(LZ4_stream, src, dst, srcSize, dstCapacity);
	}

	public unsafe static int LZ4_compress_continue(void* LZ4_stream, void* source, void* dest, int inputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_continue.Invoke(LZ4_stream, source, dest, inputSize);
	}

	public unsafe static int LZ4_uncompress(void* source, void* dest, int outputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_uncompress.Invoke(source, dest, outputSize);
	}

	public unsafe static int LZ4_uncompress_unknownOutputSize(void* source, void* dest, int isize, int maxOutputSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_uncompress_unknownOutputSize.Invoke(source, dest, isize, maxOutputSize);
	}

	public static int LZ4_sizeofStreamState()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_sizeofStreamState.Invoke();
	}

	public unsafe static int LZ4_resetStreamState(void* state, void* inputBuffer)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStreamState.Invoke(state, inputBuffer);
	}

	public unsafe static void* LZ4_create(void* inputBuffer)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_create.Invoke(inputBuffer);
	}

	public unsafe static void* LZ4_slideInputBuffer(void* state)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_slideInputBuffer.Invoke(state);
	}

	public static int LZ4_sizeofStateHC()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_sizeofStateHC.Invoke();
	}

	public unsafe static int LZ4_compress_HC_extStateHC_fastReset(void* state, void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC_extStateHC_fastReset.Invoke(state, src, dst, srcSize, dstCapacity, compressionLevel);
	}

	public static long LZ4_streamHC_t_alignment()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_streamHC_t_alignment.Invoke();
	}

	[MangledName("LZ4_isAligned.1")]
	[DemangledName("LZ4_isAligned.1")]
	public unsafe static int LZ4_isAligned_1(void* ptr, long alignment)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_isAligned_1.Invoke(ptr, alignment);
	}

	public unsafe static void LZ4_resetStreamHC_fast(void* LZ4_streamHCPtr, int compressionLevel)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStreamHC_fast.Invoke(LZ4_streamHCPtr, compressionLevel);
	}

	public unsafe static void LZ4HC_init_internal(void* hc4, void* start)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_init_internal.Invoke(hc4, start);
	}

	public unsafe static int LZ4HC_compress_generic(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_generic.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
	}

	public unsafe static int LZ4HC_compress_generic_noDictCtx(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_generic_noDictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
	}

	public unsafe static int LZ4HC_compress_generic_dictCtx(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_generic_dictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
	}

	public unsafe static int isStateCompatible(void* ctx1, void* ctx2)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.isStateCompatible.Invoke(ctx1, ctx2);
	}

	public unsafe static void LZ4HC_setExternalDict(void* ctxPtr, void* newBlock)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_setExternalDict.Invoke(ctxPtr, newBlock);
	}

	public unsafe static int LZ4HC_compress_generic_internal(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit, int dict)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_generic_internal.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit, dict);
	}

	public unsafe static cParams_t LZ4HC_getCLevelParams(int cLevel)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_getCLevelParams.Invoke(&result, cLevel);
		return result;
	}

	public unsafe static int LZ4MID_compress(void* ctx, void* src, void* dst, void* srcSizePtr, int maxOutputSize, int limit, int dict)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_compress.Invoke(ctx, src, dst, srcSizePtr, maxOutputSize, limit, dict);
	}

	public unsafe static int LZ4HC_compress_hashChain(void* ctx, void* src, void* dst, void* srcSizePtr, int maxOutputSize, int maxNbAttempts, int limit, int dict)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_hashChain.Invoke(ctx, src, dst, srcSizePtr, maxOutputSize, maxNbAttempts, limit, dict);
	}

	public unsafe static int LZ4HC_compress_optimal(void* ctx, void* source, void* dst, void* srcSizePtr, int dstCapacity, int nbSearches, long sufficient_len, int limit, int fullUpdate, int dict, int favorDecSpeed)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_compress_optimal.Invoke(ctx, source, dst, srcSizePtr, dstCapacity, nbSearches, sufficient_len, limit, fullUpdate, dict, favorDecSpeed);
	}

	public unsafe static cParams_t LZ4HC_FindLongerMatch(void* ctx, void* ip, void* iHighLimit, int minLen, int nbSearches, int dict, int favorDecSpeed)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_FindLongerMatch.Invoke(&result, ctx, ip, iHighLimit, minLen, nbSearches, dict, favorDecSpeed);
		return result;
	}

	public unsafe static int LZ4HC_encodeSequence([MangledName("_ip")] void* ip, [MangledName("_op")] void* op, [MangledName("_anchor")] void* anchor, int matchLength, int offset, int limit, void* oend)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_encodeSequence.Invoke(ip, op, anchor, matchLength, offset, limit, oend);
	}

	public static int LZ4HC_literalsPrice(int litlen)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_literalsPrice.Invoke(litlen);
	}

	public static int LZ4HC_sequencePrice(int litlen, int mlen)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_sequencePrice.Invoke(litlen, mlen);
	}

	[MangledName("LZ4_wildCopy8.2")]
	[DemangledName("LZ4_wildCopy8.2")]
	public unsafe static void LZ4_wildCopy8_2(void* dstPtr, void* srcPtr, void* dstEnd)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_wildCopy8_2.Invoke(dstPtr, srcPtr, dstEnd);
	}

	[MangledName("LZ4_writeLE16.3")]
	[DemangledName("LZ4_writeLE16.3")]
	public unsafe static void LZ4_writeLE16_3(void* memPtr, short value)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_writeLE16_3.Invoke(memPtr, value);
	}

	[MangledName("LZ4_isLittleEndian.4")]
	[DemangledName("LZ4_isLittleEndian.4")]
	public static int LZ4_isLittleEndian_4()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_isLittleEndian_4.Invoke();
	}

	[MangledName("LZ4_write16.5")]
	[DemangledName("LZ4_write16.5")]
	public unsafe static void LZ4_write16_5(void* memPtr, short value)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_write16_5.Invoke(memPtr, value);
	}

	public unsafe static cParams_t LZ4HC_InsertAndGetWiderMatch(void* hc4, void* ip, void* iLowLimit, void* iHighLimit, int longest, int maxNbAttempts, int patternAnalysis, int chainSwap, int dict, int favorDecSpeed)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_InsertAndGetWiderMatch.Invoke(&result, hc4, ip, iLowLimit, iHighLimit, longest, maxNbAttempts, patternAnalysis, chainSwap, dict, favorDecSpeed);
		return result;
	}

	[MangledName("LZ4_read32.7")]
	[DemangledName("LZ4_read32.7")]
	public unsafe static int LZ4_read32_7(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read32_7.Invoke(memPtr);
	}

	public unsafe static void LZ4HC_Insert(void* hc4, void* ip)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_Insert.Invoke(hc4, ip);
	}

	public unsafe static int LZ4HC_hashPtr(void* ptr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_hashPtr.Invoke(ptr);
	}

	[MangledName("LZ4_read16.8")]
	[DemangledName("LZ4_read16.8")]
	public unsafe static short LZ4_read16_8(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read16_8.Invoke(memPtr);
	}

	public unsafe static int LZ4HC_countBack(void* ip, void* match, void* iMin, void* mMin)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_countBack.Invoke(ip, match, iMin, mMin);
	}

	[MangledName("LZ4_count.9")]
	[DemangledName("LZ4_count.9")]
	public unsafe static int LZ4_count_9(void* pIn, void* pMatch, void* pInLimit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_count_9.Invoke(pIn, pMatch, pInLimit);
	}

	public unsafe static int LZ4HC_countPattern(void* ip, void* iEnd, int pattern32)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_countPattern.Invoke(ip, iEnd, pattern32);
	}

	public static int LZ4HC_protectDictEnd(int dictLimit, int matchIndex)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_protectDictEnd.Invoke(dictLimit, matchIndex);
	}

	public static int LZ4HC_rotatePattern(long rotate, int pattern)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_rotatePattern.Invoke(rotate, pattern);
	}

	public unsafe static int LZ4HC_reverseCountPattern(void* ip, void* iLow, int pattern)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_reverseCountPattern.Invoke(ip, iLow, pattern);
	}

	[MangledName("llvm.fshl.i32")]
	[DemangledName("llvm.fshl.i32")]
	public static int llvm_fshl_i32(int parameter_0, int parameter_1, int parameter_2)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_fshl_i32.Invoke(parameter_0, parameter_1, parameter_2);
	}

	[MangledName("LZ4_read_ARCH.10")]
	[DemangledName("LZ4_read_ARCH.10")]
	public unsafe static long LZ4_read_ARCH_10(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read_ARCH_10.Invoke(memPtr);
	}

	[MangledName("LZ4_NbCommonBytes.11")]
	[DemangledName("LZ4_NbCommonBytes.11")]
	public static int LZ4_NbCommonBytes_11(long val)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_NbCommonBytes_11.Invoke(val);
	}

	public static int LZ4HC_NbCommonBytes32(int val)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_NbCommonBytes32.Invoke(val);
	}

	[MangledName("llvm.ctlz.i32")]
	[DemangledName("llvm.ctlz.i32")]
	public static int llvm_ctlz_i32(int parameter_0, bool parameter_1)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_ctlz_i32.Invoke(parameter_0, parameter_1);
	}

	[MangledName("llvm.cttz.i32")]
	[DemangledName("llvm.cttz.i32")]
	public static int llvm_cttz_i32(int parameter_0, bool parameter_1)
	{
		return AssetRipper.Conversions.Lz4.Intrinsics.Implemented.llvm_cttz_i32.Invoke(parameter_0, parameter_1);
	}

	public unsafe static cParams_t LZ4HC_InsertAndFindBestMatch(void* hc4, void* ip, void* iLimit, int maxNbAttempts, int patternAnalysis, int dict)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_InsertAndFindBestMatch.Invoke(&result, hc4, ip, iLimit, maxNbAttempts, patternAnalysis, dict);
		return result;
	}

	public unsafe static void* select_searchDict_function(void* dictCtx)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.select_searchDict_function.Invoke(dictCtx);
	}

	public unsafe static int LZ4MID_hash8Ptr(void* ptr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_hash8Ptr.Invoke(ptr);
	}

	public unsafe static void LZ4MID_addPosition(void* hTable, int hValue, int index)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_addPosition.Invoke(hTable, hValue, index);
	}

	public unsafe static int LZ4MID_hash4Ptr(void* ptr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_hash4Ptr.Invoke(ptr);
	}

	public static int LZ4MID_hash4(int v)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_hash4.Invoke(v);
	}

	public unsafe static long LZ4_readLE64(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_readLE64.Invoke(memPtr);
	}

	public static int LZ4MID_hash7(long v)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_hash7.Invoke(v);
	}

	public unsafe static long LZ4_read64(void* memPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_read64.Invoke(memPtr);
	}

	public unsafe static cParams_t LZ4MID_searchExtDict(void* ip, int ipIndex, void* iHighLimit, void* dictCtx, int gDictEndIndex)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_searchExtDict.Invoke(&result, ip, ipIndex, iHighLimit, dictCtx, gDictEndIndex);
		return result;
	}

	public unsafe static cParams_t LZ4MID_searchHCDict(void* ip, int ipIndex, void* iHighLimit, void* dictCtx, int gDictEndIndex)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_searchHCDict.Invoke(&result, ip, ipIndex, iHighLimit, dictCtx, gDictEndIndex);
		return result;
	}

	public unsafe static cParams_t LZ4HC_searchExtDict(void* ip, int ipIndex, void* iLowLimit, void* iHighLimit, void* dictCtx, int gDictEndIndex, int currentBestML, int nbAttempts)
	{
		cParams_t result = default(cParams_t);
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_searchExtDict.Invoke(&result, ip, ipIndex, iLowLimit, iHighLimit, dictCtx, gDictEndIndex, currentBestML, nbAttempts);
		return result;
	}

	public unsafe static void LZ4HC_clearTables(void* hc4)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4HC_clearTables.Invoke(hc4);
	}

	public unsafe static void* LZ4_initStreamHC(void* buffer, long size)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_initStreamHC.Invoke(buffer, size);
	}

	public unsafe static void LZ4_setCompressionLevel(void* LZ4_streamHCPtr, int compressionLevel)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_setCompressionLevel.Invoke(LZ4_streamHCPtr, compressionLevel);
	}

	public unsafe static int LZ4_compress_HC_extStateHC(void* state, void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC_extStateHC.Invoke(state, src, dst, srcSize, dstCapacity, compressionLevel);
	}

	public unsafe static int LZ4_compress_HC(void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC.Invoke(src, dst, srcSize, dstCapacity, compressionLevel);
	}

	public unsafe static int LZ4_compress_HC_destSize(void* state, void* source, void* dest, void* sourceSizePtr, int targetDestSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC_destSize.Invoke(state, source, dest, sourceSizePtr, targetDestSize, cLevel);
	}

	public unsafe static void* LZ4_createStreamHC()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_createStreamHC.Invoke();
	}

	public unsafe static int LZ4_freeStreamHC(void* LZ4_streamHCPtr)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_freeStreamHC.Invoke(LZ4_streamHCPtr);
	}

	public unsafe static void LZ4_resetStreamHC(void* LZ4_streamHCPtr, int compressionLevel)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStreamHC.Invoke(LZ4_streamHCPtr, compressionLevel);
	}

	public unsafe static void LZ4_favorDecompressionSpeed(void* LZ4_streamHCPtr, int favor)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_favorDecompressionSpeed.Invoke(LZ4_streamHCPtr, favor);
	}

	public unsafe static int LZ4_loadDictHC(void* LZ4_streamHCPtr, void* dictionary, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_loadDictHC.Invoke(LZ4_streamHCPtr, dictionary, dictSize);
	}

	public unsafe static void LZ4MID_fillHTable(void* cctx, void* dict, long size)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4MID_fillHTable.Invoke(cctx, dict, size);
	}

	public unsafe static void LZ4_attach_HC_dictionary(void* working_stream, void* dictionary_stream)
	{
		AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_attach_HC_dictionary.Invoke(working_stream, dictionary_stream);
	}

	public unsafe static int LZ4_compress_HC_continue(void* LZ4_streamHCPtr, void* src, void* dst, int srcSize, int dstCapacity)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC_continue.Invoke(LZ4_streamHCPtr, src, dst, srcSize, dstCapacity);
	}

	public unsafe static int LZ4_compressHC_continue_generic(void* LZ4_streamHCPtr, void* src, void* dst, void* srcSizePtr, int dstCapacity, int limit)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_continue_generic.Invoke(LZ4_streamHCPtr, src, dst, srcSizePtr, dstCapacity, limit);
	}

	public unsafe static int LZ4_compress_HC_continue_destSize(void* LZ4_streamHCPtr, void* src, void* dst, void* srcSizePtr, int targetDestSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compress_HC_continue_destSize.Invoke(LZ4_streamHCPtr, src, dst, srcSizePtr, targetDestSize);
	}

	public unsafe static int LZ4_saveDictHC(void* LZ4_streamHCPtr, void* safeBuffer, int dictSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_saveDictHC.Invoke(LZ4_streamHCPtr, safeBuffer, dictSize);
	}

	public unsafe static int LZ4_compressHC(void* src, void* dst, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC.Invoke(src, dst, srcSize);
	}

	public unsafe static int LZ4_compressHC_limitedOutput(void* src, void* dst, int srcSize, int maxDstSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_limitedOutput.Invoke(src, dst, srcSize, maxDstSize);
	}

	public unsafe static int LZ4_compressHC2(void* src, void* dst, int srcSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2.Invoke(src, dst, srcSize, cLevel);
	}

	public unsafe static int LZ4_compressHC2_limitedOutput(void* src, void* dst, int srcSize, int maxDstSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2_limitedOutput.Invoke(src, dst, srcSize, maxDstSize, cLevel);
	}

	public unsafe static int LZ4_compressHC_withStateHC(void* state, void* src, void* dst, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_withStateHC.Invoke(state, src, dst, srcSize);
	}

	public unsafe static int LZ4_compressHC_limitedOutput_withStateHC(void* state, void* src, void* dst, int srcSize, int maxDstSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_limitedOutput_withStateHC.Invoke(state, src, dst, srcSize, maxDstSize);
	}

	public unsafe static int LZ4_compressHC2_withStateHC(void* state, void* src, void* dst, int srcSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2_withStateHC.Invoke(state, src, dst, srcSize, cLevel);
	}

	public unsafe static int LZ4_compressHC2_limitedOutput_withStateHC(void* state, void* src, void* dst, int srcSize, int maxDstSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2_limitedOutput_withStateHC.Invoke(state, src, dst, srcSize, maxDstSize, cLevel);
	}

	public unsafe static int LZ4_compressHC_continue(void* ctx, void* src, void* dst, int srcSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_continue.Invoke(ctx, src, dst, srcSize);
	}

	public unsafe static int LZ4_compressHC_limitedOutput_continue(void* ctx, void* src, void* dst, int srcSize, int maxDstSize)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC_limitedOutput_continue.Invoke(ctx, src, dst, srcSize, maxDstSize);
	}

	public static int LZ4_sizeofStreamStateHC()
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_sizeofStreamStateHC.Invoke();
	}

	public unsafe static int LZ4_resetStreamStateHC(void* state, void* inputBuffer)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_resetStreamStateHC.Invoke(state, inputBuffer);
	}

	public unsafe static void* LZ4_createHC(void* inputBuffer)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_createHC.Invoke(inputBuffer);
	}

	public unsafe static int LZ4_freeHC(void* LZ4HC_Data)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_freeHC.Invoke(LZ4HC_Data);
	}

	public unsafe static int LZ4_compressHC2_continue(void* LZ4HC_Data, void* src, void* dst, int srcSize, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2_continue.Invoke(LZ4HC_Data, src, dst, srcSize, cLevel);
	}

	public unsafe static int LZ4_compressHC2_limitedOutput_continue(void* LZ4HC_Data, void* src, void* dst, int srcSize, int dstCapacity, int cLevel)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_compressHC2_limitedOutput_continue.Invoke(LZ4HC_Data, src, dst, srcSize, dstCapacity, cLevel);
	}

	public unsafe static void* LZ4_slideInputBufferHC(void* LZ4HC_Data)
	{
		return AssetRipper.Conversions.Lz4.GlobalFunctions.LZ4_slideInputBufferHC.Invoke(LZ4HC_Data);
	}
}
