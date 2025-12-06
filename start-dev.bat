@echo off
REM Script simplificado para inicialização do SQL Server no Docker

echo 🚀 Iniciando SQL Server Docker para Solar Energy...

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

REM Iniciar apenas SQL Server
echo 🗄️ Iniciando SQL Server...
docker-compose up -d

REM Aguardar SQL Server ficar pronto
echo ⏳ Aguardando SQL Server ficar disponível...
timeout /t 15 /nobreak >nul

echo ✅ SQL Server está pronto!
echo.
echo 🎉 Ambiente SQL Server iniciado com sucesso!
echo.
echo 🗄️ SQL Server em: localhost:1433 (SA/SolarEnergy2025!)
echo.
echo 💻 Para executar a aplicação:
echo    cd src\SolarEnergy
echo    dotnet run
echo.
echo 👥 Usuários de teste (TODOS têm orçamentos):
echo    Admin: admin@solarenergy.com / Admin123!
echo.
echo    🏢 Empresas:
echo    SolarPro: solarpro@empresa.local / Solar123!
echo    SunTech: suntech@empresa.local / Solar123!
echo    Green Energy: greenenergy@empresa.local / Solar123!
echo.
echo    👤 Clientes (4-7 orçamentos cada):
echo    João Silva: joao.silva@cliente.local / Cliente123!
echo    Maria Santos: maria.santos@cliente.local / Cliente123!
echo    Carlos Oliveira: carlos.oliveira@cliente.local / Cliente123!
echo    Ana Costa: ana.costa@cliente.local / Cliente123!
echo    Pedro Almeida: pedro.almeida@cliente.local / Cliente123!
echo    Juliana Ferreira: juliana.ferreira@cliente.local / Cliente123!
echo    Roberto Martins: roberto.martins@cliente.local / Cliente123!
echo.
echo 📊 Para ver logs SQL Server: docker-compose logs -f
echo 🛑 Para parar SQL Server: docker-compose down
echo.
pause