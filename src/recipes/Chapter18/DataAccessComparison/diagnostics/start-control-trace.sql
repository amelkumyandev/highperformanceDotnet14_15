CREATE EVENT SESSION [hpnet_read_control] ON SERVER
ADD EVENT sqlserver.sql_batch_completed
(
    ACTION(package0.event_sequence, sqlserver.session_id)
    WHERE ([sqlserver].[like_i_sql_unicode_string]([batch_text], N'%SELECT 1%'))
),
ADD EVENT sqlserver.rpc_completed
(
    ACTION(package0.event_sequence, sqlserver.session_id)
    WHERE ([sqlserver].[like_i_sql_unicode_string]([statement], N'%SELECT 1%'))
)
ADD TARGET package0.event_file
(
    SET filename = N'/var/opt/mssql/log/hpnet_read_control.xel'
)
WITH (MAX_DISPATCH_LATENCY = 1 SECONDS);
ALTER EVENT SESSION [hpnet_read_control] ON SERVER STATE = START;
