SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
WITH captured AS
(
    SELECT object_name, timestamp_utc, CONVERT(xml, event_data) AS event_xml
    FROM sys.fn_xe_file_target_read_file(N'$(TracePath)', NULL, NULL, NULL)
)
SELECT
    event_xml.value('(/event/action[@name="event_sequence"]/value)[1]', 'bigint') AS SequenceNo,
    CONVERT(varchar(35), timestamp_utc, 126) AS TimestampUtc,
    event_xml.value('(/event/action[@name="session_id"]/value)[1]', 'int') AS SessionId,
    event_xml.value('(/event/data[@name="duration"]/value)[1]', 'bigint') AS DurationUs,
    event_xml.value('(/event/data[@name="cpu_time"]/value)[1]', 'bigint') AS CpuUs,
    object_name AS EventName
FROM captured
WHERE TRIM(event_xml.value('(/event/data[@name="batch_text"]/value)[1]', 'nvarchar(100)')) = N'SELECT 1'
    OR REPLACE(TRIM(event_xml.value('(/event/data[@name="statement"]/value)[1]', 'nvarchar(100)')), N' ', N'') IN
    (N'SELECT1', N'execsp_executesqlN''SELECT1''')
ORDER BY SequenceNo;
