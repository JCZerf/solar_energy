@echo off
REM Script para inicialização completa do ambiente Docker no Windows

echo 🚀 Iniciando ambiente de desenvolvimento Solar Energy...

REM Verificar se Docker está rodando
docker info >nul 2>&1
if errorlevel 1 (
    echo ❌ Docker não está rodando. Por favor, inicie o Docker Desktop.
    pause
    exit /b 1
)

REM Parar containers existentes se houver
echo 🛑 Parando containers existentes...
docker-compose down

REM Limpar volumes se solicitado
if "%1"=="--clean" (
    echo 🧹 Limpando volumes existentes...
    docker-compose down -v
    docker volume prune -f
)

REM Fazer build das imagens
echo 🔨 Building aplicação...
docker-compose build

REM Iniciar serviços
echo 🚀 Iniciando serviços...
docker-compose up -d

REM Aguardar SQL Server ficar pronto
echo ⏳ Aguardando SQL Server ficar disponível...
timeout /t 30 /nobreak >nul

:wait_loop
docker-compose exec -T sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P "SolarEnergy123!" -Q "SELECT 1" >nul 2>&1
if errorlevel 1 (
    timeout /t 5 /nobreak >nul
    goto wait_loop
)

echo ✅ SQL Server está pronto!

REM Executar migrations e seed
echo 🌱 Executando migrations e seed de dados...
docker-compose exec solarenergy-app dotnet ef database update
docker-compose exec solarenergy-app dotnet run --args="seed"

echo.
echo 🎉 Ambiente iniciado com sucesso!
echo.
echo 📱 Acesse a aplicação em: http://localhost:8080
echo 🗄️ SQL Server em: localhost:1433 (SA/SolarEnergy123!)
echo 🔑 Redis em: localhost:6379
echo.
echo 👥 Usuários de teste:
echo    Admin: admin@solarenergy.local / Admin123!
echo    Empresa: solarpro@empresa.local / Solar123!
echo    Cliente: joao.silva@cliente.local / Cliente123!
echo.
echo 📊 Para ver logs: docker-compose logs -f
echo 🛑 Para parar: docker-compose down
echo.
pause