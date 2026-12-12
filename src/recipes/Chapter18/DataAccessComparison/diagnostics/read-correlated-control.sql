SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

WITH captured AS
(
    SELECT object_name, timestamp_utc, CONVERT(xml, event_data) AS event_xml
    FROM sys.fn_xe_file_target_read_file(N'$(TracePath)', NULL, NULL, NULL)
)
SELECT
    event_xml.value('(/event/action[@name="event_sequence"]/value)[1]', 'bigint'),
    event_xml.value('(/event/@timestamp)[1]', 'varchar(35)'),
    event_xml.value('(/event/action[@name="session_id"]/value)[1]', 'int'),
    event_xml.value('(/event/action[@name="client_connection_id"]/value)[1]', 'varchar(36)'),
    object_name,
    event_xml.value('(/event/data[@name="duration"]/value)[1]', 'bigint'),
    event_xml.value('(/event/data[@name="cpu_time"]/value)[1]', 'bigint'),
    event_xml.value('(/event/data[@name="wait_type"]/text)[1]', 'varchar(100)')
FROM captured
WHERE object_name = 'wait_info'
    OR TRIM(event_xml.value('(/event/data[@name="batch_text"]/value)[1]', 'nvarchar(120)')) = N'SELECT 1'
    OR REPLACE(TRIM(event_xml.value('(/event/data[@name="statement"]/value)[1]', 'nvarchar(120)')), N' ', N'') IN
       (N'SELECT1', N'execsp_executesqlN''SELECT1''')
ORDER BY 1;
