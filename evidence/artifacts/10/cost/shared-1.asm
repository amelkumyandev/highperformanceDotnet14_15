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
       mov      rdx, 0x7FF7BBF3B528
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
       mov      rcx, 0x7FF7BBF3B630
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp+0x20]
       mov      gword ptr [rbp-0x1A8], rax
       mov      rcx, gword ptr [rbp-0x1A8]
       mov      rdx, 0x7FF7BBF3B638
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
       mov      rcx, 0x7FF7BBF3B740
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
       mov      rcx, 0x7FF7BBF3B744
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

; Assembly listing for method PrefixBenchmarks:Consume(System.Collections.Generic.IEnumerable`1[int]):long (Instrumented Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier0 code
; rbp based frame
; fully interruptible
; compiling with minopt

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       sub      rsp, 192
       lea      rbp, [rsp+0xC0]
       xor      eax, eax
       mov      qword ptr [rbp-0x98], rax
       vxorps   xmm4, xmm4, xmm4
       vmovdqu  ymmword ptr [rbp-0x90], ymm4
       vmovdqu  ymmword ptr [rbp-0x70], ymm4
       vmovdqa  xmmword ptr [rbp-0x50], xmm4
       mov      qword ptr [rbp-0x40], rax
       mov      gword ptr [rbp+0x10], rcx
 
G_M000_IG02:                ;; offset=0x0037
       mov      dword ptr [rbp-0x74], 0x3E8
       xor      eax, eax
       mov      qword ptr [rbp-0x40], rax
       mov      rax, gword ptr [rbp+0x10]
       mov      gword ptr [rbp-0x58], rax
       mov      rcx, gword ptr [rbp-0x58]
       mov      rdx, 0x7FF7BBF50920
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x58]
       mov      gword ptr [rbp-0x80], rax
       mov      rcx, gword ptr [rbp-0x80]
       mov      r11, 0x7FF7BBBA0118
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      gword ptr [rbp-0x48], rax
 
G_M000_IG03:                ;; offset=0x007C
       jmp      SHORT G_M000_IG05
 
G_M000_IG04:                ;; offset=0x007E
       mov      rcx, 0x7FF7BBF50A28
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x60], rax
       mov      rcx, gword ptr [rbp-0x60]
       mov      rdx, 0x7FF7BBF50A30
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x60]
       mov      gword ptr [rbp-0x88], rax
       mov      rcx, gword ptr [rbp-0x88]
       mov      r11, 0x7FF7BBBA0128
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      dword ptr [rbp-0x4C], eax
       movsxd   rax, dword ptr [rbp-0x4C]
       add      rax, qword ptr [rbp-0x40]
       mov      qword ptr [rbp-0x40], rax
 
G_M000_IG05:                ;; offset=0x00D6
       mov      eax, dword ptr [rbp-0x74]
       dec      eax
       mov      dword ptr [rbp-0x74], eax
       cmp      dword ptr [rbp-0x74], 0
       jg       SHORT G_M000_IG07
 
G_M000_IG06:                ;; offset=0x00E4
       lea      rcx, [rbp-0x74]
       mov      edx, 24
       call     CORINFO_HELP_PATCHPOINT
       jmp      rax
 
G_M000_IG07:                ;; offset=0x00F4
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x68], rax
       mov      rcx, gword ptr [rbp-0x68]
       mov      rdx, 0x7FF7BBF50B38
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x68]
       mov      gword ptr [rbp-0x90], rax
       mov      rcx, gword ptr [rbp-0x90]
       mov      r11, 0x7FF7BBBA0120
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       jne      G_M000_IG04
 
G_M000_IG08:                ;; offset=0x0136
       call     G_M000_IG11
       nop      
 
G_M000_IG09:                ;; offset=0x013C
       mov      rcx, 0x7FF7BBF50D54
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, qword ptr [rbp-0x40]
 
G_M000_IG10:                ;; offset=0x014F
       add      rsp, 192
       pop      rbp
       ret      
 
G_M000_IG11:                ;; offset=0x0158
       sub      rsp, 40
 
G_M000_IG12:                ;; offset=0x015C
       cmp      gword ptr [rbp-0x48], 0
       je       SHORT G_M000_IG13
       mov      rcx, 0x7FF7BBF50C40
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x70], rax
       mov      rcx, gword ptr [rbp-0x70]
       mov      rdx, 0x7FF7BBF50C48
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x70]
       mov      gword ptr [rbp-0x98], rax
       mov      rcx, gword ptr [rbp-0x98]
       mov      r11, 0x7FF7BBBA0130
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG13:                ;; offset=0x01AC
       mov      rcx, 0x7FF7BBF50D50
       call     CORINFO_HELP_COUNTPROFILE32
       nop      
 
G_M000_IG14:                ;; offset=0x01BC
       add      rsp, 40
       ret      
 
; Total bytes of code 449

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
       mov      rdx, 0x7FF7BBE72B08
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
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG36
       mov      eax, r13d
 
G_M000_IG14:                ;; offset=0x0163
       test     eax, eax
       je       SHORT G_M000_IG12
 
G_M000_IG15:                ;; offset=0x0167
       mov      rdx, 0x7FF7BBE72B20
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
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       G_M000_IG42
 
G_M000_IG20:                ;; offset=0x01CB
       mov      rcx, 0x1D4C1000BC0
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
       mov      rcx, 0x7FF7BBF5E280
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG20
 
G_M000_IG43:                ;; offset=0x03B1
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG44:                ;; offset=0x03B7
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 957

; Assembly listing for method PrefixBenchmarks:Consume(System.Collections.Generic.IEnumerable`1[int]):long (Tier1-OSR)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1-OSR code
; OSR variant for entry point 0x18
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 10
; 1 inlinees with PGO data; 6 single block inlinees; 1 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rax
       mov      rax, qword ptr [rbp]
       push     rax
       sub      rsp, 80
       mov      qword ptr [rsp+0x118], r15
       mov      qword ptr [rsp+0x110], r14
       mov      qword ptr [rsp+0x108], rdi
       mov      qword ptr [rsp+0x100], rsi
       mov      qword ptr [rsp+0xF8], rbx
       lea      rbp, [rsp+0x50]
       mov      rbx, qword ptr [rbp+0x90]
 
G_M000_IG02:                ;; offset=0x003E
       cmp      gword ptr [rbp+0x88], 0
       je       G_M000_IG07
 
G_M000_IG03:                ;; offset=0x004C
       mov      rcx, gword ptr [rbp+0x88]
       mov      rsi, qword ptr [rcx]
       mov      rdi, 0x7FF7BBF33AF8
       cmp      rsi, rdi
       jne      G_M000_IG07
 
G_M000_IG04:                ;; offset=0x0069
       mov      rcx, gword ptr [rbp+0x88]
       mov      r14d, dword ptr [rcx+0x0C]
       dec      r14d
       mov      rcx, gword ptr [rbp+0x88]
       mov      ecx, dword ptr [rcx+0x20]
       mov      r11, gword ptr [rbp+0x88]
       sub      ecx, dword ptr [r11+0x14]
       cmp      ecx, r14d
       jb       G_M000_IG09
 
G_M000_IG05:                ;; offset=0x0095
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, 0x7FF7BBBA0168
       call     [r11]System.Collections.Generic.ICollection`1[int]:get_Count():int:this
       mov      rdx, gword ptr [rbp+0x88]
       mov      edx, dword ptr [rdx+0x14]
       sub      eax, edx
       cmp      eax, r14d
       jle      G_M000_IG09
 
G_M000_IG06:                ;; offset=0x00C2
       add      edx, r14d
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, 0x7FF7BBBA0170
       call     [r11]System.Collections.Generic.IList`1[int]:get_Item(int):int:this
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x10], eax
       mov      rcx, gword ptr [rbp+0x88]
       inc      dword ptr [rcx+0x0C]
       mov      rcx, gword ptr [rbp+0x88]
       mov      r15d, dword ptr [rcx+0x10]
       movsxd   rcx, r15d
       add      rbx, rcx
       jmp      G_M000_IG04
 
G_M000_IG07:                ;; offset=0x0107
       mov      rcx, gword ptr [rbp+0x88]
       mov      rsi, qword ptr [rcx]
       mov      rdi, 0x7FF7BBF33AF8
       cmp      rsi, rdi
       jne      SHORT G_M000_IG10
       mov      rcx, gword ptr [rbp+0x88]
       mov      r14d, dword ptr [rcx+0x0C]
       dec      r14d
       mov      rcx, gword ptr [rbp+0x88]
       mov      ecx, dword ptr [rcx+0x20]
       mov      r11, gword ptr [rbp+0x88]
       sub      ecx, dword ptr [r11+0x14]
       cmp      ecx, r14d
       jb       SHORT G_M000_IG09
 
G_M000_IG08:                ;; offset=0x0148
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, 0x7FF7BBBA0168
       call     [r11]System.Collections.Generic.ICollection`1[int]:get_Count():int:this
       mov      rdx, gword ptr [rbp+0x88]
       mov      edx, dword ptr [rdx+0x14]
       sub      eax, edx
       cmp      eax, r14d
       jg       SHORT G_M000_IG11
 
G_M000_IG09:                ;; offset=0x0171
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
       jmp      SHORT G_M000_IG14
 
G_M000_IG10:                ;; offset=0x018F
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA0158
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       jne      SHORT G_M000_IG12
       jmp      SHORT G_M000_IG14
 
G_M000_IG11:                ;; offset=0x01A9
       add      edx, r14d
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, 0x7FF7BBBA0170
       call     [r11]System.Collections.Generic.IList`1[int]:get_Item(int):int:this
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x10], eax
       mov      rcx, gword ptr [rbp+0x88]
       inc      dword ptr [rcx+0x0C]
       mov      rcx, gword ptr [rbp+0x88]
       mov      r15d, dword ptr [rcx+0x10]
       jmp      SHORT G_M000_IG13
 
