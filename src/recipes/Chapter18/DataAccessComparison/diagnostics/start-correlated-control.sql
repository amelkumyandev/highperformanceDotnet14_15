CREATE EVENT SESSION [hpnet_correlated_control] ON SERVER
ADD EVENT sqlserver.sql_batch_starting
(
    ACTION(package0.event_sequence, sqlserver.session_id, sqlserver.client_connection_id)
    WHERE ([sqlserver].[client_app_name] = N'HPNetChapter18.ControlTrace')
),
ADD EVENT sqlserver.sql_batch_completed
(
    ACTION(package0.event_sequence, sqlserver.session_id, sqlserver.client_connection_id)
    WHERE ([sqlserver].[client_app_name] = N'HPNetChapter18.ControlTrace')
),
ADD EVENT sqlserver.rpc_starting
(
    ACTION(package0.event_sequence, sqlserver.session_id, sqlserver.client_connection_id)
    WHERE ([sqlserver].[client_app_name] = N'HPNetChapter18.ControlTrace')
),
ADD EVENT sqlserver.rpc_completed
(
    ACTION(package0.event_sequence, sqlserver.session_id, sqlserver.client_connection_id)
    WHERE ([sqlserver].[client_app_name] = N'HPNetChapter18.ControlTrace')
),
ADD EVENT sqlos.wait_info
(
    ACTION(package0.event_sequence, sqlserver.session_id, sqlserver.client_connection_id)
    WHERE ([duration] > (0) AND [sqlserver].[client_app_name] = N'HPNetChapter18.ControlTrace')
)
ADD TARGET package0.event_file
(
    SET filename = N'/var/opt/mssql/log/hpnet_correlated_control.xel'
)
WITH (MAX_DISPATCH_LATENCY = 1 SECONDS);
ALTER EVENT SESSION [hpnet_correlated_control] ON SERVER STATE = START;
