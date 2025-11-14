# Установка dotnet-trace:

dotnet tool install --global dotnet-trace

# Обновление до последней версии:

dotnet tool update --global dotnet-trace

# Проверка установки и версии:

dotnet-trace --version

# Найдите Process ID (PID) вашего приложения:

dotnet-trace ps

# Соберите трассировку для процесса с найденным PID, используя профиль cpu-sampling:

dotnet-trace collect -p <PID> --format speedscope -o trace.speedscope.json --profile cpu-sampling

Параметр --profile cpu-sampling предварительно настраивает сбор событий, связанных с использованием CPU. 
Файл trace.speedscope.json будет содержать данные для последующей визуализации.