G_M000_IG12:                ;; offset=0x01E5
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA0160
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      r15d, eax
 
G_M000_IG13:                ;; offset=0x01FC
       movsxd   rcx, r15d
       add      rbx, rcx
       jmp      G_M000_IG07
 
G_M000_IG14:                ;; offset=0x0207
       cmp      rsi, rdi
       jne      SHORT G_M000_IG18
 
G_M000_IG15:                ;; offset=0x020C
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
 
G_M000_IG16:                ;; offset=0x0228
       mov      rax, rbx
 
G_M000_IG17:                ;; offset=0x022B
       add      rsp, 248
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG18:                ;; offset=0x023B
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA0150
       call     [r11]System.IDisposable:Dispose():this
       jmp      SHORT G_M000_IG16
 
G_M000_IG19:                ;; offset=0x0251
       sub      rsp, 40
 
G_M000_IG20:                ;; offset=0x0255
       cmp      gword ptr [rbp+0x88], 0
       je       SHORT G_M000_IG24
 
G_M000_IG21:                ;; offset=0x025F
       mov      rcx, gword ptr [rbp+0x88]
       mov      rsi, qword ptr [rcx]
       mov      rdi, 0x7FF7BBF33AF8
       cmp      rsi, rdi
       jne      SHORT G_M000_IG23
 
G_M000_IG22:                ;; offset=0x0278
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
       jmp      SHORT G_M000_IG24
 
G_M000_IG23:                ;; offset=0x0296
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA0150
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG24:                ;; offset=0x02AA
       nop      
 
G_M000_IG25:                ;; offset=0x02AB
       add      rsp, 40
       ret      
 
; Total bytes of code 688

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
       mov      rdx, 0x7FF7BBF3B528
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
       mov      rcx, 0x7FF7BBF3B630
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp+0x20]
       mov      gword ptr [rbp-0x1A8], rax
       mov      rcx, gword ptr [rbp-0x1A8]
       mov      rdx, 0x7FF7BBF3B638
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
       mov      rcx, 0x7FF7BBF3B740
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
       mov      rcx, 0x7FF7BBF3B744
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

; Assembly listing for method PrefixBenchmarks:Consume(System.Collections.Generic.IEnumerable`1[int]):long (Instrumented Tier0)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier0 code
; rbp based frame
; fully interruptible
; compiling with minopt

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       sub      rsp, 192
       lea      rbp, [rsp+0xC0]
       xor      eax, eax
       mov      qword ptr [rbp-0x98], rax
       vxorps   xmm4, xmm4, xmm4
       vmovdqu  ymmword ptr [rbp-0x90], ymm4
       vmovdqu  ymmword ptr [rbp-0x70], ymm4
       vmovdqa  xmmword ptr [rbp-0x50], xmm4
       mov      qword ptr [rbp-0x40], rax
       mov      gword ptr [rbp+0x10], rcx
 
G_M000_IG02:                ;; offset=0x0037
       mov      dword ptr [rbp-0x74], 0x3E8
       xor      eax, eax
       mov      qword ptr [rbp-0x40], rax
       mov      rax, gword ptr [rbp+0x10]
       mov      gword ptr [rbp-0x58], rax
       mov      rcx, gword ptr [rbp-0x58]
       mov      rdx, 0x7FF7BBF50920
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x58]
       mov      gword ptr [rbp-0x80], rax
       mov      rcx, gword ptr [rbp-0x80]
       mov      r11, 0x7FF7BBBA0198
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      gword ptr [rbp-0x48], rax
 
G_M000_IG03:                ;; offset=0x007C
       jmp      SHORT G_M000_IG05
 
G_M000_IG04:                ;; offset=0x007E
       mov      rcx, 0x7FF7BBF50A28
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x60], rax
       mov      rcx, gword ptr [rbp-0x60]
       mov      rdx, 0x7FF7BBF50A30
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x60]
       mov      gword ptr [rbp-0x88], rax
       mov      rcx, gword ptr [rbp-0x88]
       mov      r11, 0x7FF7BBBA01A8
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      dword ptr [rbp-0x4C], eax
       movsxd   rax, dword ptr [rbp-0x4C]
       add      rax, qword ptr [rbp-0x40]
       mov      qword ptr [rbp-0x40], rax
 
G_M000_IG05:                ;; offset=0x00D6
       mov      eax, dword ptr [rbp-0x74]
       dec      eax
       mov      dword ptr [rbp-0x74], eax
       cmp      dword ptr [rbp-0x74], 0
       jg       SHORT G_M000_IG07
 
G_M000_IG06:                ;; offset=0x00E4
       lea      rcx, [rbp-0x74]
       mov      edx, 24
       call     CORINFO_HELP_PATCHPOINT
       jmp      rax
 
G_M000_IG07:                ;; offset=0x00F4
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x68], rax
       mov      rcx, gword ptr [rbp-0x68]
       mov      rdx, 0x7FF7BBF50B38
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x68]
       mov      gword ptr [rbp-0x90], rax
       mov      rcx, gword ptr [rbp-0x90]
       mov      r11, 0x7FF7BBBA01A0
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax; Assembly listing for method System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:ToArray(System.ReadOnlySpan`1[Chapter10Reading],System.Func`2[Chapter10Reading,bool],System.Func`2[Chapter10Reading,int]):int[] (Tier1-OSR)

; Emitting BLENDED_CODE for x64 + VEX on Windows       jne      
; Tier1-OSR code
G_M000_IG04
; OSR variant for entry point 0x49
; optimized code
 ; optimized using Synthesized PGO
; rsp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 5
; 11 inlinees with PGO data; 21 single block inlinees; 6 inlinees without PGO data

G_M000_IG08:                ;; offset=0x0136
       call     G_M000_IG11
       nop      
 
G_M000_IG09:                ;; offset=0x013C
       mov      rcx, 0x7FF7BBF50D54
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, qword ptr [rbp-0x40]
 
G_M000_IG10:                ;; offset=0x014F
       add      rsp, 192
       pop      rbp
       ret      
 
G_M000_IG11:                ;; offset=0x0158
       sub      rsp, 40
 
G_M000_IG12:                ;; offset=0x015C
       cmp      gword ptr [rbp-0x48], 0
       je       SHORT G_M000_IG13
       mov      rcx, 0x7FF7BBF50C40
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x48]
       mov      gword ptr [rbp-0x70], rax
       mov      rcx, gword ptr [rbp-0x70]
       mov      rdx, 0x7FF7BBF50C48
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rax, gword ptr [rbp-0x70]
       mov      gword ptr [rbp-0x98], rax
       mov      rcx, gword ptr [rbp-0x98]
       mov      r11, 0x7FF7BBBA01B0
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG13:                ;; offset=0x01AC
       mov      rcx, 0x7FF7BBF50D50
       call     CORINFO_HELP_COUNTPROFILE32
       nop      
 
G_M000_IG14:                ;; offset=0x01BC
       add      rsp, 40
       ret      
 
; Total bytes of code 449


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
       mov      rdx, 0x7FF7BBE72B08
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
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG35
       mov      eax, r13d
 
G_M000_IG13:                ;; offset=0x014C
       test     eax, eax
       je       SHORT G_M000_IG11
 
G_M000_IG14:                ;; offset=0x0150
       mov      rdx, 0x7FF7BBE72B20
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
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       G_M000_IG42
 
G_M000_IG30:                ;; offset=0x02D5
       mov      rcx, 0x1D4C1000BC0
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
       mov      rcx, 0x7FF7BBF5E280
       call     [CORINFO_HELP_GET_GCSTATIC_BASE]
       jmp      G_M000_IG30
 
G_M000_IG43:                ;; offset=0x03BA
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG44:                ;; offset=0x03C0
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 966

