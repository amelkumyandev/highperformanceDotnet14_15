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
       mov      rcx, 0x7FF7BBC9CC48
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
       mov      rdx, 0x7FF7BBF4BA00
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
       mov      rcx, 0x7FF7BBF4BB08
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp+0x20]
       mov      gword ptr [rbp-0x1A8], rax
       mov      rcx, gword ptr [rbp-0x1A8]
       mov      rdx, 0x7FF7BBF4BB10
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
       mov      rcx, 0x7FF7BBF4BC18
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
       mov      rcx, 0x7FF7BBF4BC1C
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
       mov      rdx, 0x7FF7BBE72BB0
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
       mov      rdx, 0x7FF7BBE72BC8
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
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG36
       mov      eax, r13d
 
G_M000_IG14:                ;; offset=0x0163
       test     eax, eax
       je       SHORT G_M000_IG12
 
G_M000_IG15:                ;; offset=0x0167
       mov      rdx, 0x7FF7BBE72BC8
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
       test     byte  ptr [(reloc 0x7ff7bbf5e708)], 1
       je       G_M000_IG42
 
G_M000_IG20:                ;; offset=0x01CB
       mov      rcx, 0x284E1000BC8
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
       mov      rcx, 0x7FF7BBC9CC48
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
       mov      rcx, 0x7FF7BBF5E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG20
 
G_M000_IG43:                ;; offset=0x03B1
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG44:                ;; offset=0x03B7
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 957

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray():int[]:this (Instrumented Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier0 code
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
       mov      rdx, 0x7FF7BBF4BA00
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
       mov      rcx, 0x7FF7BBF4BB08
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp+0x20]
       mov      gword ptr [rbp-0x1A8], rax
       mov      rcx, gword ptr [rbp-0x1A8]
       mov      rdx, 0x7FF7BBF4BB10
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
       mov      rcx, 0x7FF7BBF4BC18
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
       mov      rcx, 0x7FF7BBF4BC1C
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
; with Synthesized PGO: fgCalledCount is 5
; 11 inlinees with PGO data; 21 single block inlinees; 6 inlinees without PGO data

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
       jge      G_M000_IG31
 
G_M000_IG03:                ;; offset=0x006D
       test     rsi, rsi
       je       G_M000_IG12
 
G_M000_IG04:                ;; offset=0x0076
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG12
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
       jge      G_M000_IG31
 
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
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG34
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
       inc      r14d
       cmp      r14d, ebp
       jge      G_M000_IG31
 
G_M000_IG12:                ;; offset=0x011D
       cmp      r14d, ebp
       jae      G_M000_IG43
       mov      edx, r14d
       lea      rdx, bword ptr [rdi+8*rdx]
       mov      r15d, dword ptr [rdx]
       movzx    r13, byte  ptr [rdx+0x04]
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG35
       mov      eax, r13d
 
G_M000_IG13:                ;; offset=0x014C
       test     eax, eax
       je       SHORT G_M000_IG11
 
G_M000_IG14:                ;; offset=0x0150
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG36
       mov      edx, r15d
 
G_M000_IG15:                ;; offset=0x0167
       mov      r12, bword ptr [rsp+0x208]
       mov      eax, dword ptr [rsp+0x210]
       mov      r8d, dword ptr [rsp+0x118]
       cmp      r8d, eax
       jae      G_M000_IG37
 
G_M000_IG16:                ;; offset=0x0187
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x118]
       inc      ecx
       mov      dword ptr [rsp+0x118], ecx
       jmp      G_M000_IG11
 
G_M000_IG17:                ;; offset=0x01A3
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG18:                ;; offset=0x01AE
       test     rbx, rbx
       je       G_M000_IG38
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG19:                ;; offset=0x01BE
       mov      rbp, rsi
       mov      r14d, edi
       mov      r15d, dword ptr [rsp+0x110]
       test     r15d, r15d
       je       G_M000_IG24
 
G_M000_IG20:                ;; offset=0x01D5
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
       je       SHORT G_M000_IG24
 
G_M000_IG21:                ;; offset=0x0210
       cmp      r15d, 27
       ja       G_M000_IG40
       mov      esi, r15d
       xor      edi, edi
 
G_M000_IG22:                ;; offset=0x021F
       lea      r8, bword ptr [rsp+0x120]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG41
       lea      rdx, bword ptr [r8+0x10]
       mov      r15d, dword ptr [r8+0x08]
 
