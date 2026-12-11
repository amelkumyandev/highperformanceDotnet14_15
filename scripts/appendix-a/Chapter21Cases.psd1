@{
    Revision = 'fa22fcdccf73cae581a76f65c0b59812b2c9f7cd'
    Runtime = '.NET 11.0.0 (11.0.0, 11.0.26.53018)'
    Cases = @{
        Feed = @('WaitForSlow', 'DropOldestForSlow')
        Codec = @('Json', 'Protobuf', 'AvroBinary')
        Transport = @('FramedHttp11', 'GrpcHttp2')
        Search = @(
            'ManualDelimiterScan [Length=128]', 'LibraryDelimiterSearch [Length=128]'
            'ManualDelimiterScan [Length=16384]', 'LibraryDelimiterSearch [Length=16384]'
        )
    }
}