; Assembly listing for method PrefixBenchmarks:Consume(System.Collections.Generic.IEnumerable`1[int]):long (Tier1-OSR)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1-OSR code
; OSR variant for entry point 0x18
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 19
; 3 inlinees with PGO data; 7 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rax
       mov      rax, qword ptr [rbp]
       push     rax
       sub      rsp, 80
       mov      qword ptr [rsp+0x118], r15
       mov      qword ptr [rsp+0x110], r14
       mov      qword ptr [rsp+0x108], rdi
       mov      qword ptr [rsp+0x100], rsi
       mov      qword ptr [rsp+0xF8], rbx
       lea      rbp, [rsp+0x50]
       mov      rbx, qword ptr [rbp+0x90]
 
G_M000_IG02:                ;; offset=0x003E
       cmp      gword ptr [rbp+0x88], 0
       je       G_M000_IG12
 
G_M000_IG03:                ;; offset=0x004C
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBF33AF8
       cmp      qword ptr [rcx], r11
       jne      G_M000_IG12
 
G_M000_IG04:                ;; offset=0x0066
       mov      rcx, gword ptr [rbp+0x88]
       mov      esi, dword ptr [rcx+0x0C]
       dec      esi
       mov      rcx, gword ptr [rbp+0x88]
       mov      ecx, dword ptr [rcx+0x20]
       mov      r11, gword ptr [rbp+0x88]
       sub      ecx, dword ptr [r11+0x14]
       cmp      ecx, esi
       jb       G_M000_IG17
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, qword ptr [rcx]
       mov      rdi, 0x7FF7BBC9CC48
       cmp      r11, rdi
       jne      G_M000_IG15
       mov      r14d, dword ptr [rcx+0x08]
 
G_M000_IG05:                ;; offset=0x00B4
       mov      rcx, gword ptr [rbp+0x88]
       mov      edx, dword ptr [rcx+0x14]
       sub      r14d, edx
       cmp      r14d, esi
       jle      G_M000_IG17
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       add      edx, esi
       cmp      qword ptr [rcx], rdi
       jne      G_M000_IG16
       mov      r11d, dword ptr [rcx+0x08]
       cmp      r11d, edx
       jbe      G_M000_IG14
 
G_M000_IG06:                ;; offset=0x00ED
       mov      edx, edx
       mov      r14d, dword ptr [rcx+4*rdx+0x10]
 
G_M000_IG07:                ;; offset=0x00F4
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x10], r14d
       mov      rcx, gword ptr [rbp+0x88]
       inc      dword ptr [rcx+0x0C]
       mov      rcx, gword ptr [rbp+0x88]
       mov      r15d, dword ptr [rcx+0x10]
       movsxd   rcx, r15d
       add      rbx, rcx
       jmp      G_M000_IG04
 
G_M000_IG08:                ;; offset=0x011F
       mov      edx, edx
       mov      r14d, dword ptr [rcx+4*rdx+0x10]
 
G_M000_IG09:                ;; offset=0x0126
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x10], r14d
       mov      rcx, gword ptr [rbp+0x88]
       inc      dword ptr [rcx+0x0C]
 
G_M000_IG10:                ;; offset=0x013B
       mov      rcx, gword ptr [rbp+0x88]
       mov      r15d, dword ptr [rcx+0x10]
 
G_M000_IG11:                ;; offset=0x0146
       movsxd   rax, r15d
       add      rbx, rax
 
G_M000_IG12:                ;; offset=0x014C
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBF33AF8
       cmp      qword ptr [rcx], r11
       jne      G_M000_IG18
       mov      rcx, gword ptr [rbp+0x88]
       mov      esi, dword ptr [rcx+0x0C]
       dec      esi
       mov      rcx, gword ptr [rbp+0x88]
       mov      ecx, dword ptr [rcx+0x20]
       mov      r11, gword ptr [rbp+0x88]
       sub      ecx, dword ptr [r11+0x14]
       cmp      ecx, esi
       jb       G_M000_IG20
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       mov      r11, qword ptr [rcx]
       mov      rdi, 0x7FF7BBC9CC48
       cmp      r11, rdi
       jne      G_M000_IG19
       mov      r14d, dword ptr [rcx+0x08]
 
G_M000_IG13:                ;; offset=0x01B4
       mov      rcx, gword ptr [rbp+0x88]
       mov      edx, dword ptr [rcx+0x14]
       mov      ecx, r14d
       sub      ecx, edx
       cmp      ecx, esi
       jle      G_M000_IG20
       mov      rcx, gword ptr [rbp+0x88]
       mov      rcx, gword ptr [rcx+0x18]
       add      edx, esi
       cmp      qword ptr [rcx], rdi
       jne      G_M000_IG22
       mov      r11d, dword ptr [rcx+0x08]
       cmp      r11d, edx
       ja       G_M000_IG08
 
G_M000_IG14:                ;; offset=0x01EE
       call     [System.ThrowHelper:ThrowArgumentOutOfRange_IndexMustBeLessException()]
       int3     
 
G_M000_IG15:                ;; offset=0x01F5
       mov      r11, 0x7FF7BBBA01D8
       call     [r11]System.Collections.Generic.ICollection`1[int]:get_Count():int:this
       mov      r14d, eax
       jmp      G_M000_IG05
 
G_M000_IG16:                ;; offset=0x020A
       mov      r11, 0x7FF7BBBA01E0
       call     [r11]System.Collections.Generic.IList`1[int]:get_Item(int):int:this
       mov      r14d, eax
       jmp      G_M000_IG07
 
G_M000_IG17:                ;; offset=0x021F
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
       jmp      G_M000_IG24
 
G_M000_IG18:                ;; offset=0x0240
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA01C8
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       mov      r11d, eax
       jmp      SHORT G_M000_IG21
 
G_M000_IG19:                ;; offset=0x0259
       mov      r11, 0x7FF7BBBA01D8
       call     [r11]System.Collections.Generic.ICollection`1[int]:get_Count():int:this
       mov      r14d, eax
       jmp      G_M000_IG13
 
G_M000_IG20:                ;; offset=0x026E
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
 
G_M000_IG21:                ;; offset=0x028A
       test     r11d, r11d
       jne      SHORT G_M000_IG23
       jmp      SHORT G_M000_IG24
 
G_M000_IG22:                ;; offset=0x0291
       mov      r11, 0x7FF7BBBA01E0
       call     [r11]System.Collections.Generic.IList`1[int]:get_Item(int):int:this
       mov      r14d, eax
       jmp      G_M000_IG09
 
G_M000_IG23:                ;; offset=0x02A6
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBF33AF8
       cmp      qword ptr [rcx], r11
       je       G_M000_IG10
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA01D0
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      r15d, eax
       jmp      G_M000_IG11
 
G_M000_IG24:                ;; offset=0x02DC
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBF33AF8
       cmp      qword ptr [rcx], r11
       jne      SHORT G_M000_IG25
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
       jmp      SHORT G_M000_IG26
 
G_M000_IG25:                ;; offset=0x0310
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA01C0
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG26:                ;; offset=0x0324
       mov      rax, rbx
 
G_M000_IG27:                ;; offset=0x0327
       add      rsp, 248
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG28:                ;; offset=0x0337
       sub      rsp, 40
 
G_M000_IG29:                ;; offset=0x033B
       cmp      gword ptr [rbp+0x88], 0
       je       SHORT G_M000_IG33
 
G_M000_IG30:                ;; offset=0x0345
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBF33AF8
       cmp      qword ptr [rcx], r11
       jne      SHORT G_M000_IG32
 
G_M000_IG31:                ;; offset=0x035B
       mov      rcx, gword ptr [rbp+0x88]
       xor      r11d, r11d
       mov      dword ptr [rcx+0x10], r11d
       mov      rcx, gword ptr [rbp+0x88]
       mov      dword ptr [rcx+0x0C], -1
       jmp      SHORT G_M000_IG33
 
G_M000_IG32:                ;; offset=0x0379
       mov      rcx, gword ptr [rbp+0x88]
       mov      r11, 0x7FF7BBBA01C0
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG33:                ;; offset=0x038D
       nop      
 
G_M000_IG34:                ;; offset=0x038E
       add      rsp, 40
       ret      
 
; Total bytes of code 915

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
       mov      rdx, 0x7FF7BBF69838
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBF03EF0
       call     CORINFO_HELP_ISINSTANCEOFCLASS
       mov      rsi, rax
       test     rsi, rsi
       jne      SHORT G_M000_IG05
 
G_M000_IG03:                ;; offset=0x0035
       mov      rcx, 0x7FF7BBF69A50
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rbx
       mov      rdx, 0x7FF7BBF69A58
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBDD6348
       call     [CORINFO_HELP_ISINSTANCEOFINTERFACE]
       mov      rsi, rax
       test     rsi, rsi
       je       SHORT G_M000_IG07
       mov      rcx, 0x7FF7BBF69B60
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
 
G_M000_IG04:                ;; offset=0x0083
       add      rsp, 40
       pop      rbx
       pop      rsi
       tail.jmp [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
 
G_M000_IG05:                ;; offset=0x008F
       mov      rcx, 0x7FF7BBF69940
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, rsi
       mov      rdx, 0x7FF7BBF69948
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
       mov      rcx, 0x7FF7BBF69B64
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
       mov      rdx, 0x7FF7BBE72B08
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
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG42
       mov      eax, r13d
 
G_M000_IG16:                ;; offset=0x01B9
       test     eax, eax
       je       SHORT G_M000_IG14
 
G_M000_IG17:                ;; offset=0x01BD
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rcx, 0x1D4C1000BA8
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
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       G_M000_IG49
 
G_M000_IG35:                ;; offset=0x034D
       mov      rcx, 0x1D4C1000BC0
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
       mov      rcx, 0x7FF7BBF5E280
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
       mov      rdx, 0x7FF7BBE72B08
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
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [rsi+0x18], rdx
       jne      G_M000_IG39
       mov      eax, r13d
 
G_M000_IG14:                ;; offset=0x0164
       test     eax, eax
       je       SHORT G_M000_IG12
 
G_M000_IG15:                ;; offset=0x0168
       mov      rdx, 0x7FF7BBE72B20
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
       mov      rcx, 0x1D4C1000BA8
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
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       G_M000_IG46
 
G_M000_IG33:                ;; offset=0x02F8
       mov      rcx, 0x1D4C1000BC0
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
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      G_M000_IG33
 
G_M000_IG47:                ;; offset=0x03DB
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 993

; Assembly listing for method PrefixBenchmarks:Consume(System.Collections.Generic.IEnumerable`1[int]):long (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 18
; 2 inlinees with PGO data; 4 single block inlinees; 1 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       push     r14
       push     rdi
       push     rsi
       push     rbx
       sub      rsp, 48
       lea      rbp, [rsp+0x50]
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0012
       xor      esi, esi
       mov      rcx, 0x7FF7BBC9CC48
       cmp      qword ptr [rbx], rcx
       jne      G_M000_IG24
       mov      edi, dword ptr [rbx+0x08]
       test     edi, edi
       je       G_M000_IG21
 
G_M000_IG03:                ;; offset=0x0032
       mov      rcx, 0x7FF7BBF25818
       call     CORINFO_HELP_NEWSFAST
       mov      r14, rax
       mov      dword ptr [r14+0x08], -1
       mov      dword ptr [r14+0x0C], edi
       lea      rcx, bword ptr [r14+0x10]
       mov      rdx, rbx
       call     CORINFO_HELP_ASSIGN_REF
 
G_M000_IG04:                ;; offset=0x005C
       mov      gword ptr [rbp-0x28], r14
 
G_M000_IG05:                ;; offset=0x0060
       cmp      gword ptr [rbp-0x28], 0
       je       SHORT G_M000_IG11
 
G_M000_IG06:                ;; offset=0x0067
       mov      r14, gword ptr [rbp-0x28]
       mov      rbx, qword ptr [r14]
       mov      rcx, 0x7FF7BBF25818
       cmp      rbx, rcx
       jne      SHORT G_M000_IG11
 
G_M000_IG07:                ;; offset=0x007D
       mov      r11d, dword ptr [r14+0x08]
       inc      r11d
       cmp      r11d, dword ptr [r14+0x0C]
       jae      SHORT G_M000_IG12
 
G_M000_IG08:                ;; offset=0x008A
       mov      dword ptr [r14+0x08], r11d
       mov      eax, dword ptr [r14+0x08]
       cmp      eax, dword ptr [r14+0x0C]
       jae      G_M000_IG14
       mov      rdx, gword ptr [r14+0x10]
       cmp      eax, dword ptr [rdx+0x08]
       jae      G_M000_IG15
       mov      ecx, eax
       mov      edi, dword ptr [rdx+4*rcx+0x10]
       movsxd   r11, edi
       add      rsi, r11
       jmp      SHORT G_M000_IG07
 
G_M000_IG09:                ;; offset=0x00B7
       mov      dword ptr [r14+0x08], r11d
       mov      eax, dword ptr [r14+0x08]
       cmp      eax, dword ptr [r14+0x0C]
       jae      SHORT G_M000_IG14
       mov      rdx, gword ptr [r14+0x10]
       cmp      eax, dword ptr [rdx+0x08]
       jae      SHORT G_M000_IG15
       mov      ecx, eax
       mov      edi, dword ptr [rdx+4*rcx+0x10]
 
G_M000_IG10:                ;; offset=0x00D4
       movsxd   rcx, edi
       add      rsi, rcx
 
G_M000_IG11:                ;; offset=0x00DA
       mov      r14, gword ptr [rbp-0x28]
       mov      rbx, qword ptr [r14]
       mov      rcx, 0x7FF7BBF25818
       cmp      rbx, rcx
       jne      SHORT G_M000_IG13
       mov      r11d, dword ptr [r14+0x08]
       inc      r11d
       cmp      r11d, dword ptr [r14+0x0C]
       jb       SHORT G_M000_IG09
 
G_M000_IG12:                ;; offset=0x00FD
       mov      ecx, dword ptr [r14+0x0C]
       mov      dword ptr [r14+0x08], ecx
       jmp      SHORT G_M000_IG16
 
G_M000_IG13:                ;; offset=0x0107
       mov      rcx, r14
       mov      r11, 0x7FF7BBBA01F0
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       SHORT G_M000_IG16
       mov      rcx, r14
       mov      r11, 0x7FF7BBBA01F8
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      edi, eax
       jmp      SHORT G_M000_IG10
 
G_M000_IG14:                ;; offset=0x012F
       mov      ecx, dword ptr [r14+0x08]
       call     [System.ThrowHelper:ThrowInvalidOperationException_EnumCurrent(int)]
       int3     
 
G_M000_IG15:                ;; offset=0x013A
       call     CORINFO_HELP_RNGCHKFAIL
       int3     
 
G_M000_IG16:                ;; offset=0x0140
       mov      rcx, 0x7FF7BBF33AF8
       cmp      rbx, rcx
       jne      SHORT G_M000_IG20
 
G_M000_IG17:                ;; offset=0x014F
       xor      ecx, ecx
       mov      dword ptr [r14+0x10], ecx
       mov      dword ptr [r14+0x0C], -1
 
G_M000_IG18:                ;; offset=0x015D
       mov      rax, rsi
 
G_M000_IG19:                ;; offset=0x0160
       add      rsp, 48
       pop      rbx
       pop      rsi
       pop      rdi
       pop      r14
       pop      rbp
       ret      
 
G_M000_IG20:                ;; offset=0x016B
       mov      rcx, r14
       mov      r11, 0x7FF7BBBA0200
       call     [r11]System.IDisposable:Dispose():this
       jmp      SHORT G_M000_IG18
 
G_M000_IG21:                ;; offset=0x017D
       mov      rcx, 0x7FF7BBF25818
       test     byte  ptr [(reloc 0x7ff7bbf25918)], 1
       je       SHORT G_M000_IG23
 
G_M000_IG22:                ;; offset=0x0190
       mov      rcx, 0x1D4C1000BD0
       mov      r14, gword ptr [rcx]
       jmp      G_M000_IG04
 
G_M000_IG23:                ;; offset=0x01A2
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      SHORT G_M000_IG22
 
G_M000_IG24:                ;; offset=0x01A9
       mov      rcx, rbx
       mov      r11, 0x7FF7BBBA01E8
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      r14, rax
       jmp      G_M000_IG04
 
G_M000_IG25:                ;; offset=0x01C1
       sub      rsp, 40
 
G_M000_IG26:                ;; offset=0x01C5
       cmp      gword ptr [rbp-0x28], 0
       je       SHORT G_M000_IG30
 
G_M000_IG27:                ;; offset=0x01CC
       mov      r14, gword ptr [rbp-0x28]
       mov      rbx, qword ptr [r14]
       mov      rcx, 0x7FF7BBF33AF8
       cmp      rbx, rcx
       jne      SHORT G_M000_IG29
 
G_M000_IG28:                ;; offset=0x01E2
       xor      ecx, ecx
       mov      dword ptr [r14+0x10], ecx
       mov      dword ptr [r14+0x0C], -1
       jmp      SHORT G_M000_IG30
 
G_M000_IG29:                ;; offset=0x01F2
       mov      rcx, r14
       mov      r11, 0x7FF7BBBA0200
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG30:                ;; offset=0x0202
       nop      
 
G_M000_IG31:                ;; offset=0x0203
       add      rsp, 40
       ret      
 
; Total bytes of code 520

; Assembly listing for method System.Collections.Generic.SegmentedArrayBuilder`1[int]:ToArray():int[]:this (Instrumented Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; partially interruptible
; with Synthesized PGO: fgCalledCount is 100
; No PGO data
; 10 inlinees with PGO data; 13 single block inlinees; 4 inlinees without PGO data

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
       jo       G_M000_IG29
       test     esi, esi
       je       G_M000_IG17
 
G_M000_IG03:                ;; offset=0x0027
       cmp      esi, 512
       jl       SHORT G_M000_IG05
 
G_M000_IG04:                ;; offset=0x002F
       mov      rcx, 0x7FF7BBF64B34
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF64B38
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, esi
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rdi, rax
       jmp      SHORT G_M000_IG06
 
G_M000_IG05:                ;; offset=0x005C
       mov      rcx, 0x7FF7BBF64B30
       call     CORINFO_HELP_COUNTPROFILE32
       movsxd   rdx, esi
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rdi, rax
 
G_M000_IG06:                ;; offset=0x0080
       test     rdi, rdi
       je       G_M000_IG19
       mov      rcx, 0x7FF7BBF632AC
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rsi, bword ptr [rdi+0x10]
       mov      ebp, dword ptr [rdi+0x08]
 
G_M000_IG07:                ;; offset=0x009F
       mov      r14, rsi
       mov      r15d, ebp
       mov      r13d, dword ptr [rbx]
       test     r13d, r13d
       je       G_M000_IG13
 
G_M000_IG08:                ;; offset=0x00B1
       mov      r14, bword ptr [rbx+0xE8]
       mov      r15d, dword ptr [rbx+0xF0]
       cmp      r15d, ebp
       jg       G_M000_IG20
       mov      rcx, 0x7FF7BBF6A930
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r8d, r15d
       shl      r8, 2
       mov      rcx, rsi
       mov      rdx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF6A96C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, r15d
       lea      r14, bword ptr [rsi+4*rcx]
       sub      ebp, r15d
       mov      r15d, ebp
       dec      r13d
       je       G_M000_IG16
 
G_M000_IG09:                ;; offset=0x010F
       lea      rsi, bword ptr [rbx+0x10]
       cmp      r13d, 27
       ja       G_M000_IG23
       mov      rcx, 0x7FF7BBF6AA5C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebp, r13d
       xor      r13d, r13d
 
G_M000_IG10:                ;; offset=0x0132
       mov      rcx, 0x7FF7BBF6AA1C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12, gword ptr [rsi+8*r13]
       test     r12, r12
       je       G_M000_IG24
       mov      rcx, 0x7FF7BBF6A9A4
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rax, bword ptr [r12+0x10]
       mov      r12d, dword ptr [r12+0x08]
 
G_M000_IG11:                ;; offset=0x0167
       cmp      r12d, r15d
       mov      bword ptr [rsp+0x28], rax
       jg       G_M000_IG20
       mov      rcx, 0x7FF7BBF6A930
       call     CORINFO_HELP_COUNTPROFILE32
       mov      eax, r12d
       shl      rax, 2
       mov      qword ptr [rsp+0x30], rax
       mov      r8, rax
       mov      rcx, r14
       mov      rdx, bword ptr [rsp+0x28]
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF6A96C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, qword ptr [rsp+0x30]
       add      r14, rcx
       sub      r15d, r12d
       inc      r13d
       cmp      r13d, ebp
       jl       G_M000_IG10
 
G_M000_IG12:                ;; offset=0x01C7
       mov      rcx, 0x7FF7BBF6AA20
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG13:                ;; offset=0x01D6
       mov      rcx, 0x7FF7BBF6AA24
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rsi, bword ptr [rbx+0xF8]
       mov      ebx, dword ptr [rbx+0x08]
       cmp      ebx, dword ptr [rsi+0x08]
       ja       G_M000_IG26
       mov      rcx, 0x7FF7BBF6AA94
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rsi, bword ptr [rsi]
       cmp      ebx, r15d
       ja       G_M000_IG27
       mov      rcx, 0x7FF7BBF6AAC8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r8d, ebx
       shl      r8, 2
       mov      rcx, r14
       mov      rdx, rsi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG14:                ;; offset=0x0235
       mov      rcx, 0x7FF7BBF6A9DC
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, rdi
 
G_M000_IG15:                ;; offset=0x0247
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
 
G_M000_IG16:                ;; offset=0x0258
       mov      rcx, 0x7FF7BBF6AA18
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG13
 
G_M000_IG17:                ;; offset=0x026C
       mov      rcx, 0x7FF7BBF6A9D8
       call     CORINFO_HELP_COUNTPROFILE32
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       G_M000_IG28
 
G_M000_IG18:                ;; offset=0x0288
       mov      rcx, 0x1D4C1000BC0
       mov      rdi, gword ptr [rcx]
       jmp      SHORT G_M000_IG14
 
G_M000_IG19:                ;; offset=0x0297
       mov      rcx, 0x7FF7BBF632A8
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rsi, rsi
       xor      ebp, ebp
       jmp      G_M000_IG07
 
G_M000_IG20:                ;; offset=0x02AF
       mov      rcx, 0x7FF7BBF6A934
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG21:                ;; offset=0x02BE
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG22:                ;; offset=0x02C5
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG23:                ;; offset=0x02CC
       mov      rcx, 0x7FF7BBF6AA58
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG22
 
G_M000_IG24:                ;; offset=0x02DD
       mov      rcx, 0x7FF7BBF6A9A0
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rax, rax
       mov      bword ptr [rsp+0x28], rax
 
G_M000_IG25:                ;; offset=0x02F3
       mov      r12d, eax
       mov      rax, bword ptr [rsp+0x28]
       jmp      G_M000_IG11
 
G_M000_IG26:                ;; offset=0x0300
       mov      rcx, 0x7FF7BBF6AA90
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG22
 
G_M000_IG27:                ;; offset=0x0311
       mov      rcx, 0x7FF7BBF6AACC
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG21
 
G_M000_IG28:                ;; offset=0x0322
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      G_M000_IG18
 
G_M000_IG29:                ;; offset=0x0336
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 828

; Assembly listing for method System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this (Instrumented Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Instrumented Tier1 code
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 100
; No PGO data
; 13 inlinees with PGO data; 23 single block inlinees; 4 inlinees without PGO data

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
 
G_M000_IG54:                ;; offset=0x0042
       vmovdqa  xmmword ptr [rbp+rax-0x60], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x50], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x40], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG54
       mov      qword ptr [rbp-0x60], rax
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0061
       mov      rsi, gword ptr [rbx+0x18]
       mov      rcx, rsi
       mov      rdx, 0x7FF7BBF6B598
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, rsi
       mov      r11, 0x7FF7BBBA0208
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      gword ptr [rbp-0x170], rax
 
G_M000_IG03:                ;; offset=0x008E
       mov      esi, dword ptr [rbx+0x14]
       mov      ecx, esi
       mov      rdx, rax
       call     [System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:SkipAndCount(uint,System.Collections.Generic.IEnumerator`1[int]):uint]
       cmp      eax, esi
       jne      G_M000_IG43
 
