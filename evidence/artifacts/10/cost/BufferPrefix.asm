; Assembly listing for method System.Linq.Enumerable+RangeSelectIterator`2[int,int]:ToArray():int[]:this (Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier0 code
; rbp based frame
; partially interruptible
; compiling with minopt

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       sub      rsp, 80
       lea      rbp, [rsp+0x50]
       vxorps   xmm4, xmm4, xmm4
       vmovdqu  ymmword ptr [rbp-0x30], ymm4
       vmovdqa  xmmword ptr [rbp-0x10], xmm4
       mov      gword ptr [rbp+0x10], rcx
 
G_M000_IG02:                ;; offset=0x001C
       mov      rcx, gword ptr [rbp+0x10]
       call     [System.Linq.Enumerable+RangeSelectIterator`2[int,int]:get_Count():int:this]
       cdqe     
       mov      qword ptr [rbp-0x20], rax
       mov      rdx, qword ptr [rbp-0x20]
       mov      rcx, 0x7FF7BBC7CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      gword ptr [rbp-0x08], rax
       lea      rcx, [rbp-0x18]
       mov      rdx, gword ptr [rbp-0x08]
       call     [System.Span`1[int]:op_Implicit(int[]):System.Span`1[int]]
 
G_M000_IG03:                ;; offset=0x0051
       vmovdqu  xmm0, xmmword ptr [rbp-0x18]
       vmovdqu  xmmword ptr [rbp-0x30], xmm0
 
G_M000_IG04:                ;; offset=0x005B
       lea      rcx, [rbp-0x30]
       mov      rax, gword ptr [rbp+0x10]
       mov      r8, gword ptr [rax+0x18]
       mov      rax, gword ptr [rbp+0x10]
       mov      edx, dword ptr [rax+0x14]
       call     [System.Linq.Enumerable+RangeSelectIterator`2[int,int]:Fill(System.Span`1[int],int,System.Func`2[int,int])]
       mov      rax, gword ptr [rbp-0x08]
 
G_M000_IG05:                ;; offset=0x0078
       add      rsp, 80
       pop      rbp
       ret      
 
; Total bytes of code 126

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray():int[]:this (Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier0 code
; rbp based frame
; partially interruptible
; compiling with minopt

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       sub      rsp, 64
       lea      rbp, [rsp+0x40]
       vxorps   xmm4, xmm4, xmm4
       vmovdqu  ymmword ptr [rbp-0x20], ymm4
       mov      gword ptr [rbp+0x10], rcx
 
G_M000_IG02:                ;; offset=0x0017
       mov      rax, gword ptr [rbp+0x10]
       mov      rdx, gword ptr [rax+0x18]
       lea      rcx, [rbp-0x10]
       call     [System.ReadOnlySpan`1[Chapter10Reading]:op_Implicit(Chapter10Reading[]):System.ReadOnlySpan`1[Chapter10Reading]]
 
G_M000_IG03:                ;; offset=0x0029
       vmovdqu  xmm0, xmmword ptr [rbp-0x10]
       vmovdqu  xmmword ptr [rbp-0x20], xmm0
 
G_M000_IG04:                ;; offset=0x0033
       lea      rcx, [rbp-0x20]
       mov      rax, gword ptr [rbp+0x10]
       mov      r8, gword ptr [rax+0x28]
       mov      rax, gword ptr [rbp+0x10]
       mov      rdx, gword ptr [rax+0x20]
       call     [System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray(System.ReadOnlySpan`1[Chapter10Reading],System.Func`2[Chapter10Reading,bool],System.Func`2[Chapter10Reading,int]):int[]]
       nop      
 
G_M000_IG05:                ;; offset=0x004E
       add      rsp, 64
       pop      rbp
       ret      
 
; Total bytes of code 84

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray(System.ReadOnlySpan`1[Chapter10Reading],System.Func`2[Chapter10Reading,bool],System.Func`2[Chapter10Reading,int]):int[] (Instrumented Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier0 code
; rbp based frame
; partially interruptible
; compiling with minopt

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       sub      rsp, 512
       lea      rbp, [rsp+0x200]
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rbp-0x1D0], xmm4
       vmovdqa  xmmword ptr [rbp-0x1C0], xmm4
       mov      rax, -336
 
G_M000_IG14:                ;; offset=0x002E
       vmovdqa  xmmword ptr [rbp+rax-0x60], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x50], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x40], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG14
       mov      qword ptr [rbp-0x60], rax
       mov      bword ptr [rbp+0x10], rcx
       mov      gword ptr [rbp+0x18], rdx
       mov      gword ptr [rbp+0x20], r8
 
G_M000_IG02:                ;; offset=0x0056
       mov      dword ptr [rbp-0x1AC], 0x3E8
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rbp-0x58], ymm0
       lea      rdx, [rbp-0x58]
       lea      rcx, [rbp-0x190]
       mov      r8d, 8
       call     [<PrivateImplementationDetails>:InlineArrayAsSpan[System.Collections.Generic.SegmentedArrayBuilder`1+ScratchBuffer[int],int](byref,int):System.Span`1[int]]
 
G_M000_IG03:                ;; offset=0x0080
       vmovdqu  xmm0, xmmword ptr [rbp-0x190]
       vmovdqu  xmmword ptr [rbp-0x1C0], xmm0
 
G_M000_IG04:                ;; offset=0x0090
       lea      rdx, [rbp-0x1C0]
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:.ctor(System.Span`1[int]):this]
       mov      rax, bword ptr [rbp+0x10]
 
G_M000_IG05:                ;; offset=0x00A8
       vmovdqu  xmm0, xmmword ptr [rax]
       vmovdqu  xmmword ptr [rbp-0x170], xmm0
 
G_M000_IG06:                ;; offset=0x00B4
       xor      eax, eax
       mov      dword ptr [rbp-0x174], eax
       jmp      G_M000_IG09
 
G_M000_IG07:                ;; offset=0x00C1
       mov      eax, dword ptr [rbp-0x168]
       cmp      dword ptr [rbp-0x174], eax
       jae      G_M000_IG13
       mov      eax, dword ptr [rbp-0x174]
       mov      rcx, bword ptr [rbp-0x170]
       mov      rax, qword ptr [rcx+8*rax]
       mov      qword ptr [rbp-0x180], rax
       mov      rax, gword ptr [rbp+0x18]
       mov      gword ptr [rbp-0x1A0], rax
       mov      rcx, gword ptr [rbp-0x1A0]
       mov      rdx, 0x7FF7BBF2BA00
       call     CORINFO_HELP_DELEGATEPROFILE32
       mov      rax, gword ptr [rbp-0x1A0]
       mov      gword ptr [rbp-0x1C8], rax
       mov      rax, gword ptr [rbp-0x1C8]
       mov      rdx, qword ptr [rbp-0x180]
       mov      rcx, gword ptr [rax+0x10]
       mov      rax, gword ptr [rbp-0x1C8]
       call     [rax+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       test     eax, eax
       je       SHORT G_M000_IG08
       mov      rcx, 0x7FF7BBF2BB08
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp+0x20]
       mov      gword ptr [rbp-0x1A8], rax
       mov      rcx, gword ptr [rbp-0x1A8]
       mov      rdx, 0x7FF7BBF2BB10
       call     CORINFO_HELP_DELEGATEPROFILE32
       mov      rax, gword ptr [rbp-0x1A8]
       mov      gword ptr [rbp-0x1D0], rax
       mov      rax, gword ptr [rbp-0x1D0]
       mov      rdx, qword ptr [rbp-0x180]
       mov      rcx, gword ptr [rax+0x10]
       mov      rax, gword ptr [rbp-0x1D0]
       call     [rax+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      dword ptr [rbp-0x1D4], eax
       mov      edx, dword ptr [rbp-0x1D4]
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:Add(int):this]
 
