# search-app-http-csharp

Домашнее задание по курсу «Сетевое программирование», модуль 5: **HTTP, SMTP, FTP (Часть 1)**.

## Стек

- **C# (.NET 8)**
- **WinForms**
- **HttpClient**, **System.Text.Json**
- HTTP-источники без API-ключей:
  - Wikipedia API (JSON) — поиск текста
  - Bing HTML — поиск текста
  - Openverse API (JSON) — поиск изображений
  - Bing Images HTML — поиск изображений

## Реализованные задания

1. **Поиск текста в выбранной поисковой системе** — Wikipedia, вывод первых 10 результатов.
2. **Поиск текста одновременно в нескольких системах** — Wikipedia + Bing, выбор чекбоксами.
3. **Поиск изображений** — Openverse API, вывод миниатюр с первой страницы.
4. **Поиск изображений одновременно в нескольких системах** — Openverse + Bing Images.

## Запуск

1. Открыть решение `SearchApp.sln` в Visual Studio 2022.
2. Запустить проект `SearchApp` (F5).
3. Ввести поисковый запрос.
4. Отметить нужные системы чекбоксами:
   - `Wikipedia` / `Bing` — для текста
   - `Openverse (img)` / `Bing Images` — для картинок
5. Нажать **«Найти»** (текст) или **«Картинки»** (изображения).

## Примечание

Google напрямую не парсится из-за CAPTCHA и блокировок `HttpClient`. Поэтому используются открытые HTTP API и HTML-выдача Bing/Openverse. При необходимости список источников легко расширить.

## Скриншоты

- `screenshots/text_one_source.png` — поиск текста в одной системе
- `screenshots/text_two_sources.png` — поиск текста в двух системах
- `screenshots/images_one_source.png` — картинки из одной системы
- `screenshots/images_two_sources.png` — картинки из двух систем