G_M000_IG04:                ;; offset=0x00A4
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF6B6A0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBBA0210
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG27
 
G_M000_IG05:                ;; offset=0x00DC
       mov      ecx, dword ptr [rbx+0x28]
       lea      esi, [rcx+0x01]
       sub      esi, dword ptr [rbx+0x14]
       dec      esi
       cmp      ecx, -1
       jne      G_M000_IG14
 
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
 
G_M000_IG09:                ;; offset=0x0167
       dec      esi
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF6B7B0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBBA0218
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      edi, eax
       mov      r14, bword ptr [rbp-0x68]
       mov      ecx, dword ptr [rbp-0x60]
       mov      r15d, dword ptr [rbp-0x158]
       cmp      r15d, ecx
       jae      G_M000_IG15
 
G_M000_IG10:                ;; offset=0x01B2
       mov      rcx, 0x7FF7BBF60C50
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, r15d
       mov      dword ptr [r14+4*rcx], edi
       mov      ecx, dword ptr [rbp-0x158]
       inc      ecx
       mov      dword ptr [rbp-0x158], ecx
 
G_M000_IG11:                ;; offset=0x01D6
       cmp      esi, ebx
       jl       G_M000_IG17
 
G_M000_IG12:                ;; offset=0x01DE
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF6B8B8
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, rcx
       mov      rcx, r11
       mov      r11, 0x7FF7BBBA0220
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       SHORT G_M000_IG16
 
