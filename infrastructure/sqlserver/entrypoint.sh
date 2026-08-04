#!/bin/bash
set -e

SQLCMD=/opt/mssql-tools18/bin/sqlcmd
SA_PASS="${SA_PASSWORD}"

echo "[init] Starting SQL Server in background..."
/opt/mssql/bin/sqlservr &
MSSQL_PID=$!

echo "[init] Waiting for SQL Server to be ready..."
for i in $(seq 1 40); do
    if $SQLCMD -S localhost -U sa -P "$SA_PASS" -No -Q "SELECT 1" > /dev/null 2>&1; then
        echo "[init] SQL Server is ready after ${i} attempts."
        break
    fi
    echo "[init] Attempt ${i}/40 — not ready yet, sleeping 3s..."
    sleep 3
done

echo "[init] Running init.sql..."
$SQLCMD -S localhost -U sa -P "$SA_PASS" -No -i /init.sql \
    && echo "[init] init.sql completed successfully." \
    || echo "[init] init.sql finished (tables may already exist — this is OK)."

echo "[init] Initialization complete. SQL Server running."
wait $MSSQL_PID
