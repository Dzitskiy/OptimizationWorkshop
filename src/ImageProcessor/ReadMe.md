# Установка WinDbg через Windows SDK
# Или скачивание WinDbg Preview из Microsoft Store

# В WinDbg загружаем SOS расширение
.loadby sos coreclr  # Для .NET Core


# Создание дампа с помощью Procdump:

procdump -ma -n 3 -s 5 <PID>  # 3 дампа с интервалом 5 секунд
procdump -ma -e <PID>         # Дамп при необработанном исключении


# Создание дампа с помощью dotnet-dump:

dotnet-dump collect -p <PID>  # Кроссплатформенный способ


# Загружаем дамп в WinDbg
File → Open Crash Dump

# Загружаем SOS расширение
.loadby sos coreclr

# Анализируем потоки
!threads
!clrstack

# Анализируем блокировки
!syncblk
!dlk  # Команда для поиска дедлоков (требует SOS)

# Смотрим все managed locks
!dumpheap -type System.Threading.Monitor
!dumpheap -type System.Object


# Полный процесс анализа дедлока

# 1. Смотрим состояние всех потоков
!threads
# Ищем потоки в состоянии WAIT, JOIN, SUSPENDED

# 2. Смотрим стек каждого проблемного потока
~<thread_id>s          # Переключаемся на поток
!clrstack              # Смотрим managed stack
!dumpstack             # Смотрим native stack

# 3. Анализируем объекты блокировок
!syncblk
# Ищем потоки, которые удерживают блокировки

# 4. Ищем дедлоки
!dlk
# Эта команда автоматически находит циклические зависимости блокировок

# 5. Анализируем конкретные объекты блокировок
!do <object_address>    # Dump Object
!gcroot <object_address> # Кто держит ссылку на объект

# Анализ утечки памяти

# 1. Анализируем кучу
!dumpheap -stat

# 2. Ищем объекты по типам
!dumpheap -type DataItem
!dumpheap -type System.Byte[]

# 3. Анализируем конкретные объекты
!do <DataItem_address>
!gcroot <DataItem_address>

# 4. Смотрим размер объектов
!objsize <object_address>

# 5. Анализируем finalization queue
!finalizequeue

# Анализ исключений и сбоев

# Автоматический анализ исключения
!analyze

# Просмотр всех исключений в процессе
!pe                     # Print Exception

# Анализ последнего исключения
!printexception
!dumpstack

# Поиск StackOverflow
!clrstack
# Очень короткий стек указывает на StackOverflow