G_M000_IG23:                ;; offset=0x023C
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
       jl       SHORT G_M000_IG22
 
G_M000_IG24:                ;; offset=0x0264
       mov      r8d, dword ptr [rsp+0x118]
       cmp      r8d, dword ptr [rsp+0x210]
       ja       G_M000_IG40
       mov      rdx, bword ptr [rsp+0x208]
       cmp      r8d, r14d
       ja       G_M000_IG39
       shl      r8, 2
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG25:                ;; offset=0x0298
       mov      edx, dword ptr [rsp+0x110]
       test     edx, edx
       je       SHORT G_M000_IG27
 
G_M000_IG26:                ;; offset=0x02A3
       lea      rcx, [rsp+0x110]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:ReturnArrays(int):this]
 
G_M000_IG27:                ;; offset=0x02B1
       mov      rax, rbx
 
G_M000_IG28:                ;; offset=0x02B4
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
 
G_M000_IG29:                ;; offset=0x02C8
       test     byte  ptr [(reloc 0x7ff7bbf5e708)], 1
       je       G_M000_IG42
 
G_M000_IG30:                ;; offset=0x02D5
       mov      rcx, 0x284E1000BC8
       mov      rbx, gword ptr [rcx]
       jmp      SHORT G_M000_IG25
 
G_M000_IG31:                ;; offset=0x02E4
       mov      ecx, dword ptr [rsp+0x114]
       add      ecx, dword ptr [rsp+0x118]
       jo       G_M000_IG44
       test     ecx, ecx
       je       SHORT G_M000_IG29
 
G_M000_IG32:                ;; offset=0x02FC
       cmp      ecx, 512
       jge      G_M000_IG17
 
G_M000_IG33:                ;; offset=0x0308
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG18
 
G_M000_IG34:                ;; offset=0x0322
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG09
 
