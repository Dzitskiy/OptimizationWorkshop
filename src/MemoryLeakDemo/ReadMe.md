# Установка dotnet-dump
dotnet tool install -g dotnet-dump

# Установка dotnet-gcdump
dotnet tool install -g dotnet-gcdump



# Создать gcdump без остановки процесса
dotnet-gcdump collect -p <PID> -o memory_leak.gcdump

# Или получить gcdump из работающего процесса
dotnet-gcdump collect --process-id <PID> --verbose



# Анализ gcdump файла
dotnet-gcdump report memory_leak.gcdump

# Более детальный анализ
dotnet-gcdump analyze memory_leak.gcdump



# Анализ дампа в интерактивном режиме
dotnet-dump analyze memory_leak.dmp

# Полезные команды анализа:
> dumpheap -stat          # Статистика по типам объектов
> dumpheap -type DataProcessor  # Все объекты типа DataProcessor
> gcroot -all <object_address>  # Пути к корням для объекта
> eeheap -gc              # Информация о куче
> objsize <object_address> # Размер объекта и всех ссылаемых объектов