G_M000_IG13:                ;; offset=0x0212
       mov      rcx, 0x7FF7BBF6B9C4
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG09
 
G_M000_IG14:                ;; offset=0x0226
       mov      rcx, 0x7FF7BBF6B7AC
       call     CORINFO_HELP_COUNTPROFILE32
       xor      ebx, ebx
       jmp      G_M000_IG07
 
G_M000_IG15:                ;; offset=0x023C
       mov      rcx, 0x7FF7BBF60C54
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, [rbp-0x160]
       mov      edx, edi
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      G_M000_IG11
 
G_M000_IG16:                ;; offset=0x025F
       mov      rcx, 0x7FF7BBF6B9C0
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG17:                ;; offset=0x026E
       mov      ebx, dword ptr [rbp-0x15C]
       add      ebx, dword ptr [rbp-0x158]
       jo       G_M000_IG39
       test     ebx, ebx
       je       G_M000_IG38
       cmp      ebx, 512
       jl       G_M000_IG28
       mov      rcx, 0x7FF7BBF64B34
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF64B38
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ecx, ebx
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rsi, rax
 
G_M000_IG18:                ;; offset=0x02BF
       test     rsi, rsi
       je       G_M000_IG29
       mov      rcx, 0x7FF7BBF632AC
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rbx, bword ptr [rsi+0x10]
       mov      edi, dword ptr [rsi+0x08]
 
G_M000_IG19:                ;; offset=0x02DE
       mov      r14, rbx
       mov      r15d, edi
       mov      r13d, dword ptr [rbp-0x160]
       test     r13d, r13d
       je       G_M000_IG23
       mov      r14, bword ptr [rbp-0x78]
       mov      r15d, dword ptr [rbp-0x70]
       cmp      r15d, edi
       jg       G_M000_IG30
       mov      rcx, 0x7FF7BBF6A930
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12d, r15d
       shl      r12, 2
       mov      r8, r12
       mov      rcx, rbx
       mov      rdx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF6A96C
       call     CORINFO_HELP_COUNTPROFILE32
       add      rbx, r12
       mov      r14, rbx
       sub      edi, r15d
       mov      r15d, edi
       dec      r13d
       je       G_M000_IG34
       cmp      r13d, 27
       ja       G_M000_IG33
       mov      rcx, 0x7FF7BBF6AA5C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, r13d
       xor      edi, edi
 
G_M000_IG20:                ;; offset=0x036C
       mov      rcx, 0x7FF7BBF6AA1C
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, bword ptr [rbp-0x150]
       mov      r13, gword ptr [rcx+8*rdi]
       test     r13, r13
       je       G_M000_IG35
       mov      rcx, 0x7FF7BBF6A9A4
       call     CORINFO_HELP_COUNTPROFILE32
       lea      r12, bword ptr [r13+0x10]
       mov      r13d, dword ptr [r13+0x08]
 
G_M000_IG21:                ;; offset=0x03A6
       cmp      r13d, r15d
       jg       G_M000_IG30
       mov      rcx, 0x7FF7BBF6A930
       call     CORINFO_HELP_COUNTPROFILE32
       mov      eax, r13d
       shl      rax, 2
       mov      qword ptr [rbp-0x168], rax
       mov      r8, rax
       mov      rcx, r14
       mov      rdx, r12
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      rcx, 0x7FF7BBF6A96C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r12, qword ptr [rbp-0x168]
       add      r14, r12
       sub      r15d, r13d
       inc      edi
       cmp      edi, ebx
       jl       G_M000_IG20
 
G_M000_IG22:                ;; offset=0x0401
       mov      rcx, 0x7FF7BBF6AA20
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG23:                ;; offset=0x0410
       mov      rcx, 0x7FF7BBF6AA24
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, dword ptr [rbp-0x158]
       cmp      ebx, dword ptr [rbp-0x60]
       ja       G_M000_IG36
       mov      rcx, 0x7FF7BBF6AA94
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rdi, bword ptr [rbp-0x68]
       cmp      ebx, r15d
       ja       G_M000_IG37
       mov      rcx, 0x7FF7BBF6AAC8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      r8d, ebx
       shl      r8, 2
       mov      rcx, r14
       mov      rdx, rdi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG24:                ;; offset=0x046C
       mov      rcx, 0x7FF7BBF6A9DC
       call     CORINFO_HELP_COUNTPROFILE32
       mov      ebx, dword ptr [rbp-0x160]
       test     ebx, ebx
       je       SHORT G_M000_IG26
 
