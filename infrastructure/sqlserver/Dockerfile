FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

# Copy scripts
COPY init.sql       /init.sql
COPY entrypoint.sh  /entrypoint.sh
RUN chmod +x /entrypoint.sh

USER mssql

EXPOSE 1433
ENTRYPOINT ["/bin/bash", "/entrypoint.sh"]
