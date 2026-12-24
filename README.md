# Horber

**Fast helper for Windows** · Windows 10 / 11 · English / Русский

Hold a mouse button, move toward an action and release. Horber puts screenshots, translation, system load and shortcuts around your cursor.

**[Download / Скачать Horber 0.9.5 Beta](https://github.com/vgor1321748-afk/Horber/releases/download/v0.9.5/Horber-0.9.5.zip)**

Extract the ZIP and run `Horber.exe`. Requires .NET Framework 4.7.2 or newer. Choose a language and try the interactive tutorial. The ZIP includes the C# source and build instructions in Guide.txt.

## Быстрый старт

Распакуй архив и запусти `Horber.exe`. Выбери язык и пройди пять упражнений. Удерживай переднюю боковую кнопку мыши (Mouse 5), выбери направление и отпусти. Для отмены вернись в центр или нажми Esc.

| Gesture | English | Русский |
|---|---|---|
| ↑ | Capture screen | Снимок экрана |
| ↑ → / ↑ ← | Rectangle / lasso | Область / лассо |
| ↗ | Copy HEX color | Пипетка |
| → | Translate clipboard | Перевод из буфера |
| ↘ | Toggle mute | Переключение звука |
| ↓ | CPU and RAM | Нагрузка ЦП и ОЗУ |
| ↙ | Custom wheel | Свои действия |
| ← | File search | Поиск файлов |
| ↖ | Settings | Настройки |

## Privacy / Конфиденциальность

Peek can display clipboard text. Disable it before screen sharing. Translation sends text to Google after confirmation. Use Pause in the tray to release the trigger.

Peek может показывать текст из буфера. Отключи его перед демонстрацией экрана. Перевод отправляет текст в Google после подтверждения. «Пауза» в трее освобождает кнопку мыши.

## Feedback / Обратная связь

Report problems in Issues with your Windows version, display scaling and steps to reproduce. Remove personal data from screenshots.

В Issues укажи версию Windows, масштаб экрана и шаги для повторения ошибки. Скрой личные данные на скриншотах.

## Build / Сборка

From a Visual Studio Developer Command Prompt with .NET Framework targeting tools, run the following command in the repository folder.

```bat
csc /codepage:65001 /win32icon:Orbit.ico /target:winexe /out:Horber.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll Horber.cs
```

[Guide / Инструкция](Guide.txt) · [Report a bug / Сообщить об ошибке](https://github.com/vgor1321748-afk/Horber/issues/new) · [SHA-256](SHA256SUMS.txt)