G_M000_IG35:                ;; offset=0x033D
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rsi+0x10]
       call     [rsi+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       jmp      G_M000_IG13
 
G_M000_IG36:                ;; offset=0x0356
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG15
 
G_M000_IG37:                ;; offset=0x0371
       lea      rcx, [rsp+0x110]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG11
 
G_M000_IG38:                ;; offset=0x0384
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG19
 
G_M000_IG39:                ;; offset=0x038D
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG40:                ;; offset=0x0394
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG41:                ;; offset=0x039B
       xor      rdx, rdx
       xor      r15d, r15d
       jmp      G_M000_IG23
 
G_M000_IG42:                ;; offset=0x03A5
       mov      rcx, 0x7FF7BBF5E680
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG30
 
G_M000_IG43:                ;; offset=0x03BA
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG44:                ;; offset=0x03C0
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 966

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
       mov      rdx, 0x7FF7BBFABDF0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBF14610
       call     CORINFO_HELP_ISINSTANCEOFCLASS
       mov      rsi, rax
       test     rsi, rsi
       jne      SHORT G_M000_IG05
 
G_M000_IG03:                ;; offset=0x0035
       mov      rcx, 0x7FF7BBFAC008
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rbx
       mov      rdx, 0x7FF7BBFAC010
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBDD6348
       call     [CORINFO_HELP_ISINSTANCEOFINTERFACE]
       mov      rsi, rax
       test     rsi, rsi
       je       SHORT G_M000_IG07
       mov      rcx, 0x7FF7BBFAC118
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
 
G_M000_IG04:                ;; offset=0x0083
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
 
G_M000_IG05:                ;; offset=0x008F
       mov      rcx, 0x7FF7BBFABEF8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
       mov      rdx, 0x7FF7BBFABF00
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
       mov      rcx, 0x7FF7BBFAC11C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rbx
 
G_M000_IG08:                ;; offset=0x00D6
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [System.Linq.Enumerable:<ToArray>g__EnumerableToArray|333_0[int](System.Collections.Generic.IEnumerable`1[int]):int[]]
 
; Total bytes of code 226

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray():int[]:this (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 100
; No PGO data
; 14 inlinees with PGO data; 26 single block inlinees; 6 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbp
       push     rbx
       sub      rsp, 328
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rsp+0x20], xmm4
       mov      rax, -240
 
G_M000_IG51:                ;; offset=0x0027
       vmovdqa  xmmword ptr [rsp+rax+0x120], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x130], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x140], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG51
       mov      qword ptr [rsp+0x120], rax
 
G_M000_IG02:                ;; offset=0x0050
       mov      rdx, gword ptr [rcx+0x18]
       test     rdx, rdx
       je       G_M000_IG39
       lea      rbx, bword ptr [rdx+0x10]
       mov      esi, dword ptr [rdx+0x08]
 
G_M000_IG03:                ;; offset=0x0064
       mov      rdi, gword ptr [rcx+0x20]
       mov      rbp, gword ptr [rcx+0x28]
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rsp+0x128], ymm0
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rsp+0x30], ymm0
       vmovdqu  ymmword ptr [rsp+0x50], ymm0
       vmovdqu  ymmword ptr [rsp+0x70], ymm0
       vmovdqu  ymmword ptr [rsp+0x90], ymm0
       vmovdqu  ymmword ptr [rsp+0xB0], ymm0
       vmovdqu  ymmword ptr [rsp+0xD0], ymm0
       vmovdqu  ymmword ptr [rsp+0xE8], ymm0
       xor      edx, edx
       mov      qword ptr [rsp+0x20], rdx
 
G_M000_IG04:                ;; offset=0x00BA
       mov      dword ptr [rsp+0x28], edx
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x108], rdx
       mov      dword ptr [rsp+0x110], 8
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x118], rdx
       mov      dword ptr [rsp+0x120], 8
       test     esi, esi
       je       G_M000_IG36
 
G_M000_IG05:                ;; offset=0x00FC
       test     rdi, rdi
       je       G_M000_IG41
 
G_M000_IG06:                ;; offset=0x0105
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG41
 
G_M000_IG07:                ;; offset=0x0119
       xor      edi, edi
       jmp      SHORT G_M000_IG10
 
G_M000_IG08:                ;; offset=0x011D
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
 
G_M000_IG09:                ;; offset=0x012E
       add      rdi, 8
       dec      esi
       je       G_M000_IG36
 
G_M000_IG10:                ;; offset=0x013A
       lea      r14, bword ptr [rbx+rdi]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      eax, r13d
       test     eax, eax
       je       SHORT G_M000_IG09
 
G_M000_IG11:                ;; offset=0x014D
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbp+0x18], rdx
       jne      G_M000_IG40
       mov      edx, r15d
 
G_M000_IG12:                ;; offset=0x0164
       mov      r12, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jb       SHORT G_M000_IG08
 
G_M000_IG13:                ;; offset=0x017D
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG09
 
G_M000_IG14:                ;; offset=0x018A
       add      r12, 8
       dec      esi
       je       G_M000_IG36
 
G_M000_IG15:                ;; offset=0x0196
       lea      r14, bword ptr [rbx+r12]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG42
       mov      eax, r13d
 
G_M000_IG16:                ;; offset=0x01B9
       test     eax, eax
       je       SHORT G_M000_IG14
 
G_M000_IG17:                ;; offset=0x01BD
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbp+0x18], rdx
       jne      G_M000_IG43
       mov      edx, r15d
 
G_M000_IG18:                ;; offset=0x01D4
       mov      rcx, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jae      G_M000_IG44
 
G_M000_IG19:                ;; offset=0x01F1
       mov      eax, r8d
       mov      dword ptr [rcx+4*rax], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
       jmp      SHORT G_M000_IG14
 
G_M000_IG20:                ;; offset=0x0203
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG21:                ;; offset=0x020E
       test     rbx, rbx
       je       G_M000_IG45
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG22:                ;; offset=0x021E
       mov      rbp, rsi
       mov      r14d, edi
       mov      r15d, dword ptr [rsp+0x20]
       test     r15d, r15d
       je       G_M000_IG27
 
G_M000_IG23:                ;; offset=0x0232
       mov      rdx, bword ptr [rsp+0x108]
       mov      ebp, dword ptr [rsp+0x110]
       cmp      ebp, edi
       jg       G_M000_IG46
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
       je       SHORT G_M000_IG27
 
G_M000_IG24:                ;; offset=0x026D
       cmp      r15d, 27
       ja       G_M000_IG47
       mov      esi, r15d
       xor      edi, edi
 
G_M000_IG25:                ;; offset=0x027C
       lea      r8, bword ptr [rsp+0x30]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG48
       lea      rdx, bword ptr [r8+0x10]
       mov      r15d, dword ptr [r8+0x08]
 
G_M000_IG26:                ;; offset=0x0296
       cmp      r15d, r14d
       jg       G_M000_IG46
       mov      r13d, r15d
       shl      r13, 2
       mov      r8, r13
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      rbp, r13
       sub      r14d, r15d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG25
 
G_M000_IG27:                ;; offset=0x02BE
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, dword ptr [rsp+0x120]
       ja       G_M000_IG47
       mov      rdx, bword ptr [rsp+0x118]
       cmp      r8d, r14d
       ja       G_M000_IG46
       shl      r8, 2
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG28:                ;; offset=0x02EF
       cmp      dword ptr [rsp+0x20], 0
       je       SHORT G_M000_IG32
 
G_M000_IG29:                ;; offset=0x02F6
       xor      esi, esi
       mov      edi, 27
 
G_M000_IG30:                ;; offset=0x02FD
       lea      rcx, bword ptr [rsp+0x30]
       mov      rdx, gword ptr [rcx+rsi]
       test     rdx, rdx
       je       SHORT G_M000_IG32
 
G_M000_IG31:                ;; offset=0x030B
       mov      rcx, 0x284E1000BB0
       mov      rcx, gword ptr [rcx]
       xor      r8d, r8d
       call     [System.Buffers.SharedArrayPool`1[int]:Return(int[],bool):this]
       add      rsi, 8
       dec      edi
       jne      SHORT G_M000_IG30
 
G_M000_IG32:                ;; offset=0x0329
       mov      rax, rbx
 
G_M000_IG33:                ;; offset=0x032C
       add      rsp, 328
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG34:                ;; offset=0x0340
       test     byte  ptr [(reloc 0x7ff7bbf5e708)], 1
       je       G_M000_IG49
 
G_M000_IG35:                ;; offset=0x034D
       mov      rcx, 0x284E1000BC8
       mov      rbx, gword ptr [rcx]
       jmp      SHORT G_M000_IG28
 
G_M000_IG36:                ;; offset=0x035C
       mov      ecx, dword ptr [rsp+0x24]
       add      ecx, dword ptr [rsp+0x28]
       jo       G_M000_IG50
       test     ecx, ecx
       je       SHORT G_M000_IG34
 
G_M000_IG37:                ;; offset=0x036E
       cmp      ecx, 512
       jge      G_M000_IG20
 
G_M000_IG38:                ;; offset=0x037A
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG21
 
G_M000_IG39:                ;; offset=0x0394
       xor      rbx, rbx
       xor      esi, esi
       jmp      G_M000_IG03
 
G_M000_IG40:                ;; offset=0x039D
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbp+0x10]
       call     [rbp+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG12
 
G_M000_IG41:                ;; offset=0x03B8
       xor      r12d, r12d
       jmp      G_M000_IG15
 
G_M000_IG42:                ;; offset=0x03C0
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       jmp      G_M000_IG16
 
G_M000_IG43:                ;; offset=0x03D9
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbp+0x10]
       call     [rbp+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG18
 
G_M000_IG44:                ;; offset=0x03F4
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG14
 
G_M000_IG45:                ;; offset=0x0404
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG22
 
G_M000_IG46:                ;; offset=0x040D
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG47:                ;; offset=0x0414
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG48:                ;; offset=0x041B
       xor      rdx, rdx
       xor      r15d, r15d
       jmp      G_M000_IG26
 
G_M000_IG49:                ;; offset=0x0425
       mov      rcx, 0x7FF7BBF5E680
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      G_M000_IG35
 
G_M000_IG50:                ;; offset=0x0439
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 1087

; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray(System.ReadOnlySpan`1[Chapter10Reading],System.Func`2[Chapter10Reading,bool],System.Func`2[Chapter10Reading,int]):int[] (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 4
; 12 inlinees with PGO data; 25 single block inlinees; 6 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbp
       push     rbx
       sub      rsp, 328
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rsp+0x20], xmm4
       mov      rax, -240
 
G_M000_IG48:                ;; offset=0x0027
       vmovdqa  xmmword ptr [rsp+rax+0x120], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x130], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x140], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG48
       mov      qword ptr [rsp+0x120], rax
       mov      rsi, rdx
       mov      rbx, r8
 
G_M000_IG02:                ;; offset=0x0056
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rsp+0x128], ymm0
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x108], rdx
       mov      dword ptr [rsp+0x110], 8
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x118], rdx
       mov      dword ptr [rsp+0x120], 8
       mov      rdi, bword ptr [rcx]
       mov      ebp, dword ptr [rcx+0x08]
       test     ebp, ebp
       je       G_M000_IG34
 
G_M000_IG03:                ;; offset=0x00A7
       test     rsi, rsi
       je       G_M000_IG38
 
G_M000_IG04:                ;; offset=0x00B0
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG38
 
G_M000_IG05:                ;; offset=0x00C4
       xor      esi, esi
       jmp      SHORT G_M000_IG08
 
G_M000_IG06:                ;; offset=0x00C8
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
 
G_M000_IG07:                ;; offset=0x00D9
       add      rsi, 8
       dec      ebp
       je       G_M000_IG34
 
G_M000_IG08:                ;; offset=0x00E5
       lea      r14, bword ptr [rdi+rsi]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      eax, r13d
       test     eax, eax
       je       SHORT G_M000_IG07
 
G_M000_IG09:                ;; offset=0x00F8
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG37
       mov      edx, r15d
 
G_M000_IG10:                ;; offset=0x010F
       mov      r12, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jb       SHORT G_M000_IG06
 
G_M000_IG11:                ;; offset=0x0128
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG07
 
G_M000_IG12:                ;; offset=0x0135
       add      r12, 8
       dec      ebp
       je       G_M000_IG34
 
G_M000_IG13:                ;; offset=0x0141
       lea      r14, bword ptr [rdi+r12]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG39
       mov      eax, r13d
 
G_M000_IG14:                ;; offset=0x0164
       test     eax, eax
       je       SHORT G_M000_IG12
 
G_M000_IG15:                ;; offset=0x0168
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbx+0x18], rdx
       jne      G_M000_IG40
       mov      edx, r15d
 
G_M000_IG16:                ;; offset=0x017F
       mov      rcx, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jae      G_M000_IG41
 
G_M000_IG17:                ;; offset=0x019C
       mov      eax, r8d
       mov      dword ptr [rcx+4*rax], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
       jmp      SHORT G_M000_IG12
 
G_M000_IG18:                ;; offset=0x01AE
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG19:                ;; offset=0x01B9
       test     rbx, rbx
       je       G_M000_IG42
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG20:                ;; offset=0x01C9
       mov      rbp, rsi
       mov      r14d, edi
       mov      r15d, dword ptr [rsp+0x20]
       test     r15d, r15d
       je       G_M000_IG25
 
G_M000_IG21:                ;; offset=0x01DD
       mov      rdx, bword ptr [rsp+0x108]
       mov      ebp, dword ptr [rsp+0x110]
       cmp      ebp, edi
       jg       G_M000_IG43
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
       je       SHORT G_M000_IG25
 
G_M000_IG22:                ;; offset=0x0218
       cmp      r15d, 27
       ja       G_M000_IG44
       mov      esi, r15d
       xor      edi, edi
 
G_M000_IG23:                ;; offset=0x0227
       lea      r8, bword ptr [rsp+0x30]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG45
       lea      rdx, bword ptr [r8+0x10]
       mov      r15d, dword ptr [r8+0x08]
 
G_M000_IG24:                ;; offset=0x0241
       cmp      r15d, r14d
       jg       G_M000_IG43
       mov      r13d, r15d
       shl      r13, 2
       mov      r8, r13
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      rbp, r13
       sub      r14d, r15d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG23
 
G_M000_IG25:                ;; offset=0x0269
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, dword ptr [rsp+0x120]
       ja       G_M000_IG44
       mov      rdx, bword ptr [rsp+0x118]
       cmp      r8d, r14d
       ja       G_M000_IG43
       shl      r8, 2
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG26:                ;; offset=0x029A
       cmp      dword ptr [rsp+0x20], 0
       je       SHORT G_M000_IG30
 
G_M000_IG27:                ;; offset=0x02A1
       xor      esi, esi
       mov      edi, 27
 
G_M000_IG28:                ;; offset=0x02A8
       lea      rcx, bword ptr [rsp+0x30]
       mov      rdx, gword ptr [rcx+rsi]
       test     rdx, rdx
       je       SHORT G_M000_IG30
 
G_M000_IG29:                ;; offset=0x02B6
       mov      rcx, 0x284E1000BB0
       mov      rcx, gword ptr [rcx]
       xor      r8d, r8d
       call     [System.Buffers.SharedArrayPool`1[int]:Return(int[],bool):this]
       add      rsi, 8
       dec      edi
       jne      SHORT G_M000_IG28
 
G_M000_IG30:                ;; offset=0x02D4
       mov      rax, rbx
 
G_M000_IG31:                ;; offset=0x02D7
       add      rsp, 328
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG32:                ;; offset=0x02EB
       test     byte  ptr [(reloc 0x7ff7bbf5e708)], 1
       je       G_M000_IG46
 
G_M000_IG33:                ;; offset=0x02F8
       mov      rcx, 0x284E1000BC8
       mov      rbx, gword ptr [rcx]
       jmp      SHORT G_M000_IG26
 
G_M000_IG34:                ;; offset=0x0307
       mov      ecx, dword ptr [rsp+0x24]
       add      ecx, dword ptr [rsp+0x28]
       jo       G_M000_IG47
       test     ecx, ecx
       je       SHORT G_M000_IG32
 
G_M000_IG35:                ;; offset=0x0319
       cmp      ecx, 512
       jge      G_M000_IG18
 
G_M000_IG36:                ;; offset=0x0325
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG19
 
G_M000_IG37:                ;; offset=0x033F
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG10
 
G_M000_IG38:                ;; offset=0x035A
       xor      r12d, r12d
       jmp      G_M000_IG13
 
G_M000_IG39:                ;; offset=0x0362
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rsi+0x10]
       call     [rsi+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       jmp      G_M000_IG14
 
G_M000_IG40:                ;; offset=0x037B
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbx+0x10]
       call     [rbx+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG16
 
G_M000_IG41:                ;; offset=0x0396
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG12
 
G_M000_IG42:                ;; offset=0x03A6
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG20
 
G_M000_IG43:                ;; offset=0x03AF
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG44:                ;; offset=0x03B6
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG45:                ;; offset=0x03BD
       xor      rdx, rdx
       xor      r15d, r15d
       jmp      G_M000_IG24
 
G_M000_IG46:                ;; offset=0x03C7
       mov      rcx, 0x7FF7BBF5E680
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      G_M000_IG33
 
G_M000_IG47:                ;; offset=0x03DB
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 993

; Assembly listing for method System.Linq.Enumerable:ToArray[int](System.Collections.Generic.IEnumerable`1[int]):int[] (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 746
; 14 inlinees with PGO data; 28 single block inlinees; 6 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     r15
       push     r14
       push     r13
       push     r12
       push     rdi
       push     rsi
       push     rbp
       push     rbx
       sub      rsp, 328
       vxorps   xmm4, xmm4, xmm4
       vmovdqa  xmmword ptr [rsp+0x20], xmm4
       mov      rax, -240
 
G_M000_IG59:                ;; offset=0x0027
       vmovdqa  xmmword ptr [rsp+rax+0x120], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x130], xmm4
       vmovdqa  xmmword ptr [rsp+rax+0x140], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG59
       mov      qword ptr [rsp+0x120], rax
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0053
       mov      rcx, rbx
       test     rcx, rcx
       je       SHORT G_M000_IG04
 
G_M000_IG03:                ;; offset=0x005B
       mov      rdx, 0x7FF7BBF41268
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG41
 
G_M000_IG04:                ;; offset=0x006E
       test     rcx, rcx
       je       G_M000_IG54
       mov      rdx, 0x7FF7BBF41268
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG53
       mov      rdx, gword ptr [rcx+0x18]
       test     rdx, rdx
       je       G_M000_IG42
       lea      rbx, bword ptr [rdx+0x10]
       mov      esi, dword ptr [rdx+0x08]
 
G_M000_IG05:                ;; offset=0x009E
       mov      rdi, gword ptr [rcx+0x20]
       mov      rbp, gword ptr [rcx+0x28]
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rsp+0x128], ymm0
       vxorps   ymm0, ymm0, ymm0
       vmovdqu  ymmword ptr [rsp+0x30], ymm0
       vmovdqu  ymmword ptr [rsp+0x50], ymm0
       vmovdqu  ymmword ptr [rsp+0x70], ymm0
       vmovdqu  ymmword ptr [rsp+0x90], ymm0
       vmovdqu  ymmword ptr [rsp+0xB0], ymm0
       vmovdqu  ymmword ptr [rsp+0xD0], ymm0
       vmovdqu  ymmword ptr [rsp+0xE8], ymm0
       xor      edx, edx
       mov      qword ptr [rsp+0x20], rdx
 
G_M000_IG06:                ;; offset=0x00F4
       mov      dword ptr [rsp+0x28], edx
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x108], rdx
       mov      dword ptr [rsp+0x110], 8
       lea      rdx, bword ptr [rsp+0x128]
       mov      bword ptr [rsp+0x118], rdx
       mov      dword ptr [rsp+0x120], 8
       test     esi, esi
       je       G_M000_IG38
 
G_M000_IG07:                ;; offset=0x0136
       test     rdi, rdi
       je       G_M000_IG44
 
G_M000_IG08:                ;; offset=0x013F
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG44
 
G_M000_IG09:                ;; offset=0x0153
       xor      edi, edi
       jmp      SHORT G_M000_IG12
 
G_M000_IG10:                ;; offset=0x0157
       mov      ecx, r8d
       mov      dword ptr [r12+4*rcx], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
 
G_M000_IG11:                ;; offset=0x0168
       add      rdi, 8
       dec      esi
       je       G_M000_IG38
 
G_M000_IG12:                ;; offset=0x0174
       lea      r14, bword ptr [rbx+rdi]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      eax, r13d
       test     eax, eax
       je       SHORT G_M000_IG11
 
G_M000_IG13:                ;; offset=0x0187
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbp+0x18], rdx
       jne      G_M000_IG43
       mov      edx, r15d
 
G_M000_IG14:                ;; offset=0x019E
       mov      r12, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jb       SHORT G_M000_IG10
 
G_M000_IG15:                ;; offset=0x01B7
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG11
 
G_M000_IG16:                ;; offset=0x01C4
       add      r12, 8
       dec      esi
       je       G_M000_IG38
 
G_M000_IG17:                ;; offset=0x01D0
       lea      r14, bword ptr [rbx+r12]
       mov      r15d, dword ptr [r14]
       movzx    r13, byte  ptr [r14+0x04]
       mov      rdx, 0x7FF7BBE72BB0
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG45
       mov      eax, r13d
 
G_M000_IG18:                ;; offset=0x01F3
       test     eax, eax
       je       SHORT G_M000_IG16
 
G_M000_IG19:                ;; offset=0x01F7
       mov      rdx, 0x7FF7BBE72BC8
       cmp      qword ptr [rbp+0x18], rdx
       jne      G_M000_IG46
       mov      edx, r15d
 
G_M000_IG20:                ;; offset=0x020E
       mov      rcx, bword ptr [rsp+0x118]
       mov      eax, dword ptr [rsp+0x120]
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, eax
       jae      G_M000_IG47
 
G_M000_IG21:                ;; offset=0x022B
       mov      eax, r8d
       mov      dword ptr [rcx+4*rax], edx
       mov      ecx, dword ptr [rsp+0x28]
       inc      ecx
       mov      dword ptr [rsp+0x28], ecx
       jmp      SHORT G_M000_IG16
 
G_M000_IG22:                ;; offset=0x023D
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG23:                ;; offset=0x0248
       test     rbx, rbx
       je       G_M000_IG48
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG24:                ;; offset=0x0258
       mov      rbp, rsi
       mov      r14d, edi
       mov      r15d, dword ptr [rsp+0x20]
       test     r15d, r15d
       je       G_M000_IG29
 
G_M000_IG25:                ;; offset=0x026C
       mov      rdx, bword ptr [rsp+0x108]
       mov      ebp, dword ptr [rsp+0x110]
       cmp      ebp, edi
       jg       G_M000_IG49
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
       je       SHORT G_M000_IG29
 
G_M000_IG26:                ;; offset=0x02A7
       cmp      r15d, 27
       ja       G_M000_IG50
       mov      esi, r15d
       xor      edi, edi
 
G_M000_IG27:                ;; offset=0x02B6
       lea      r8, bword ptr [rsp+0x30]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG51
       lea      rdx, bword ptr [r8+0x10]
       mov      r15d, dword ptr [r8+0x08]
 
G_M000_IG28:                ;; offset=0x02D0
       cmp      r15d, r14d
       jg       G_M000_IG49
       mov      r13d, r15d
       shl      r13, 2
       mov      r8, r13
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      rbp, r13
       sub      r14d, r15d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG27
 
G_M000_IG29:                ;; offset=0x02F8
       mov      r8d, dword ptr [rsp+0x28]
       cmp      r8d, dword ptr [rsp+0x120]
       ja       G_M000_IG50
       mov      rdx, bword ptr [rsp+0x118]
       cmp      r8d, r14d
       ja       G_M000_IG49
       shl      r8, 2
       mov      rcx, rbp
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG30:                ;; offset=0x0329
       cmp      dword ptr [rsp+0x20], 0
       je       SHORT G_M000_IG34
 
G_M000_IG31:                ;; offset=0x0330
       xor      esi, esi
       mov      edi, 27
 
G_M000_IG32:                ;; offset=0x0337
       lea      rcx, bword ptr [rsp+0x30]
       mov      rdx, gword ptr [rcx+rsi]
       test     rdx, rdx
       je       SHORT G_M000_IG34
 
G_M000_IG33:                ;; offset=0x0345
       mov      rcx, 0x284E1000BB0
       mov      rcx, gword ptr [rcx]
       xor      r8d, r8d
       call     [System.Buffers.SharedArrayPool`1[int]:Return(int[],bool):this]
       add      rsi, 8
       dec      edi
       jne      SHORT G_M000_IG32
 
G_M000_IG34:                ;; offset=0x0363
       mov      rax, rbx
 
G_M000_IG35:                ;; offset=0x0366
       add      rsp, 328
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG36:                ;; offset=0x037A
       test     byte  ptr [(reloc 0x7ff7bbf5e708)], 1
       je       G_M000_IG52
 
G_M000_IG37:                ;; offset=0x0387
       mov      rcx, 0x284E1000BC8
       mov      rbx, gword ptr [rcx]
       jmp      SHORT G_M000_IG30
 
G_M000_IG38:                ;; offset=0x0396
       mov      ecx, dword ptr [rsp+0x24]
       add      ecx, dword ptr [rsp+0x28]
       jo       G_M000_IG58
       test     ecx, ecx
       je       SHORT G_M000_IG36
 
G_M000_IG39:                ;; offset=0x03A8
       cmp      ecx, 512
       jge      G_M000_IG22
 
G_M000_IG40:                ;; offset=0x03B4
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG23
 
G_M000_IG41:                ;; offset=0x03CE
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBF14610
       call     CORINFO_HELP_ISINSTANCEOFCLASS
       mov      rcx, rax
       jmp      G_M000_IG04
 
G_M000_IG42:                ;; offset=0x03E8
       xor      rbx, rbx
       xor      esi, esi
       jmp      G_M000_IG05
 
G_M000_IG43:                ;; offset=0x03F1
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbp+0x10]
       call     [rbp+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG14
 
G_M000_IG44:                ;; offset=0x040C
       xor      r12d, r12d
       jmp      G_M000_IG17
 
G_M000_IG45:                ;; offset=0x0414
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       jmp      G_M000_IG18
 
G_M000_IG46:                ;; offset=0x042D
       mov      edx, r13d
       shl      rdx, 32
       mov      ecx, r15d
       or       rdx, rcx
       mov      rcx, gword ptr [rbp+0x10]
       call     [rbp+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      edx, eax
       jmp      G_M000_IG20
 
G_M000_IG47:                ;; offset=0x0448
       lea      rcx, [rsp+0x20]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG16
 
G_M000_IG48:                ;; offset=0x0458
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG24
 
G_M000_IG49:                ;; offset=0x0461
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG50:                ;; offset=0x0468
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG51:                ;; offset=0x046F
       xor      rdx, rdx
       xor      r15d, r15d
       jmp      G_M000_IG28
 
G_M000_IG52:                ;; offset=0x0479
       mov      rcx, 0x7FF7BBF5E680
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      G_M000_IG37
 
G_M000_IG53:                ;; offset=0x048D
       mov      rax, qword ptr [rcx]
       mov      rax, qword ptr [rax+0x48]
       call     [rax+0x30]System.Linq.Enumerable+Iterator`1[int]:ToArray():int[]:this
       mov      rbx, rax
       jmp      G_M000_IG34
 
G_M000_IG54:                ;; offset=0x049F
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBDD6348
       call     CORINFO_HELP_ISINSTANCEOFINTERFACE
       test     rax, rax
       je       SHORT G_M000_IG56
       mov      rcx, rax
       call     [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
       nop      
 
G_M000_IG55:                ;; offset=0x04C0
       add      rsp, 328
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG56:                ;; offset=0x04D4
       mov      rcx, rbx
       call     [System.Linq.Enumerable:<ToArray>g__EnumerableToArray|333_0[int](System.Collections.Generic.IEnumerable`1[int]):int[]]
       nop      
 
G_M000_IG57:                ;; offset=0x04DE
       add      rsp, 328
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG58:                ;; offset=0x04F2
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 1272

