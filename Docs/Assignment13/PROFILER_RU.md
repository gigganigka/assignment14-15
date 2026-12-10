# Profiler на iPhone при работе с Windows

Unity Remote показывает игру, выполняемую на компьютере. Device Simulator также не измеряет производительность iPhone. Их FPS/Profiler нельзя выдавать за телефонные результаты.

Доступный без Mac путь — Development **Web** сборка в Safari. Unity Web использует исходящее подключение Profiler по WebSocket, поэтому нужно включить Autoconnect **до сборки**. Подключить уже запущенный Release Web Player через обычный Attach потом нельзя. Нативное iOS-приложение по-прежнему требует Apple build/signing environment.

1. Подключи iPhone и Windows к одному доверенному Wi-Fi. В Unity переключись на Web, дождись импорта. Открой Window → Analysis → Profiler.
2. Запусти Tools → Assignment 13 → **5. Build Development Web for iPhone Profiling**. Команда использует Development и ConnectWithProfiler, без Deep Profiling. Это сборка для диагностики, а не финальный Release.
3. Из папки проекта запусти `py Tools/serve_web.py`. В Safari телефона открой выведенный адрес ПК. Держи Unity/Profiler запущенными. Если Windows спрашивает доступ Unity/Python, используй только частную доверенную сеть; не отключай Firewall целиком. Unity Profiler обычно использует диапазон 54998–55511; разрешай лишь нужный локальный доступ.
4. Закрой игровую вкладку на компьютере, чтобы не спутать два WebGLPlayer. В списке целей Profiler проверь подключённый Web Player, а не Editor. Запусти/поставь паузу/постреляй именно с телефона: соответствующие кадры должны поступать в Profiler. Должно быть видно, что запись идёт от этой сборки.
5. Включи FX ON. Запиши насыщенный момент, затем останови Record и выбери показательный кадр. На скриншоте оставь цель подключения, шкалу CPU, выбранный кадр и Hierarchy/Timeline. Отсутствие GPU/draw-call данных для Web не означает отсутствие CPU-профилирования; указывай метрики, которые отображает выбранная цель профилирования.
6. Если потока нет, скриншот Editor не заменяет его. Проверь Wi-Fi/входящий локальный доступ для Unity, IP ПК, Development/Autoconnect, доступ Safari к локальной сети, отсутствие старой закэшированной сборки. При смене сети/IP пересобери Development build: адрес Editor может быть записан в сборке. Результат зависит от версии Unity/Safari и сети и здесь не проверен.
7. Отдельно собери обычную Web-версию через Mobile Game → 5 и измерь FPS на iPhone после прогрева. Development Profiler/Screen Recording дают дополнительную нагрузку; укажи, какую сборку показываешь, и оставь все эффекты ON. Сохраняй реальный FPS, даже если он пока ниже цели.

Если Safari-подключение не удаётся получить, это остаётся незакрытым критерием. Для нативной iOS-диагностики понадобится доступ к macOS/Xcode и подписанной Development-сборке. Согласуй с преподавателем альтернативу; не выдавай инструменты Windows за измерение телефона.

Основания: Unity Manual, Web build settings и Profiling your application:
https://docs.unity3d.com/6000.0/Documentation/Manual/web-build-settings.html
https://docs.unity3d.com/6000.0/Documentation/Manual/profiler-profiling-applications.html