G_M000_IG25:                ;; offset=0x0485
       mov      rcx, 0x7FF7BBF6BB18
       call     CORINFO_HELP_COUNTPROFILE32
       lea      rcx, [rbp-0x160]
       mov      edx, ebx
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:ReturnArrays(int):this]
 
G_M000_IG26:                ;; offset=0x04A3
       mov      rcx, 0x7FF7BBF6BB1C
       call     CORINFO_HELP_COUNTPROFILE32
       mov      gword ptr [rbp-0x178], rsi
       jmp      G_M000_IG40
 
G_M000_IG27:                ;; offset=0x04BE
       mov      rcx, 0x7FF7BBF6B7A8
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG43
 
G_M000_IG28:                ;; offset=0x04D2
       mov      rcx, 0x7FF7BBF64B30
       call     CORINFO_HELP_COUNTPROFILE32
       movsxd   rdx, ebx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rsi, rax
       jmp      G_M000_IG18
 
G_M000_IG29:                ;; offset=0x04FB
       mov      rcx, 0x7FF7BBF632A8
       call     CORINFO_HELP_COUNTPROFILE32
       xor      rbx, rbx
       xor      edi, edi
       jmp      G_M000_IG19
 
G_M000_IG30:                ;; offset=0x0513
       mov      rcx, 0x7FF7BBF6A934
       call     CORINFO_HELP_COUNTPROFILE32
 
G_M000_IG31:                ;; offset=0x0522
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG32:                ;; offset=0x0529
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG33:                ;; offset=0x0530
       mov      rcx, 0x7FF7BBF6AA58
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG32
 
G_M000_IG34:                ;; offset=0x0541
       mov      rcx, 0x7FF7BBF6AA18
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      G_M000_IG23
 
G_M000_IG35:                ;; offset=0x0555
       mov      rcx, 0x7FF7BBF6A9A0
       call     CORINFO_HELP_COUNTPROFILE32
       xor      r12, r12
       xor      r13d, r13d
       jmp      G_M000_IG21
 
G_M000_IG36:                ;; offset=0x056F
       mov      rcx, 0x7FF7BBF6AA90
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG32
 
G_M000_IG37:                ;; offset=0x0580
       mov      rcx, 0x7FF7BBF6AACC
       call     CORINFO_HELP_COUNTPROFILE32
       jmp      SHORT G_M000_IG31
 
G_M000_IG38:                ;; offset=0x0591
       mov      rcx, 0x7FF7BBF6A9D8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       mov      rcx, 0x1D4C1000BC0
       mov      rsi, gword ptr [rcx]
       jmp      G_M000_IG24
 
G_M000_IG39:                ;; offset=0x05C1
       call     CORINFO_HELP_OVERFLOW
       int3     
 
G_M000_IG40:                ;; offset=0x05C7
       call     G_M000_IG49
       nop      
 
G_M000_IG41:                ;; offset=0x05CD
       mov      rcx, 0x7FF7BBF6BAE0
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rax, gword ptr [rbp-0x178]
 
G_M000_IG42:                ;; offset=0x05E3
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
 
G_M000_IG43:                ;; offset=0x05F7
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG45
 
G_M000_IG44:                ;; offset=0x0601
       mov      rcx, 0x7FF7BBF6B9C8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF6B9D0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBBA0228
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG45:                ;; offset=0x063A
       mov      rcx, 0x7FF7BBF6BAD8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, 0x7FF7BBF6BADC
       call     CORINFO_HELP_COUNTPROFILE32
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       je       SHORT G_M000_IG48
 
G_M000_IG46:                ;; offset=0x0661
       mov      rax, 0x1D4C1000BC0
       mov      rax, gword ptr [rax]
 
G_M000_IG47:                ;; offset=0x066E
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
 
G_M000_IG48:                ;; offset=0x0682
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       jmp      SHORT G_M000_IG46
 
G_M000_IG49:                ;; offset=0x0693
       sub      rsp, 40
 
G_M000_IG50:                ;; offset=0x0697
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG52
 
G_M000_IG51:                ;; offset=0x06A1
       mov      rcx, 0x7FF7BBF6B9C8
       call     CORINFO_HELP_COUNTPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      rdx, 0x7FF7BBF6B9D0
       call     CORINFO_HELP_CLASSPROFILE32
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBBA0228
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG52:                ;; offset=0x06DA
       mov      rcx, 0x7FF7BBF6BAD8
       call     CORINFO_HELP_COUNTPROFILE32
       nop      
 
G_M000_IG53:                ;; offset=0x06EA
       add      rsp, 40
       ret      
 
; Total bytes of code 1775

; Assembly listing for method System.Linq.Enumerable:ToArray[int](System.Collections.Generic.IEnumerable`1[int]):int[] (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Dynamic PGO
; rsp based frame
; fully interruptible
; with Dynamic PGO: fgCalledCount is 232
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
       mov      rdx, 0x7FF7BBF35658
       cmp      qword ptr [rcx], rdx
       jne      SHORT G_M000_IG06
 
G_M000_IG04:                ;; offset=0x001F
       test     rcx, rcx
       je       SHORT G_M000_IG09
       mov      rax, 0x7FF7BBF35658
       cmp      qword ptr [rcx], rax
       jne      SHORT G_M000_IG07
 
G_M000_IG05:                ;; offset=0x0033
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this]
 
G_M000_IG06:                ;; offset=0x003E
       mov      rdx, rbx
       mov      rcx, 0x7FF7BBF03EF0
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
       mov      rcx, 0x7FF7BBDD6348
       call     CORINFO_HELP_ISINSTANCEOFINTERFACE
       test     rax, rax
       je       SHORT G_M000_IG11
       mov      rcx, rax
 
G_M000_IG10:                ;; offset=0x007F
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable:ICollectionToArray[int](System.Collections.Generic.ICollection`1[int]):int[]]
 
G_M000_IG11:                ;; offset=0x008A
       mov      rcx, rbx
 
