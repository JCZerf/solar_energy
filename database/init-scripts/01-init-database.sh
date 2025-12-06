#!/bin/bash
# Script de inicialização para SQL Server no Docker
# Este script é executado quando o container SQL Server é criado pela primeira vez

# Aguardar SQL Server ficar disponível
echo "Aguardando SQL Server ficar disponível..."
sleep 30

# Criar database se não existir
/opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!' -d master -Q "
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SolarEnergyDB')
BEGIN
    CREATE DATABASE SolarEnergyDB;
    PRINT 'Database SolarEnergyDB criada com sucesso'
END
ELSE
BEGIN
    PRINT 'Database SolarEnergyDB já existe'
END
"

echo "Inicialização do banco concluída!"