G_M000_IG08:                ;; offset=0x01AD
       mov      rcx, 0x7FF7BBF2BC18
       call     CORINFO_HELP_COUNTPROFILE32
       mov      eax, dword ptr [rbp-0x174]
       inc      eax
       mov      dword ptr [rbp-0x174], eax
 
G_M000_IG09:                ;; offset=0x01CA
       mov      eax, dword ptr [rbp-0x1AC]
       dec      eax
       mov      dword ptr [rbp-0x1AC], eax
       cmp      dword ptr [rbp-0x1AC], 0
       jg       SHORT G_M000_IG11
 
G_M000_IG10:                ;; offset=0x01E1
       lea      rcx, [rbp-0x1AC]
       mov      edx, 73
       call     CORINFO_HELP_PATCHPOINT
       jmp      rax
 
G_M000_IG11:                ;; offset=0x01F4
       mov      eax, dword ptr [rbp-0x174]
       cmp      eax, dword ptr [rbp-0x168]
       jl       G_M000_IG07
       mov      rcx, 0x7FF7BBF2BC1C
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:ToArray():int[]:this]
       mov      gword ptr [rbp-0x198], rax
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:Dispose():this]
       mov      rax, gword ptr [rbp-0x198]
 
G_M000_IG12:                ;; offset=0x023D
       add      rsp, 512
       pop      rbp
       ret      
 
G_M000_IG13:                ;; offset=0x0246
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
; Total bytes of code 588

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray(System.ReadOnlySpan`1[Chapter10Reading],System.Func`2[Chapter10Reading,bool],System.Func`2[Chapter10Reading,int]):int[] (Tier1-OSR)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1-OSR code
; OSR variant for entry point 0x49
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 3
; 10 inlinees with PGO data; 21 single block inlinees; 7 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rax
       sub      rsp, 104
       mov      qword ptr [rsp+0x268], r15
       mov      qword ptr [rsp+0x260], r14
       mov      qword ptr [rsp+0x258], r13
       mov      qword ptr [rsp+0x250], r12
       mov      qword ptr [rsp+0x248], rdi
       mov      qword ptr [rsp+0x240], rsi
       mov      qword ptr [rsp+0x238], rbx
       mov      rsi, gword ptr [rsp+0x288]
       mov      rbx, gword ptr [rsp+0x290]
 
G_M000_IG02:                ;; offset=0x004D
       mov      rdi, bword ptr [rsp+0x100]
       mov      ebp, dword ptr [rsp+0x108]
       mov      r14d, dword ptr [rsp+0xFC]
       cmp      r14d, ebp
       jge      G_M000_IG21
 
G_M000_IG03:                ;; offset=0x006D
       test     rsi, rsi
       je       G_M000_IG13
 
G_M000_IG04:                ;; offset=0x0076
       mov      rdx, 0x7FF7BBE52BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG13
       jmp      SHORT G_M000_IG07
 
G_M000_IG05:                ;; offset=0x008C
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x118]
       inc      ecx
       mov      dword ptr [rsp+0x118], ecx
 
G_M000_IG06:                ;; offset=0x00A3
       inc      r14d
       cmp      r14d, ebp
       jge      G_M000_IG21
 
G_M000_IG07:                ;; offset=0x00AF
       cmp      r14d, ebp
       jae      G_M000_IG43
       mov      edx, r14d
       lea      rsi, bword ptr [rdi+8*rdx]
       mov      r15d, dword ptr [rsi]
       movzx    r13, byte  ptr [rsi+0x04]
       mov      eax, r13d
       test     eax, eax
       je       SHORT G_M000_IG06
 
G_M000_IG08:                ;; offset=0x00CE
       mov      rdx, 0x7FF7BBE52BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG35
       mov      edx, r15d
 
G_M000_IG09:                ;; offset=0x00E5
       mov      r12, bword ptr [rsp+0x208]
       mov      eax, dword ptr [rsp+0x210]
       mov      r8d, dword ptr [rsp+0x118]
       cmp      r8d, eax
       jb       SHORT G_M000_IG05
 
G_M000_IG10:                ;; offset=0x0101
       lea      rcx, [rsp+0x110]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG06
 
G_M000_IG11:                ;; offset=0x0111
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x118]
       inc      ecx
       mov      dword ptr [rsp+0x118], ecx
 
G_M000_IG12:                ;; offset=0x0128
       inc      r14d
       cmp      r14d, ebp
       jge      G_M000_IG21
 
G_M000_IG13:                ;; offset=0x0134
       cmp      r14d, ebp
       jae      G_M000_IG43
       mov      edx, r14d
       lea      rdx, bword ptr [rdi+8*rdx]
       mov      r15d, dword ptr [rdx]
       movzx    r13, byte  ptr [rdx+0x04]
       mov      rdx, 0x7FF7BBE52BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG36
       mov      eax, r13d
 
G_M000_IG14:                ;; offset=0x0163
       test     eax, eax
       je       SHORT G_M000_IG12
 
G_M000_IG15:                ;; offset=0x0167
       mov      rdx, 0x7FF7BBE52BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG37
       mov      edx, r15d
 
G_M000_IG16:                ;; offset=0x017E
       mov      r12, bword ptr [rsp+0x208]
       mov      eax, dword ptr [rsp+0x210]
       mov      r8d, dword ptr [rsp+0x118]
       cmp      r8d, eax
       jb       G_M000_IG11
 
G_M000_IG17:                ;; offset=0x019E
       lea      rcx, [rsp+0x110]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG12
 
G_M000_IG18:                ;; offset=0x01B1
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
       jmp      SHORT G_M000_IG24
 
G_M000_IG19:                ;; offset=0x01BE
       test     byte  ptr [(reloc 0x7ff7bbf3e708)], 1
       je       G_M000_IG42
 
G_M000_IG20:                ;; offset=0x01CB
       mov      rcx, 0x2476D400BC8
       mov      rbx, gword ptr [rcx]
       jmp      G_M000_IG31
 
G_M000_IG21:                ;; offset=0x01DD
       mov      ecx, dword ptr [rsp+0x114]
       add      ecx, dword ptr [rsp+0x118]
       jo       G_M000_IG44
       test     ecx, ecx
       je       SHORT G_M000_IG19
 
G_M000_IG22:                ;; offset=0x01F5
       cmp      ecx, 512
       jge      SHORT G_M000_IG18
 
G_M000_IG23:                ;; offset=0x01FD
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC7CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
 
G_M000_IG24:                ;; offset=0x0212
       test     rbx, rbx
       je       G_M000_IG38
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG25:                ;; offset=0x0222
       mov      rbp, rsi
       mov      r14d, edi
       mov      r15d, dword ptr [rsp+0x110]
       test     r15d, r15d
       je       G_M000_IG30
 
G_M000_IG26:                ;; offset=0x0239
       mov      rdx, bword ptr [rsp+0x1F8]
       mov      ebp, dword ptr [rsp+0x200]
       cmp      ebp, edi
       jg       G_M000_IG39
       mov      r8d, ebp
       shl      r8, 2
       mov      rcx, rsi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      r8d, ebp
       lea      r8, bword ptr [rsi+4*r8]
       sub      edi, ebp
       mov      r14d, edi
       mov      rbp, r8
       dec      r15d
       je       SHORT G_M000_IG30
 
G_M000_IG27:                ;; offset=0x0274
       cmp      r15d, 27
       ja       G_M000_IG40
       mov      esi, r15d
       xor      edi, edi
 
G_M000_IG28:                ;; offset=0x0283
       lea      r8, bword ptr [rsp+0x120]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG41
       lea      rdx, bword ptr [r8+0x10]
       mov      r15d, dword ptr [r8+0x08]
 
G_M000_IG29:                ;; offset=0x02A0
       cmp      r15d, r14d
       jg       G_M000_IG39
       mov      r13d, r15d
       shl      r13, 2
       mov      r8, r13
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      rbp, r13
       sub      r14d, r15d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG28
 
G_M000_IG30:                ;; offset=0x02C8
       mov      r8d, dword ptr [rsp+0x118]
       cmp      r8d, dword ptr [rsp+0x210]
       ja       G_M000_IG40
       mov      rdx, bword ptr [rsp+0x208]
       cmp      r8d, r14d
       ja       G_M000_IG39
       shl      r8, 2
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG31:                ;; offset=0x02FC
       mov      edx, dword ptr [rsp+0x110]
       test     edx, edx
       je       SHORT G_M000_IG33
 
G_M000_IG32:                ;; offset=0x0307
       lea      rcx, [rsp+0x110]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:ReturnArrays(int):this]
 
G_M000_IG33:                ;; offset=0x0315
       mov      rax, rbx
 
G_M000_IG34:                ;; offset=0x0318
       add      rsp, 568
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG35:                ;; offset=0x032C
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG09
 
G_M000_IG36:                ;; offset=0x0347
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rsi+0x10]
       call     [rsi+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       jmp      G_M000_IG14
 
G_M000_IG37:                ;; offset=0x0360
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG16
 
G_M000_IG38:                ;; offset=0x037B
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG25
 
G_M000_IG39:                ;; offset=0x0384
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG40:                ;; offset=0x038B
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG41:                ;; offset=0x0392
       xor      rdx, rdx
       xor      r15d, r15d
       jmp      G_M000_IG29
 
G_M000_IG42:                ;; offset=0x039C
       mov      rcx, 0x7FF7BBF3E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG20
 
G_M000_IG43:                ;; offset=0x03B1
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG44:                ;; offset=0x03B7
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 957

; Assembly listing for method System.Linq.Enumerable:ToArray[int](System.Collections.Generic.IEnumerable`1[int]):int[] (Instrumented Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier1 code
; optimized code
; optimized using Static PGO
; rsp based frame
; fully interruptible
; with Static PGO: fgCalledCount is 68
; 0 inlinees with PGO data; 1 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rsi
       push     rbx
       sub      rsp, 40
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0009
       mov      rcx, rbx
       mov      rdx, 0x7FF7BBF90BF0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBEF4610
       call     CORINFO_HELP_ISINSTANCEOFCLASS
       mov      rsi, rax
       test     rsi, rsi
       jne      SHORT G_M000_IG05
 
G_M000_IG03:                ;; offset=0x0035
       mov      rcx, 0x7FF7BBF90E08
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rbx
       mov      rdx, 0x7FF7BBF90E10
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBDB6348
       call     [CORINFO_HELP_ISINSTANCEOFINTERFACE]
       mov      rsi, rax
       test     rsi, rsi
       je       SHORT G_M000_IG07
       mov      rcx, 0x7FF7BBF90F18
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
 
G_M000_IG04:                ;; offset=0x0083
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
 
G_M000_IG05:                ;; offset=0x008F
       mov      rcx, 0x7FF7BBF90CF8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
       mov      rdx, 0x7FF7BBF90D00
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, rsi
       mov      rax, qword ptr [rsi]
       mov      rax, qword ptr [rax+0x48]
 
G_M000_IG06:                ;; offset=0x00BA
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [rax+0x30]System.Linq.Enumerable+Iterator`1[int]:ToArray():int[]:this
 
G_M000_IG07:                ;; offset=0x00C4
       mov      rcx, 0x7FF7BBF90F1C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rbx
 
G_M000_IG08:                ;; offset=0x00D6
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [System.Linq.Enumerable:<ToArray>g__EnumerableToArray|333_0[int](System.Collections.Generic.IEnumerable`1[int]):int[]]
 