G_M000_IG12:                ;; offset=0x008D
       add      rsp, 32
       pop      rbx
       tail.jmp [System.Linq.Enumerable:<ToArray>g__EnumerableToArray|333_0[int](System.Collections.Generic.IEnumerable`1[int]):int[]]
 
; Total bytes of code 152

; Assembly listing for method System.Collections.Generic.SegmentedArrayBuilder`1[int]:ToArray():int[]:this (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rsp based frame
; partially interruptible
; with Synthesized PGO: fgCalledCount is 93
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
       sub      rsp, 40
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0013
       mov      ecx, dword ptr [rbx+0x04]
       add      ecx, dword ptr [rbx+0x08]
       jo       G_M000_IG16
       test     ecx, ecx
       je       G_M000_IG15
       cmp      ecx, 512
       jl       G_M000_IG10
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rsi, rax
 
G_M000_IG03:                ;; offset=0x003E
       test     rsi, rsi
       je       G_M000_IG11
       lea      rdi, bword ptr [rsi+0x10]
       mov      ebp, dword ptr [rsi+0x08]
 
G_M000_IG04:                ;; offset=0x004E
       mov      r14, rdi
       mov      r15d, ebp
       mov      r13d, dword ptr [rbx]
       test     r13d, r13d
       je       G_M000_IG07
       mov      rdx, bword ptr [rbx+0xE8]
       mov      r14d, dword ptr [rbx+0xF0]
       cmp      r14d, ebp
       jg       G_M000_IG12
       mov      r15d, r14d
       shl      r15, 2
       mov      r8, r15
       mov      rcx, rdi
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      rdi, r15
       sub      ebp, r14d
       mov      r15d, ebp
       mov      r14, rdi
       dec      r13d
       je       SHORT G_M000_IG07
       lea      rdi, bword ptr [rbx+0x10]
       cmp      r13d, 27
       ja       G_M000_IG13
       mov      ebp, r13d
       xor      r13d, r13d
 
G_M000_IG05:                ;; offset=0x00AF
       mov      r8, gword ptr [rdi+8*r13]
       test     r8, r8
       je       G_M000_IG14
       lea      rdx, bword ptr [r8+0x10]
       mov      r12d, dword ptr [r8+0x08]
 
G_M000_IG06:                ;; offset=0x00C4
       cmp      r12d, r15d
       jg       G_M000_IG12
       mov      eax, r12d
       shl      rax, 2
       mov      qword ptr [rsp+0x20], rax
       mov      r8, rax
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       mov      r8, qword ptr [rsp+0x20]
       add      r14, r8
       sub      r15d, r12d
       inc      r13d
       cmp      r13d, ebp
       jl       SHORT G_M000_IG05
 
G_M000_IG07:                ;; offset=0x00F8
       lea      r8, bword ptr [rbx+0xF8]
       mov      ecx, dword ptr [rbx+0x08]
       cmp      ecx, dword ptr [r8+0x08]
       ja       SHORT G_M000_IG13
       mov      rdx, bword ptr [r8]
       cmp      ecx, r15d
       ja       SHORT G_M000_IG12
       mov      r8d, ecx
       shl      r8, 2
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG08:                ;; offset=0x0120
       mov      rax, rsi
 
G_M000_IG09:                ;; offset=0x0123
       add      rsp, 40
       pop      rbx
       pop      rbp
       pop      rsi
       pop      rdi
       pop      r12
       pop      r13
       pop      r14
       pop      r15
       ret      
 
G_M000_IG10:                ;; offset=0x0134
       movsxd   rdx, ecx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rsi, rax
       jmp      G_M000_IG03
 
G_M000_IG11:                ;; offset=0x014E
       xor      rdi, rdi
       xor      ebp, ebp
       jmp      G_M000_IG04
 
G_M000_IG12:                ;; offset=0x0157
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG13:                ;; offset=0x015E
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG14:                ;; offset=0x0165
       xor      rdx, rdx
       xor      r12d, r12d
       jmp      G_M000_IG06
 
G_M000_IG15:                ;; offset=0x016F
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       mov      rax, 0x1D4C1000BC0
       mov      rsi, gword ptr [rax]
       jmp      SHORT G_M000_IG08
 
G_M000_IG16:                ;; offset=0x018D
       call     CORINFO_HELP_OVERFLOW
       int3     
 
; Total bytes of code 403

; Assembly listing for method System.Linq.Enumerable+IEnumerableSkipTakeIterator`1[int]:ToArray():int[]:this (Tier1)
; Emitting BLENDED_CODE for x64 + VEX on Windows
; Tier1 code
; optimized code
; optimized using Synthesized PGO
; rbp based frame
; fully interruptible
; with Synthesized PGO: fgCalledCount is 226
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
 
G_M000_IG80:                ;; offset=0x0031
       vmovdqa  xmmword ptr [rbp+rax-0x60], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x50], xmm4
       vmovdqa  xmmword ptr [rbp+rax-0x40], xmm4
       add      rax, 48
       jne      SHORT G_M000_IG80
       mov      qword ptr [rbp-0x60], rax
       mov      rbx, rcx
 
G_M000_IG02:                ;; offset=0x0050
       mov      rcx, gword ptr [rbx+0x18]
       mov      rax, 0x7FF7BBF30D90
       cmp      qword ptr [rcx], rax
       jne      G_M000_IG67
       cmp      dword ptr [rcx+0x0C], 0
       jne      G_M000_IG66
       mov      eax, dword ptr [rcx+0x08]
       mov      rdx, qword ptr GS:[0x0058]
       mov      rdx, qword ptr [rdx+0x48]
       add      rdx, 608
       cmp      eax, dword ptr [rdx+0x10]
       jne      G_M000_IG66
 
G_M000_IG03:                ;; offset=0x0091
       mov      dword ptr [rcx+0x0C], 1
 
G_M000_IG04:                ;; offset=0x0098
       mov      gword ptr [rbp-0x170], rcx
 
G_M000_IG05:                ;; offset=0x009F
       mov      esi, dword ptr [rbx+0x14]
       xor      edi, edi
       cmp      edi, esi
       jb       G_M000_IG44
 
G_M000_IG06:                ;; offset=0x00AC
       mov      rdx, 0x7FF7BBF30D90
       mov      rcx, gword ptr [rbp-0x170]
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG48
       mov      rsi, rcx
       mov      edi, dword ptr [rsi+0x0C]
       dec      edi
       mov      r14, gword ptr [rsi+0x18]
       cmp      dword ptr [r14+0x08], edi
       jbe      G_M000_IG47
 
G_M000_IG07:                ;; offset=0x00DC
       mov      edx, edi
       lea      rdx, bword ptr [r14+8*rdx+0x10]
       mov      r15d, dword ptr [rdx]
       movzx    r13, byte  ptr [rdx+0x04]
       mov      edi, dword ptr [rsi+0x0C]
       lea      edx, [rdi+0x01]
       mov      dword ptr [rsi+0x0C], edx
       mov      rax, gword ptr [rsi+0x20]
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [rax+0x18], rdx
       jne      G_M000_IG45
       mov      r12d, r13d
 
G_M000_IG08:                ;; offset=0x010F
       test     r12d, r12d
       jne      SHORT G_M000_IG10
 
G_M000_IG09:                ;; offset=0x0114
       cmp      dword ptr [r14+0x08], edi
       ja       SHORT G_M000_IG07
       jmp      G_M000_IG47
 
G_M000_IG10:                ;; offset=0x011F
       mov      rax, gword ptr [rsi+0x28]
       mov      rdx, 0x7FF7BBE72B20
       cmp      qword ptr [rax+0x18], rdx
       jne      G_M000_IG46
 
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
       mov      rdx, 0x7FF7BBF30D90
       mov      rcx, gword ptr [rbp-0x170]
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG27
       jmp      SHORT G_M000_IG17
 
G_M000_IG14:                ;; offset=0x01E1
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       jmp      SHORT G_M000_IG19
 
G_M000_IG15:                ;; offset=0x01F0
       mov      rdi, gword ptr [r13+0x28]
       mov      rdx, 0x7FF7BBE72B20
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
       jl       G_M000_IG35
 
G_M000_IG20:                ;; offset=0x0248
       mov      rcx, gword ptr [rbp-0x170]
       mov      r13, rcx
       mov      r12d, dword ptr [r13+0x0C]
       dec      r12d
       mov      r15, gword ptr [r13+0x18]
       mov      edi, dword ptr [r15+0x08]
       cmp      edi, r12d
       jbe      G_M000_IG55
 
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
       mov      rdx, 0x7FF7BBE72B08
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
       jmp      G_M000_IG55
 
G_M000_IG24:                ;; offset=0x02C5
       lea      rcx, [rbp-0x160]
       call     [System.Collections.Generic.SegmentedArrayBuilder`1[int]:AddSlow(int):this]
       mov      rcx, gword ptr [rbp-0x170]
       jmp      SHORT G_M000_IG30
 
G_M000_IG25:                ;; offset=0x02DB
       mov      rdi, gword ptr [r13+0x28]
       mov      rdx, 0x7FF7BBE72B20
       cmp      qword ptr [rdi+0x18], rdx
       jne      G_M000_IG54
 
G_M000_IG26:                ;; offset=0x02F3
       mov      dword ptr [r13+0x10], r14d
 
G_M000_IG27:                ;; offset=0x02F7
       mov      rcx, gword ptr [rbp-0x170]
       dec      esi
       mov      r11, 0x7FF7BBF30D90
       cmp      qword ptr [rcx], r11
       jne      G_M000_IG51
       mov      edx, dword ptr [rcx+0x10]
 
G_M000_IG28:                ;; offset=0x0316
       mov      rdi, bword ptr [rbp-0x68]
       mov      r14d, dword ptr [rbp-0x60]
       mov      r15d, dword ptr [rbp-0x158]
       cmp      r15d, r14d
       jae      SHORT G_M000_IG24
 
G_M000_IG29:                ;; offset=0x032A
       mov      eax, r15d
       mov      dword ptr [rdi+4*rax], edx
       mov      edx, dword ptr [rbp-0x158]
       inc      edx
       mov      dword ptr [rbp-0x158], edx
 
G_M000_IG30:                ;; offset=0x033E
       cmp      esi, ebx
       jl       G_M000_IG35
 
G_M000_IG31:                ;; offset=0x0346
       mov      rdx, 0x7FF7BBF30D90
       cmp      qword ptr [rcx], rdx
       jne      G_M000_IG52
       mov      r13, rcx
       mov      r10d, dword ptr [r13+0x0C]
       dec      r10d
       mov      r12d, r10d
       mov      r15, gword ptr [r13+0x18]
       mov      edi, dword ptr [r15+0x08]
       cmp      edi, r12d
       jbe      G_M000_IG55
 
G_M000_IG32:                ;; offset=0x0377
       mov      edx, r12d
       lea      rax, bword ptr [r15+8*rdx+0x10]
       mov      r14d, dword ptr [rax]
       movzx    r12, byte  ptr [rax+0x04]
       mov      r8d, dword ptr [r13+0x0C]
       lea      edx, [r8+0x01]
       mov      dword ptr [r13+0x0C], edx
       mov      dword ptr [rbp-0x164], r8d
       mov      r9, gword ptr [r13+0x20]
       mov      rdx, 0x7FF7BBE72B08
       cmp      qword ptr [r9+0x18], rdx
       jne      G_M000_IG53
       mov      r11d, r12d
 
G_M000_IG33:                ;; offset=0x03B5
       test     r11d, r11d
       jne      G_M000_IG25
 
G_M000_IG34:                ;; offset=0x03BE
       mov      eax, dword ptr [rbp-0x164]
       cmp      edi, eax
       mov      r12d, eax
       ja       SHORT G_M000_IG32
       jmp      G_M000_IG55
 
G_M000_IG35:                ;; offset=0x03D0
       mov      edx, dword ptr [rbp-0x15C]
       add      edx, dword ptr [rbp-0x158]
       jo       G_M000_IG61
       test     edx, edx
       je       G_M000_IG62
       cmp      edx, 512
       jl       G_M000_IG56
       mov      ecx, edx
       xor      edx, edx
       call     [System.GC:<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[int](int,bool):int[]]
       mov      rbx, rax
 
G_M000_IG36:                ;; offset=0x0403
       test     rbx, rbx
       je       G_M000_IG57
       lea      rsi, bword ptr [rbx+0x10]
       mov      edi, dword ptr [rbx+0x08]
 
G_M000_IG37:                ;; offset=0x0413
       mov      r14, rsi
       mov      r15d, edi
       mov      r13d, dword ptr [rbp-0x160]
       test     r13d, r13d
       je       G_M000_IG40
       mov      rdx, bword ptr [rbp-0x78]
       mov      r14d, dword ptr [rbp-0x70]
       cmp      r14d, edi
       jg       G_M000_IG58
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
       je       SHORT G_M000_IG40
       cmp      r13d, 27
       ja       G_M000_IG59
       mov      esi, r13d
       xor      edi, edi
 
G_M000_IG38:                ;; offset=0x046E
       lea      r8, bword ptr [rbp-0x150]
       mov      r8, gword ptr [r8+8*rdi]
       test     r8, r8
       je       G_M000_IG60
       lea      rdx, bword ptr [r8+0x10]
       mov      r13d, dword ptr [r8+0x08]
 
G_M000_IG39:                ;; offset=0x048A
       cmp      r13d, r15d
       jg       G_M000_IG58
       mov      r12d, r13d
       shl      r12, 2
       mov      r8, r12
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
       add      r14, r12
       sub      r15d, r13d
       inc      edi
       cmp      edi, esi
       jl       SHORT G_M000_IG38
 
G_M000_IG40:                ;; offset=0x04B2
       mov      r8d, dword ptr [rbp-0x158]
       cmp      r8d, dword ptr [rbp-0x60]
       ja       G_M000_IG59
       mov      rdx, bword ptr [rbp-0x68]
       cmp      r8d, r15d
       ja       G_M000_IG58
       shl      r8, 2
       mov      rcx, r14
       call     [System.SpanHelpers:Memmove(byref,byref,nuint)]
 
G_M000_IG41:                ;; offset=0x04DD
       cmp      dword ptr [rbp-0x160], 0
       je       G_M000_IG63
       xor      esi, esi
       mov      edi, 27
 
G_M000_IG42:                ;; offset=0x04F1
       lea      rcx, bword ptr [rbp-0x150]
       mov      rdx, gword ptr [rcx+rsi]
       test     rdx, rdx
       je       G_M000_IG63
 
G_M000_IG43:                ;; offset=0x0505
       mov      rcx, 0x1D4C1000BA8
       mov      rcx, gword ptr [rcx]
       xor      r8d, r8d
       call     [System.Buffers.SharedArrayPool`1[int]:Return(int[],bool):this]
       add      rsi, 8
       dec      edi
       jne      SHORT G_M000_IG42
       jmp      G_M000_IG63
 
G_M000_IG44:                ;; offset=0x0528
       mov      rcx, gword ptr [rbp-0x170]
       mov      r11, 0x7FF7BBBA02C0
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG68
       inc      edi
       cmp      edi, esi
       jb       SHORT G_M000_IG44
       jmp      G_M000_IG06
 
G_M000_IG45:                ;; offset=0x054F
       mov      edx, r13d
       shl      rdx, 32
       mov      r8d, r15d
       or       rdx, r8
       mov      rcx, gword ptr [rax+0x10]
       call     [rax+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r12d, eax
       jmp      G_M000_IG08
 
G_M000_IG46:                ;; offset=0x056B
       mov      edx, r13d
       shl      rdx, 32
       mov      r8d, r15d
       or       rdx, r8
       mov      rcx, gword ptr [rax+0x10]
       call     [rax+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r15d, eax
       jmp      G_M000_IG11
 
G_M000_IG47:                ;; offset=0x0587
       mov      rcx, rsi
       call     [System.Linq.Enumerable+Iterator`1[int]:Dispose():this]
       jmp      G_M000_IG68
 
G_M000_IG48:                ;; offset=0x0595
       mov      r11, 0x7FF7BBBA02A0
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       je       G_M000_IG68
       jmp      G_M000_IG12
 
G_M000_IG49:                ;; offset=0x05AF
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [r9+0x10]
       call     [r9+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r11d, eax
       jmp      G_M000_IG22
 
G_M000_IG50:                ;; offset=0x05CC
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r14d, eax
       jmp      G_M000_IG16
 
G_M000_IG51:                ;; offset=0x05E8
       mov      r11, 0x7FF7BBBA02A8
       call     [r11]System.Collections.Generic.IEnumerator`1[int]:get_Current():int:this
       mov      edx, eax
       mov      rcx, gword ptr [rbp-0x170]
       jmp      G_M000_IG28
 
G_M000_IG52:                ;; offset=0x0603
       mov      r11, 0x7FF7BBBA02B0
       call     [r11]System.Collections.IEnumerator:MoveNext():bool:this
       test     eax, eax
       jne      G_M000_IG27
       jmp      G_M000_IG35
 
G_M000_IG53:                ;; offset=0x061D
       mov      edx, r12d
       shl      rdx, 32
       mov      r8d, r14d
       or       rdx, r8
       mov      rcx, gword ptr [r9+0x10]
       call     [r9+0x18]System.Func`2[Chapter10Reading,bool]:Invoke(Chapter10Reading):bool:this
       mov      r11d, eax
       jmp      G_M000_IG33
 
G_M000_IG54:                ;; offset=0x063A
       mov      edx, r12d
       shl      rdx, 32
       mov      eax, r14d
       or       rdx, rax
       mov      rcx, gword ptr [rdi+0x10]
       call     [rdi+0x18]System.Func`2[Chapter10Reading,int]:Invoke(Chapter10Reading):int:this
       mov      r14d, eax
       jmp      G_M000_IG26
 
G_M000_IG55:                ;; offset=0x0656
       xor      edx, edx
       mov      dword ptr [r13+0x10], edx
       mov      dword ptr [r13+0x0C], -1
       jmp      G_M000_IG35
 
G_M000_IG56:                ;; offset=0x0669
       movsxd   rdx, edx
       mov      rcx, 0x7FF7BBC9CC48
       call     CORINFO_HELP_NEWARR_1_VC
       mov      rbx, rax
       jmp      G_M000_IG36
 
G_M000_IG57:                ;; offset=0x0683
       xor      rsi, rsi
       xor      edi, edi
       jmp      G_M000_IG37
 
G_M000_IG58:                ;; offset=0x068C
       call     [System.ThrowHelper:ThrowArgumentException_DestinationTooShort()]
       int3     
 
G_M000_IG59:                ;; offset=0x0693
       call     [System.ThrowHelper:ThrowArgumentOutOfRangeException()]
       int3     
 
G_M000_IG60:                ;; offset=0x069A
       xor      rdx, rdx
       xor      r13d, r13d
       jmp      G_M000_IG39
 
G_M000_IG61:                ;; offset=0x06A4
       call     CORINFO_HELP_OVERFLOW
       int3     
 
G_M000_IG62:                ;; offset=0x06AA
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
       mov      rcx, 0x1D4C1000BC0
       mov      rbx, gword ptr [rcx]
       jmp      G_M000_IG41
 
G_M000_IG63:                ;; offset=0x06CB
       mov      rcx, 0x7FF7BBF30D90
       mov      rax, gword ptr [rbp-0x170]
       cmp      qword ptr [rax], rcx
       jne      SHORT G_M000_IG69
       xor      ecx, ecx
       mov      dword ptr [rax+0x10], ecx
       mov      dword ptr [rax+0x0C], -1
 
G_M000_IG64:                ;; offset=0x06ED
       mov      rax, rbx
 
G_M000_IG65:                ;; offset=0x06F0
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
 
G_M000_IG66:                ;; offset=0x0704
       call     [System.Linq.Enumerable+ArrayWhereSelectIterator`2[Chapter10Reading,int]:Clone():System.Linq.Enumerable+Iterator`1[int]:this]
       mov      rcx, rax
       jmp      G_M000_IG03
 
G_M000_IG67:                ;; offset=0x0712
       mov      r11, 0x7FF7BBBA0298
       call     [r11]System.Collections.Generic.IEnumerable`1[int]:GetEnumerator():System.Collections.Generic.IEnumerator`1[int]:this
       mov      rcx, rax
       jmp      G_M000_IG04
 
G_M000_IG68:                ;; offset=0x0727
       call     G_M000_IG74
       jmp      SHORT G_M000_IG70
 
G_M000_IG69:                ;; offset=0x072E
       mov      rcx, rax
       mov      r11, 0x7FF7BBBA02B8
       call     [r11]System.IDisposable:Dispose():this
       jmp      SHORT G_M000_IG64
 
G_M000_IG70:                ;; offset=0x0740
       test     byte  ptr [(reloc 0x7ff7bbf5e308)], 1
       jne      SHORT G_M000_IG72
 
G_M000_IG71:                ;; offset=0x0749
       mov      rcx, 0x7FF7BBF5E280
       call     CORINFO_HELP_GET_GCSTATIC_BASE
 
G_M000_IG72:                ;; offset=0x0758
       mov      rax, 0x1D4C1000BC0
       mov      rax, gword ptr [rax]
 
G_M000_IG73:                ;; offset=0x0765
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
 
G_M000_IG74:                ;; offset=0x0779
       sub      rsp, 40
 
G_M000_IG75:                ;; offset=0x077D
       cmp      gword ptr [rbp-0x170], 0
       je       SHORT G_M000_IG78
 
G_M000_IG76:                ;; offset=0x0787
       mov      rcx, 0x7FF7BBF30D90
       mov      rax, gword ptr [rbp-0x170]
       cmp      qword ptr [rax], rcx
       jne      SHORT G_M000_IG77
       xor      ecx, ecx
       mov      dword ptr [rax+0x10], ecx
       mov      dword ptr [rax+0x0C], -1
       jmp      SHORT G_M000_IG78
 
G_M000_IG77:                ;; offset=0x07AB
       mov      rcx, rax
       mov      r11, 0x7FF7BBBA02B8
       call     [r11]System.IDisposable:Dispose():this
 
G_M000_IG78:                ;; offset=0x07BB
       nop      
 
G_M000_IG79:                ;; offset=0x07BC
       add      rsp, 40
       ret      
 
; Total bytes of code 1985

