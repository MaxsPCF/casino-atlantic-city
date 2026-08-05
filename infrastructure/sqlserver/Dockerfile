FROM mcr.microsoft.com/mssql/server:2022-latest

# Ejecutar como root para configurar
USER root

# Copiar scripts
COPY init.sql       /init.sql
COPY entrypoint.sh  /entrypoint.sh

# Convertir a formato Unix (por si acaso) y dar permisos
RUN apt-get update && apt-get install -y dos2unix && \
    dos2unix /entrypoint.sh && \
    chmod +x /entrypoint.sh && \
    chown mssql:mssql /init.sql /entrypoint.sh

# Cambiar a usuario mssql
USER mssql

EXPOSE 1433
ENTRYPOINT ["/bin/bash", "/entrypoint.sh"]