; Total bytes of code 226

; Assembly listing for method System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this (Instrumented Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier1 code
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 100
; No PGO data
; 10 inlinees with PGO data; 23 single block inlinees; 7 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbx
       sub      rsp, 360
       lea      rbp, [rsp+0x1A0]
       xor      eax, eax
       mov      qword ptr [rbp-0x178], rax
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rbp-0x170], xmm4
       vmovdqa  xmmword ptr [rbp-0x160], xmm4
       mov      rax, -240
 
G_M000_IG60:                ;; offset=0x0042
       vmovdqa  xmmword ptr [rbp+rax-0x60], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x50], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x40], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG60
       mov      qword ptr [rbp-0x60], rax
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0061
       mov      rsi, gword ptr [rbx+0x18]
       mov      rcx, rsi
       mov      rdx, 0x7FF7BBF91958
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, rsi
       mov      r11, 0x7FF7BBB80168
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      gword ptr [rbp-0x170], rax
 
G_M000_IG03:                ;; offset=0x008E
       mov      esi, dword ptr [rbx+0x14]
       mov      ecx, esi
       mov      rdx, rax
       call     [System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:SkipAndCount(uint,System.Collections.Generic.IEnumerator`1[int]):uint]
       cmp      eax, esi
       jne      G_M000_IG49
 
G_M000_IG04:                ;; offset=0x00A4
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF91A60
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBB80170
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG32
 
G_M000_IG05:                ;; offset=0x00DC
       mov      ecx, dword ptr [rbx+0x28]
       lea      esi, [rcx+0x01]
       sub      esi, dword ptr [rbx+0x14]
       dec      esi
       cmp      ecx, -1
       jne      G_M000_IG15
 
G_M000_IG06:                ;; offset=0x00F0
       mov      ebx, 0xFFFFFFFF80000000
 
G_M000_IG07:                ;; offset=0x00F5
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rbp-0x58], ymm0
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rbp-0x150], ymm0
       vmovdqu  ymmword ptr [rbp-0x130], ymm0
       vmovdqu  ymmword ptr [rbp-0x110], ymm0
       vmovdqu  ymmword ptr [rbp-0xF0], ymm0
       vmovdqu  ymmword ptr [rbp-0xD0], ymm0
       vmovdqu  ymmword ptr [rbp-0xB0], ymm0
       vmovdqu  ymmword ptr [rbp-0x98], ymm0
       xor      ecx, ecx
       mov      qword ptr [rbp-0x160], rcx
 
G_M000_IG08:                ;; offset=0x0143
       mov      dword ptr [rbp-0x158], ecx
       lea      rcx, bword ptr [rbp-0x58]
       mov      bword ptr [rbp-0x78], rcx
       mov      dword ptr [rbp-0x70], 8
       lea      rcx, bword ptr [rbp-0x58]
       mov      bword ptr [rbp-0x68], rcx
       mov      dword ptr [rbp-0x60], 8
       jmp      SHORT G_M000_IG13
 
G_M000_IG09:                ;; offset=0x0169
       mov      rcx, 0x7FF7BBF91EDC
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, [rbp-0x160]
       mov      edx, edi
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
 
G_M000_IG10:                ;; offset=0x0187
       cmp      esi, ebx
       jl       G_M000_IG17
 
G_M000_IG11:                ;; offset=0x018F
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF91C78
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBB80180
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG16
 
G_M000_IG12:                ;; offset=0x01C7
       mov      rcx, 0x7FF7BBF91D84
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG13:                ;; offset=0x01D6
       dec      esi
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF91B70
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBB80178
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      edi, eax
       mov      r14, bword ptr [rbp-0x68]
       mov      ecx, dword ptr [rbp-0x60]
       mov      r15d, dword ptr [rbp-0x158]
       cmp      r15d, ecx
       jae      G_M000_IG09
 
G_M000_IG14:                ;; offset=0x0221
       mov      rcx, 0x7FF7BBF91ED8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, r15d
       mov      dword ptr [r14+4*rcx], edi
       mov      ecx, dword ptr [rbp-0x158]
       inc      ecx
       mov      dword ptr [rbp-0x158], ecx
       jmp      G_M000_IG10
 
G_M000_IG15:                ;; offset=0x024A
       mov      rcx, 0x7FF7BBF91B6C
       call     CORINFO_HELP_COUNTPROFILE32
       xor      ebx, ebx
       jmp      G_M000_IG07
 
G_M000_IG16:                ;; offset=0x0260
       mov      rcx, 0x7FF7BBF91D80
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG17:                ;; offset=0x026F
       mov      ebx, dword ptr [rbp-0x15C]
       add      ebx, dword ptr [rbp-0x158]
       jo       G_M000_IG44
       test     ebx, ebx
       je       G_M000_IG34
 
G_M000_IG18:                ;; offset=0x0289
       cmp      ebx, 512
       jl       SHORT G_M000_IG20
 
G_M000_IG19:                ;; offset=0x0291
       mov      rcx, 0x7FF7BBF5C37C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF5C380
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, ebx
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rsi, rax
       jmp      SHORT G_M000_IG21
 
G_M000_IG20:                ;; offset=0x02BE
       mov      rcx, 0x7FF7BBF5C378
       call     CORINFO_HELP_COUNTPROFILE32
       movsxd   rdx, ebx
       mov      rcx, 0x7FF7BBC7CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rsi, rax
 
G_M000_IG21:                ;; offset=0x02E2
       test     rsi, rsi
       je       G_M000_IG36
       mov      rcx, 0x7FF7BBF5A344
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rbx, bword ptr [rsi+0x10]
       mov      edi, dword ptr [rsi+0x08]
 
G_M000_IG22:                ;; offset=0x0301
       mov      r14, rbx
       mov      r15d, edi
       mov      r13d, dword ptr [rbp-0x160]
       test     r13d, r13d
       je       G_M000_IG28
 
G_M000_IG23:                ;; offset=0x0317
       mov      r14, bword ptr [rbp-0x78]
       mov      r15d, dword ptr [rbp-0x70]
       cmp      r15d, edi
       jg       G_M000_IG37
       mov      rcx, 0x7FF7BBF5C448
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12d, r15d
       shl      r12, 2
       mov      r8, r12
       mov      rcx, rbx
       mov      rdx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF5C484
       call     CORINFO_HELP_COUNTPROFILE32
       add      rbx, r12
       mov      r14, rbx
       sub      edi, r15d
       mov      r15d, edi
       dec      r13d
       je       G_M000_IG33
 
G_M000_IG24:                ;; offset=0x0371
       cmp      r13d, 27
       ja       G_M000_IG40
       mov      rcx, 0x7FF7BBF91F94
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, r13d
       xor      edi, edi
 
G_M000_IG25:                ;; offset=0x038F
       mov      rcx, 0x7FF7BBF91F54
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, bword ptr [rbp-0x150]
       mov      r13, gword ptr [rcx+8*rdi]
       test     r13, r13
       je       G_M000_IG41
       mov      rcx, 0x7FF7BBF5C4BC
       call     CORINFO_HELP_COUNTPROFILE32
       lea      r12, bword ptr [r13+0x10]
       mov      r13d, dword ptr [r13+0x08]
 
G_M000_IG26:                ;; offset=0x03C9
       cmp      r13d, r15d
       jg       G_M000_IG37
       mov      rcx, 0x7FF7BBF5C448
       call     CORINFO_HELP_COUNTPROFILE32
       mov      eax, r13d
       shl      rax, 2
       mov      qword ptr [rbp-0x168], rax
       mov      r8, rax
       mov      rcx, r14
       mov      rdx, r12
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF5C484
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12, qword ptr [rbp-0x168]
       add      r14, r12
       sub      r15d, r13d
       inc      edi
       cmp      edi, ebx
       jl       G_M000_IG25
 
G_M000_IG27:                ;; offset=0x0424
       mov      rcx, 0x7FF7BBF91F58
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG28:                ;; offset=0x0433
       mov      rcx, 0x7FF7BBF91F5C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, dword ptr [rbp-0x158]
       cmp      ebx, dword ptr [rbp-0x60]
       ja       G_M000_IG42
       mov      rcx, 0x7FF7BBF91FCC
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rdi, bword ptr [rbp-0x68]
       cmp      ebx, r15d
       ja       G_M000_IG43
       mov      rcx, 0x7FF7BBF92000
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r8d, ebx
       shl      r8, 2
       mov      rcx, r14
       mov      rdx, rdi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG29:                ;; offset=0x048F
       mov      rcx, 0x7FF7BBF91F14
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, dword ptr [rbp-0x160]
       test     ebx, ebx
       je       SHORT G_M000_IG31
 
G_M000_IG30:                ;; offset=0x04A8
       mov      rcx, 0x7FF7BBF92038
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, [rbp-0x160]
       mov      edx, ebx
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:ReturnArrays(int):this]
 
G_M000_IG31:                ;; offset=0x04C6
       mov      rcx, 0x7FF7BBF9203C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      gword ptr [rbp-0x178], rsi
       jmp      G_M000_IG46
 
G_M000_IG32:                ;; offset=0x04E1
       mov      rcx, 0x7FF7BBF91B68
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG49
 
G_M000_IG33:                ;; offset=0x04F5
       mov      rcx, 0x7FF7BBF91F50
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG28
 
G_M000_IG34:                ;; offset=0x0509
       mov      rcx, 0x7FF7BBF91F10
       call     CORINFO_HELP_COUNTPROFILE32
       test     byte  ptr [(reloc 0x7ff7bbf3e708)], 1
       je       G_M000_IG45
 
G_M000_IG35:                ;; offset=0x0525
       mov      rcx, 0x2476D400BC8
       mov      rsi, gword ptr [rcx]
       jmp      G_M000_IG29
 
G_M000_IG36:                ;; offset=0x0537
       mov      rcx, 0x7FF7BBF5A340
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rbx, rbx
       xor      edi, edi
       jmp      G_M000_IG22
 
G_M000_IG37:                ;; offset=0x054F
       mov      rcx, 0x7FF7BBF5C44C
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG38:                ;; offset=0x055E
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG39:                ;; offset=0x0565
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG40:                ;; offset=0x056C
       mov      rcx, 0x7FF7BBF91F90
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG39
 
G_M000_IG41:                ;; offset=0x057D
       mov      rcx, 0x7FF7BBF5C4B8
       call     CORINFO_HELP_COUNTPROFILE32
       xor      r12, r12
       xor      r13d, r13d
       jmp      G_M000_IG26
 
G_M000_IG42:                ;; offset=0x0597
       mov      rcx, 0x7FF7BBF91FC8
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG39
 
G_M000_IG43:                ;; offset=0x05A8
       mov      rcx, 0x7FF7BBF92004
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG38
 
G_M000_IG44:                ;; offset=0x05B9
       call     CORINFO_HELP_OVERFLOW
       int3     
 
G_M000_IG45:                ;; offset=0x05BF
       mov      rcx, 0x7FF7BBF3E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG35
 
G_M000_IG46:                ;; offset=0x05D4
       call     G_M000_IG55
       nop      
 
G_M000_IG47:                ;; offset=0x05DA
       mov      rcx, 0x7FF7BBF91EA0
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x178]
 
G_M000_IG48:                ;; offset=0x05F0
       add      rsp, 360
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG49:                ;; offset=0x0604
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG51
 
G_M000_IG50:                ;; offset=0x060E
       mov      rcx, 0x7FF7BBF91D88
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF91D90
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBB80188
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG51:                ;; offset=0x0647
       mov      rcx, 0x7FF7BBF91E98
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF91E9C
       call     CORINFO_HELP_COUNTPROFILE32
       test     byte  ptr [(reloc 0x7ff7bbf3e708)], 1
       je       SHORT G_M000_IG54
 
G_M000_IG52:                ;; offset=0x066E
       mov      rax, 0x2476D400BC8
       mov      rax, gword ptr [rax]
 
G_M000_IG53:                ;; offset=0x067B
       add      rsp, 360
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG54:                ;; offset=0x068F
       mov      rcx, 0x7FF7BBF3E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      SHORT G_M000_IG52
 
G_M000_IG55:                ;; offset=0x06A1
       sub      rsp, 40
 
G_M000_IG56:                ;; offset=0x06A5
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG58
 
G_M000_IG57:                ;; offset=0x06AF
       mov      rcx, 0x7FF7BBF91D88
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF91D90
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBB80188
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG58:                ;; offset=0x06E8
       mov      rcx, 0x7FF7BBF91E98
       call     CORINFO_HELP_COUNTPROFILE32
       nop      
 
G_M000_IG59:                ;; offset=0x06F8
       add      rsp, 40
       ret      
 
; Total bytes of code 1789

; Assembly listing for method System.Collections.Generic.SegmentedArrayBuilder`1[int]:ToArray():int[]:this (Instrumented Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; partially interruptible
; with Synthesized PGO: fgCalledCount is 18
; 11 inlinees with PGO data; 13 single block inlinees; 3 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbp
       push     rbx
       sub      rsp, 56
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0013
       mov      esi, dword ptr [rbx+0x04]
       add      esi, dword ptr [rbx+0x08]
       jo       G_M000_IG23
       test     esi, esi
       je       G_M000_IG22
       cmp      esi, 512
       jl       G_M000_IG11
       mov      rcx, 0x7FF7BBF5C37C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF5C380
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, esi
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rdi, rax
 
G_M000_IG03:                ;; offset=0x005E
       test     rdi, rdi
       je       G_M000_IG12
       mov      rcx, 0x7FF7BBF5A344
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rsi, bword ptr [rdi+0x10]
       mov      ebp, dword ptr [rdi+0x08]
 
G_M000_IG04:                ;; offset=0x007D
       mov      r14, rsi
       mov      r15d, ebp
       mov      r13d, dword ptr [rbx]
       test     r13d, r13d
       je       G_M000_IG08
       mov      r14, bword ptr [rbx+0xE8]
       mov      r15d, dword ptr [rbx+0xF0]
       cmp      r15d, ebp
       jg       G_M000_IG13
       mov      rcx, 0x7FF7BBF5C448
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12d, r15d
       shl      r12, 2
       mov      r8, r12
       mov      rcx, rsi
       mov      rdx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF5C484
       call     CORINFO_HELP_COUNTPROFILE32
       add      rsi, r12
       mov      r14, rsi
       sub      ebp, r15d
       mov      r15d, ebp
       dec      r13d
       je       G_M000_IG17
       lea      rsi, bword ptr [rbx+0x10]
       cmp      r13d, 27
       ja       G_M000_IG16
       mov      rcx, 0x7FF7BBF91F94
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebp, r13d
       xor      r13d, r13d
 
G_M000_IG05:                ;; offset=0x0112
       mov      rcx, 0x7FF7BBF91F54
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12, gword ptr [rsi+8*r13]
       test     r12, r12
       je       G_M000_IG18
       mov      rcx, 0x7FF7BBF5C4BC
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rax, bword ptr [r12+0x10]
       mov      r12d, dword ptr [r12+0x08]
 
G_M000_IG06:                ;; offset=0x0147
       cmp      r12d, r15d
       mov      bword ptr [rsp+0x28], rax
       jg       G_M000_IG13
       mov      rcx, 0x7FF7BBF5C448
       call     CORINFO_HELP_COUNTPROFILE32
       mov      eax, r12d
       shl      rax, 2
       mov      qword ptr [rsp+0x30], rax
       mov      r8, rax
       mov      rcx, r14
       mov      rdx, bword ptr [rsp+0x28]
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF5C484
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, qword ptr [rsp+0x30]
       add      r14, rcx
       sub      r15d, r12d
       inc      r13d
       cmp      r13d, ebp
       jl       G_M000_IG05
 
G_M000_IG07:                ;; offset=0x01A7
       mov      rcx, 0x7FF7BBF91F58
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG08:                ;; offset=0x01B6
       mov      rcx, 0x7FF7BBF91F5C
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rsi, bword ptr [rbx+0xF8]
       mov      ebx, dword ptr [rbx+0x08]
       cmp      ebx, dword ptr [rsi+0x08]
       ja       G_M000_IG20
       mov      rcx, 0x7FF7BBF91FCC
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rsi, bword ptr [rsi]
       cmp      ebx, r15d
       ja       G_M000_IG21
       mov      rcx, 0x7FF7BBF92000
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r8d, ebx
       shl      r8, 2
       mov      rcx, r14
       mov      rdx, rsi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG09:                ;; offset=0x0215
       mov      rcx, 0x7FF7BBF91F14
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, rdi
 
G_M000_IG10:                ;; offset=0x0227
       add      rsp, 56
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG11:                ;; offset=0x0238
       mov      rcx, 0x7FF7BBF5C378
       call     CORINFO_HELP_COUNTPROFILE32
       movsxd   rdx, esi
       mov      rcx, 0x7FF7BBC7CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rdi, rax
       jmp      G_M000_IG03
 
G_M000_IG12:                ;; offset=0x0261
       mov      rcx, 0x7FF7BBF5A340
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rsi, rsi
       xor      ebp, ebp
       jmp      G_M000_IG04
 
G_M000_IG13:                ;; offset=0x0279
       mov      rcx, 0x7FF7BBF5C44C
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG14:                ;; offset=0x0288
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG15:                ;; offset=0x028F
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG16:                ;; offset=0x0296
       mov      rcx, 0x7FF7BBF91F90
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG15
 
G_M000_IG17:                ;; offset=0x02A7
       mov      rcx, 0x7FF7BBF91F50
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG08
 
G_M000_IG18:                ;; offset=0x02BB
       mov      rcx, 0x7FF7BBF5C4B8
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rax, rax
       mov      bword ptr [rsp+0x28], rax
 
G_M000_IG19:                ;; offset=0x02D1
       mov      r12d, eax
       mov      rax, bword ptr [rsp+0x28]
       jmp      G_M000_IG06
 
G_M000_IG20:                ;; offset=0x02DE
       mov      rcx, 0x7FF7BBF91FC8
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG15
 
G_M000_IG21:                ;; offset=0x02EF
       mov      rcx, 0x7FF7BBF92004
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG14
 
G_M000_IG22:                ;; offset=0x0300
       mov      rcx, 0x7FF7BBF91F10
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF3E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       mov      rcx, 0x2476D400BC8
       mov      rdi, gword ptr [rcx]
       jmp      G_M000_IG09
 
G_M000_IG23:                ;; offset=0x0331
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 823

; Assembly listing for method System.Linq.Enumerable:ToArray[int](System.Collections.Generic.IEnumerable`1[int]):int[] (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Dynamic PGO
; rsp based frame
; fully interruptible
; with Dynamic PGO: fgCalledCount is 7681
; 0 inlinees with PGO data; 1 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbx
       sub      rsp, 32
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0008
       mov      rcx, rbx
       test     rcx, rcx
       je       SHORT G_M000_IG04
 
G_M000_IG03:                ;; offset=0x0010
       mov      rdx, 0x7FF7BBF25B30
       cmp      qword ptr [rcx], rdx
       jne      SHORT G_M000_IG06
 
G_M000_IG04:                ;; offset=0x001F
       test     rcx, rcx
       je       SHORT G_M000_IG09
       mov      rax, 0x7FF7BBF25B30
       cmp      qword ptr [rcx], rax
       jne      SHORT G_M000_IG07
 
G_M000_IG05:                ;; offset=0x0033
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this]
 
G_M000_IG06:                ;; offset=0x003E
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBEF4610
       call     CORINFO_HELP_ISINSTANCEOFCLASS
       mov      rcx, rax
       jmp      SHORT G_M000_IG04
 
G_M000_IG07:                ;; offset=0x0055
       mov      rax, qword ptr [rcx]
       mov      rax, qword ptr [rax+0x48]
 
G_M000_IG08:                ;; offset=0x005C
       add      rsp, 32
       pop      rbx
       tail.jmp [rax+0x30]System.Linq.Enumerable+Iterator`1[int]:ToArray():int[]:this
 
G_M000_IG09:                ;; offset=0x0065
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBDB6348
       call     [CORINFO_HELP_ISINSTANCEOFINTERFACE]
       test     rax, rax
       je       SHORT G_M000_IG11
       mov      rcx, rax
 
G_M000_IG10:                ;; offset=0x0080
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
 
G_M000_IG11:                ;; offset=0x008B
       mov      rcx, rbx
 
G_M000_IG12:                ;; offset=0x008E
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable:<ToArray>g__EnumerableToArray|333_0[int](System.Collections.Generic.IEnumerable`1[int]):int[]]
 
; Total bytes of code 153

; Assembly listing for method System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 7617
; 19 inlinees with PGO data; 41 single block inlinees; 3 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbx
       sub      rsp, 344
       lea      rbp, [rsp+0x190]
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rbp-0x160], xmm4
       mov      rax, -240
 
G_M000_IG82:                ;; offset=0x0031
       vmovdqa  xmmword ptr [rbp+rax-0x60], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x50], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x40], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG82
       mov      qword ptr [rbp-0x60], rax
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0050
       mov      rcx, gword ptr [rbx+0x18]
       mov      rax, 0x7FF7BBF21268
       cmp      qword ptr [rcx], rax
       jne      G_M000_IG69
       cmp      dword ptr [rcx+0x0C], 0
       jne      G_M000_IG68
       mov      eax, dword ptr [rcx+0x08]
       mov      rdx, qword ptr GS:[0x0058]
       mov      rdx, qword ptr [rdx+0x48]
       add      rdx, 608
       cmp      eax, dword ptr [rdx+0x10]
       jne      G_M000_IG68
 
G_M000_IG03:                ;; offset=0x0091
       mov      dword ptr [rcx+0x0C], 1
 
G_M000_IG04:                ;; offset=0x0098
       mov      gword ptr [rbp-0x170], rcx
 
G_M000_IG05:                ;; offset=0x009F
       mov      esi, dword ptr [rbx+0x14]
       xor      edi, edi
       cmp      edi, esi
       jb       G_M000_IG43
 
G_M000_IG06:                ;; offset=0x00AC
       mov      rdx, 0x7FF7BBF21268
       mov      rcx, gword ptr [rbp-0x170]
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG47
       mov      rsi, rcx
       mov      edi, dword ptr [rsi+0x0C]
       dec      edi
       mov      r14, gword ptr [rsi+0x18]
       cmp      dword ptr [r14+0x08], edi
       jbe      G_M000_IG46
 
G_M000_IG07:                ;; offset=0x00DC
       mov      edx, edi
       lea      rdx, bword ptr [r14+8*rdx+0x10]
       mov      r15d, dword ptr [rdx]
       movzx    r13, byte  ptr [rdx+0x04]
       mov      edi, dword ptr [rsi+0x0C]
       lea      edx, [rdi+0x01]
       mov      dword ptr [rsi+0x0C], edx
       mov      rax, gword ptr [rsi+0x20]
       mov      rdx, 0x7FF7BBE52BB0
       cmp      qword ptr [rax+0x18], rdx
       jne      G_M000_IG44
       mov      r12d, r13d
 
G_M000_IG08:                ;; offset=0x010F
       test     r12d, r12d
       jne      SHORT G_M000_IG10
 
G_M000_IG09:                ;; offset=0x0114
       cmp      dword ptr [r14+0x08], edi
       ja       SHORT G_M000_IG07
       jmp      G_M000_IG46
 
G_M000_IG10:                ;; offset=0x011F
       mov      rax, gword ptr [rsi+0x28]
       mov      rdx, 0x7FF7BBE52BC8
       cmp      qword ptr [rax+0x18], rdx
       jne      G_M000_IG45
 
G_M000_IG11:                ;; offset=0x0137
       mov      dword ptr [rsi+0x10], r15d
 
G_M000_IG12:                ;; offset=0x013B
       mov      edx, dword ptr [rbx+0x28]
       lea      esi, [rdx+0x01]
       sub      esi, dword ptr [rbx+0x14]
       dec      esi
       xor      ebx, ebx
       mov      eax, 0xFFFFFFFF80000000
       cmp      edx, -1
       cmove    ebx, eax
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rbp-0x58], ymm0
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rbp-0x150], ymm0
       vmovdqu  ymmword ptr [rbp-0x130], ymm0
       vmovdqu  ymmword ptr [rbp-0x110], ymm0
       vmovdqu  ymmword ptr [rbp-0xF0], ymm0
       vmovdqu  ymmword ptr [rbp-0xD0], ymm0
       vmovdqu  ymmword ptr [rbp-0xB0], ymm0
       vmovdqu  ymmword ptr [rbp-0x98], ymm0
       xor      edx, edx
       mov      qword ptr [rbp-0x160], rdx
 
G_M000_IG13:                ;; offset=0x01A1
       mov      dword ptr [rbp-0x158], edx
       lea      rdx, bword ptr [rbp-0x58]
       mov      bword ptr [rbp-0x78], rdx
       mov      dword ptr [rbp-0x70], 8
       lea      rdx, bword ptr [rbp-0x58]
       mov      bword ptr [rbp-0x68], rdx
       mov      dword ptr [rbp-0x60], 8
       mov      rdx, 0x7FF7BBF21268
       mov      rcx, gword ptr [rbp-0x170]
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG26
       jmp      SHORT G_M000_IG17
 
G_M000_IG14:                ;; offset=0x01E1
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG19
 
G_M000_IG15:                ;; offset=0x01F0
       mov      rdi, gword ptr [r13+0x28]
       mov      rdx, 0x7FF7BBE52BC8
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG50
 
G_M000_IG16:                ;; offset=0x0208
       mov      dword ptr [r13+0x10], r14d
       mov      rcx, gword ptr [rbp-0x170]
 
G_M000_IG17:                ;; offset=0x0213
       dec      esi
       mov      edx, dword ptr [rcx+0x10]
       mov      rdi, bword ptr [rbp-0x68]
       mov      r14d, dword ptr [rbp-0x60]
       mov      r15d, dword ptr [rbp-0x158]
       cmp      r15d, r14d
       jae      SHORT G_M000_IG14
 
G_M000_IG18:                ;; offset=0x022C
       mov      eax, r15d
       mov      dword ptr [rdi+4*rax], edx
       mov      edx, dword ptr [rbp-0x158]
       inc      edx
       mov      dword ptr [rbp-0x158], edx
 
G_M000_IG19:                ;; offset=0x0240
       cmp      esi, ebx
       jl       G_M000_IG34
 
G_M000_IG20:                ;; offset=0x0248
       mov      rcx, gword ptr [rbp-0x170]
       mov      r13, rcx
       mov      r12d, dword ptr [r13+0x0C]
       dec      r12d
       mov      r15, gword ptr [r13+0x18]
       mov      edi, dword ptr [r15+0x08]
       cmp      edi, r12d
       jbe      G_M000_IG51
 
G_M000_IG21:                ;; offset=0x026A
       mov      edx, r12d
       lea      rax, bword ptr [r15+8*rdx+0x10]
       mov      r14d, dword ptr [rax]
       movzx    r12, byte  ptr [rax+0x04]
       mov      r8d, dword ptr [r13+0x0C]
       lea      edx, [r8+0x01]
       mov      dword ptr [r13+0x0C], edx
       mov      dword ptr [rbp-0x164], r8d
       mov      r9, gword ptr [r13+0x20]
       mov      rdx, 0x7FF7BBE52BB0
       cmp      qword ptr [r9+0x18], rdx
       jne      G_M000_IG49
       mov      r11d, r12d
 
G_M000_IG22:                ;; offset=0x02A8
       test     r11d, r11d
       jne      G_M000_IG15
 
G_M000_IG23:                ;; offset=0x02B1
       mov      r10d, dword ptr [rbp-0x164]
       cmp      edi, r10d
       mov      r12d, r10d
       ja       SHORT G_M000_IG21
       jmp      G_M000_IG51
 
G_M000_IG24:                ;; offset=0x02C5
       mov      rdi, gword ptr [r13+0x28]
       mov      rdx, 0x7FF7BBE52BC8
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG57
 
G_M000_IG25:                ;; offset=0x02DD
       mov      dword ptr [r13+0x10], r14d
 
G_M000_IG26:                ;; offset=0x02E1
       mov      rcx, gword ptr [rbp-0x170]
       dec      esi
       mov      r11, 0x7FF7BBF21268
       cmp      qword ptr [rcx], r11
       jne      G_M000_IG52
       mov      edx, dword ptr [rcx+0x10]
 
G_M000_IG27:                ;; offset=0x0300
       mov      rdi, bword ptr [rbp-0x68]
       mov      r14d, dword ptr [rbp-0x60]
       mov      r15d, dword ptr [rbp-0x158]
       cmp      r15d, r14d
       jae      G_M000_IG53
 
G_M000_IG28:                ;; offset=0x0318
       mov      eax, r15d
       mov      dword ptr [rdi+4*rax], edx
       mov      edx, dword ptr [rbp-0x158]
       inc      edx
       mov      dword ptr [rbp-0x158], edx
 
G_M000_IG29:                ;; offset=0x032C
       cmp      esi, ebx
       jl       G_M000_IG34
 
G_M000_IG30:                ;; offset=0x0334
       mov      rdx, 0x7FF7BBF21268
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG54
       mov      r13, rcx
       mov      r10d, dword ptr [r13+0x0C]
       dec      r10d
       mov      r12d, r10d
       mov      r15, gword ptr [r13+0x18]
       mov      edi, dword ptr [r15+0x08]
       cmp      edi, r12d
       jbe      G_M000_IG56
 
G_M000_IG31:                ;; offset=0x0365
       mov      edx, r12d
       lea      rax, bword ptr [r15+8*rdx+0x10]
       mov      r14d, dword ptr [rax]
       movzx    r12, byte  ptr [rax+0x04]
       mov      r8d, dword ptr [r13+0x0C]
       lea      edx, [r8+0x01]
       mov      dword ptr [r13+0x0C], edx
       mov      dword ptr [rbp-0x164], r8d
       mov      r9, gword ptr [r13+0x20]
       mov      rdx, 0x7FF7BBE52BB0
       cmp      qword ptr [r9+0x18], rdx
       jne      G_M000_IG55
       mov      r11d, r12d
 
G_M000_IG32:                ;; offset=0x03A3
       test     r11d, r11d
       jne      G_M000_IG24
 
G_M000_IG33:                ;; offset=0x03AC
       mov      eax, dword ptr [rbp-0x164]
       cmp      edi, eax
       mov      r12d, eax
       ja       SHORT G_M000_IG31
       jmp      G_M000_IG56
 
G_M000_IG34:                ;; offset=0x03BE
       mov      edx, dword ptr [rbp-0x15C]
       add      edx, dword ptr [rbp-0x158]
       jo       G_M000_IG63
       test     edx, edx
       je       G_M000_IG64
       cmp      edx, 512
       jl       G_M000_IG58
       mov      ecx, edx
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG35:                ;; offset=0x03F1
       test     rbx, rbx
       je       G_M000_IG59
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG36:                ;; offset=0x0401
       mov      r14, rsi
       mov      r15d, edi
       mov      r13d, dword ptr [rbp-0x160]
       test     r13d, r13d
       je       G_M000_IG39
       mov      rdx, bword ptr [rbp-0x78]
       mov      r14d, dword ptr [rbp-0x70]
       cmp      r14d, edi
       jg       G_M000_IG60
       mov      r8d, r14d
       shl      r8, 2
       mov      rcx, rsi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      r8d, r14d
       lea      r8, bword ptr [rsi+4*r8]
       sub      edi, r14d
       mov      r15d, edi
       mov      r14, r8
       dec      r13d
       je       SHORT G_M000_IG39
       cmp      r13d, 27
       ja       G_M000_IG61
       mov      esi, r13d
       xor      edi, edi
 
G_M000_IG37:                ;; offset=0x045C
       lea      r8, bword ptr [rbp-0x150]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG62
       lea      rdx, bword ptr [r8+0x10]
       mov      r13d, dword ptr [r8+0x08]
 
G_M000_IG38:                ;; offset=0x0478
       cmp      r13d, r15d
       jg       G_M000_IG60
       mov      r12d, r13d
       shl      r12, 2
       mov      r8, r12
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      r14, r12
       sub      r15d, r13d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG37
 
G_M000_IG39:                ;; offset=0x04A0
       mov      r8d, dword ptr [rbp-0x158]
       cmp      r8d, dword ptr [rbp-0x60]
       ja       G_M000_IG61
       mov      rdx, bword ptr [rbp-0x68]
       cmp      r8d, r15d
       ja       G_M000_IG60
       shl      r8, 2
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG40:                ;; offset=0x04CB
       cmp      dword ptr [rbp-0x160], 0
       je       G_M000_IG65
       xor      esi, esi
       mov      edi, 27
 
G_M000_IG41:                ;; offset=0x04DF
       lea      rcx, bword ptr [rbp-0x150]
       mov      rdx, gword ptr [rcx+rsi]
       test     rdx, rdx
       je       G_M000_IG65
 
G_M000_IG42:                ;; offset=0x04F3
       mov      rcx, 0x2476D400BB0
       mov      rcx, gword ptr [rcx]
       xor      r8d, r8d
       call     [System.Buffers.SharedArrayPool`1[int]:Return(int[],bool):this]
       add      rsi, 8
       dec      edi
       jne      SHORT G_M000_IG41
       jmp      G_M000_IG65
 
G_M000_IG43:                ;; offset=0x0516
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBB80280
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG70
       inc      edi
       cmp      edi, esi
       jb       SHORT G_M000_IG43
       jmp      G_M000_IG06
 
G_M000_IG44:                ;; offset=0x053D
       mov      edx, r13d
       shl      rdx, 32
       mov      r8d, r15d
       or       rdx, r8
       mov      rcx, gword ptr [rax+0x10]
       call     [rax+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r12d, eax
       jmp      G_M000_IG08
 
G_M000_IG45:                ;; offset=0x0559
       mov      edx, r13d
       shl      rdx, 32
       mov      r8d, r15d
       or       rdx, r8
       mov      rcx, gword ptr [rax+0x10]
       call     [rax+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r15d, eax
       jmp      G_M000_IG11
 
G_M000_IG46:                ;; offset=0x0575
       mov      rcx, rsi
       call     [System.Linq.Enumerable+Iterator`1[int]:Dispose():this]
       xor      esi, esi
       jmp      SHORT G_M000_IG48
 
G_M000_IG47:                ;; offset=0x0582
       mov      r11, 0x7FF7BBB80260
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       mov      esi, eax
 
G_M000_IG48:                ;; offset=0x0591
       test     esi, esi
       je       G_M000_IG70
       jmp      G_M000_IG12
 
G_M000_IG49:                ;; offset=0x059E
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [r9+0x10]
       call     [r9+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r11d, eax
       jmp      G_M000_IG22
 
G_M000_IG50:                ;; offset=0x05BB
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r14d, eax
       jmp      G_M000_IG16
 
G_M000_IG51:                ;; offset=0x05D7
       xor      r11d, r11d
       mov      dword ptr [r13+0x10], r11d
       mov      dword ptr [r13+0x0C], -1
       jmp      G_M000_IG34
 
G_M000_IG52:                ;; offset=0x05EB
       mov      r11, 0x7FF7BBB80268
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      edx, eax
       mov      rcx, gword ptr [rbp-0x170]
       jmp      G_M000_IG27
 
G_M000_IG53:                ;; offset=0x0606
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       mov      rcx, gword ptr [rbp-0x170]
       jmp      G_M000_IG29
 
G_M000_IG54:                ;; offset=0x061F
       mov      r11, 0x7FF7BBB80270
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       jne      G_M000_IG26
       jmp      G_M000_IG34
 
G_M000_IG55:                ;; offset=0x0639
       mov      edx, r12d
       shl      rdx, 32
       mov      r8d, r14d
       or       rdx, r8
       mov      rcx, gword ptr [r9+0x10]
       call     [r9+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r11d, eax
       jmp      G_M000_IG32
 
G_M000_IG56:                ;; offset=0x0656
       xor      edx, edx
       mov      dword ptr [r13+0x10], edx
       mov      dword ptr [r13+0x0C], -1
       jmp      G_M000_IG34
 
G_M000_IG57:                ;; offset=0x0669
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r14d, eax
       jmp      G_M000_IG25
 
G_M000_IG58:                ;; offset=0x0685
       movsxd   rdx, edx
       mov      rcx, 0x7FF7BBC7CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG35
 
G_M000_IG59:                ;; offset=0x069F
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG36
 
G_M000_IG60:                ;; offset=0x06A8
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG61:                ;; offset=0x06AF
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG62:                ;; offset=0x06B6
       xor      rdx, rdx
       xor      r13d, r13d
       jmp      G_M000_IG38
 
G_M000_IG63:                ;; offset=0x06C0
       call     CORINFO_HELP_OVERFLOW
       int3     
 
G_M000_IG64:                ;; offset=0x06C6
       mov      rcx, 0x7FF7BBF3E680
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       mov      rcx, 0x2476D400BC8
       mov      rbx, gword ptr [rcx]
       jmp      G_M000_IG40
 
G_M000_IG65:                ;; offset=0x06E7
       mov      rcx, 0x7FF7BBF21268
       mov      rax, gword ptr [rbp-0x170]
       cmp      qword ptr [rax], rcx
       jne      SHORT G_M000_IG71
       xor      ecx, ecx
       mov      dword ptr [rax+0x10], ecx
       mov      dword ptr [rax+0x0C], -1
 
G_M000_IG66:                ;; offset=0x0709
       mov      rax, rbx
 
G_M000_IG67:                ;; offset=0x070C
       add      rsp, 344
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG68:                ;; offset=0x0720
       call     [System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:Clone():System.Linq.Enumerable+Iterator`1[int]:this]
       mov      rcx, rax
       jmp      G_M000_IG03
 
G_M000_IG69:                ;; offset=0x072E
       mov      r11, 0x7FF7BBB80258
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      rcx, rax
       jmp      G_M000_IG04
 
G_M000_IG70:                ;; offset=0x0743
       call     G_M000_IG76
       jmp      SHORT G_M000_IG72
 
G_M000_IG71:                ;; offset=0x074A
       mov      rcx, rax
       mov      r11, 0x7FF7BBB80278
       call     [r11]System.IDisposable:Dispose():this
       jmp      SHORT G_M000_IG66
 
G_M000_IG72:                ;; offset=0x075C
       test     byte  ptr [(reloc 0x7ff7bbf3e708)], 1
       jne      SHORT G_M000_IG74
 
G_M000_IG73:                ;; offset=0x0765
       mov      rcx, 0x7FF7BBF3E680
       call     CORINFO_HELP_GET_GCSTATIC_BASE
 
G_M000_IG74:                ;; offset=0x0774
       mov      rax, 0x2476D400BC8
       mov      rax, gword ptr [rax]
 
G_M000_IG75:                ;; offset=0x0781
       add      rsp, 344
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG76:                ;; offset=0x0795
       sub      rsp, 40
 
G_M000_IG77:                ;; offset=0x0799
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG80
 
G_M000_IG78:                ;; offset=0x07A3
       mov      rcx, 0x7FF7BBF21268
       mov      rax, gword ptr [rbp-0x170]
       cmp      qword ptr [rax], rcx
       jne      SHORT G_M000_IG79
       xor      ecx, ecx
       mov      dword ptr [rax+0x10], ecx
       mov      dword ptr [rax+0x0C], -1
       jmp      SHORT G_M000_IG80
 
G_M000_IG79:                ;; offset=0x07C7
       mov      rcx, rax
       mov      r11, 0x7FF7BBB80278
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG80:                ;; offset=0x07D7
       nop      
 
G_M000_IG81:                ;; offset=0x07D8
       add      rsp, 40
       ret      
 
; Total bytes of code 2013

